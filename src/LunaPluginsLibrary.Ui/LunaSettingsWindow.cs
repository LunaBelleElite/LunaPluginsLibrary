// LunaPluginsLibrary (AGPL-3.0). Plugins get a copy of this file from the sync script: change it in the library, never in a plugin.
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using LunaPluginsLibrary.Theme;

namespace LunaPluginsLibrary.Ui;

/// <summary>
/// The settings window: the plugin's tabs, then Appearance, drawn in the plugin's own style. The plugin must call
/// <see cref="Dispose"/> when it unloads, so that an edit not yet saved is saved.
/// </summary>
public sealed class LunaSettingsWindow : Window, IDisposable
{
    private readonly PluginLook look;
    private readonly IPluginLog log;
    private IDisposable? style;
    private bool styleFailureLogged;
    private bool drawFailureLogged;
    private bool saveFailureLogged;
    private readonly HashSet<string> failedTabs = new(StringComparer.Ordinal);

    /// <summary>Makes the window for one plugin; the plugin adds it to its window system.</summary>
    /// <param name="look">The plugin's description.</param>
    /// <param name="log">The plugin's log.</param>
    /// <exception cref="ArgumentException">The window id is blank, or a tab title is blank, repeated or the Appearance
    /// tab's.</exception>
    public LunaSettingsWindow(PluginLook look, IPluginLog log)
        : base(TitleOf(look))
    {
        ArgumentNullException.ThrowIfNull(log);
        if (string.IsNullOrWhiteSpace(look.WindowId))
        {
            throw new ArgumentException("The window id is blank.", nameof(look));
        }

        var titles = new HashSet<string>(StringComparer.Ordinal) { AppearanceText.TabTitle };
        foreach (var tab in look.ExtraTabs)
        {
            if (string.IsNullOrWhiteSpace(tab.Title) || !titles.Add(tab.Title))
            {
                throw new ArgumentException("A settings tab title is blank, repeated or \"" + AppearanceText.TabTitle + "\".", nameof(look));
            }
        }

        this.look = look;
        this.log = log;
        Appearance = new AppearancePanel(look, log);

        Size = new Vector2(520, 560);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(360, 300), MaximumSize = new Vector2(4000, 4000) };
    }

    /// <summary>The Appearance tab.</summary>
    public AppearancePanel Appearance { get; }

    /// <summary>Pushes the plugin's style before the window begins, so the title bar is styled too. A failure is logged once
    /// and the window goes on without the style. What <see cref="PluginLook.PushStyle"/> pushed before throwing stays
    /// pushed: the library has nothing to undo it with.</summary>
    public override void PreDraw()
    {
        PopStyle();
        try
        {
            style = look.PushStyle(look.GetTheme());
        }
        catch (Exception ex)
        {
            LogOnce(ref styleFailureLogged, "style push", ex);
        }
    }

    /// <summary>Pops the style pushed in <see cref="PreDraw"/>.</summary>
    public override void PostDraw() => PopStyle();

    /// <summary>Draws the tabs in the body style and saves a finished edit. Never throws; a failure is logged once.</summary>
    public override void Draw()
    {
        IDisposable? body = null;
        try
        {
            body = look.PushBodyStyle?.Invoke(look.GetTheme());
        }
        catch (Exception ex)
        {
            LogOnce(ref styleFailureLogged, "body style push", ex);
        }

        try
        {
            DrawContents();
        }
        finally
        {
            Pop(body, "body style pop");
        }
    }

    private void DrawContents()
    {
        try
        {
            DrawTabs();
        }
        catch (Exception ex)
        {
            LogOnce(ref drawFailureLogged, "draw", ex);
        }

        try
        {
            Appearance.SaveWhenSettled();
        }
        catch (Exception ex)
        {
            LogOnce(ref saveFailureLogged, "save", ex);
        }
    }

    /// <summary>Saves a pending edit.</summary>
    public override void OnClose() => Flush();

    /// <summary>Saves a pending edit.</summary>
    public void Dispose() => Flush();

    private static string TitleOf(PluginLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        return look.PluginName + ": settings###" + look.WindowId;
    }

    private void DrawTabs()
    {
        if (!ImGui.BeginTabBar("##lplSettingsTabs"))
        {
            return;
        }

        try
        {
            for (var i = 0; i < look.ExtraTabs.Count; i++)
            {
                DrawTab(look.ExtraTabs[i].Title, "###lplTab" + i, look.ExtraTabs[i].Draw);
            }

            DrawTab(AppearanceText.TabTitle, "###lplTabAppearance", Appearance.Draw);
        }
        finally
        {
            ImGui.EndTabBar();
        }
    }

    // A failure is caught inside the tab, so that the tabs after a broken one can still be picked.
    private void DrawTab(string title, string id, Action draw)
    {
        if (!ImGui.BeginTabItem(title + id))
        {
            return;
        }

        try
        {
            draw();
        }
        catch (Exception ex)
        {
            if (failedTabs.Add(title))
            {
                var method = MethodOf(ex);
                log.Error("Settings window tab {Tab} failed in {Method} ({Kind})", title, method, ex.GetType().Name);
            }
        }
        finally
        {
            ImGui.EndTabItem();
        }
    }

    private void Flush()
    {
        try
        {
            Appearance.Flush();
        }
        catch (Exception ex)
        {
            LogOnce(ref saveFailureLogged, "save", ex);
        }
    }

    private void PopStyle()
    {
        var pushed = style;
        style = null;
        Pop(pushed, "style pop");
    }

    private void Pop(IDisposable? pushed, string step)
    {
        try
        {
            pushed?.Dispose();
        }
        catch (Exception ex)
        {
            LogOnce(ref styleFailureLogged, step, ex);
        }
    }

    // The name of the method that threw, without its type or the file it is in.
    private static string MethodOf(Exception ex) => ex.TargetSite?.Name ?? "an unknown method";

    // Only the kind of error and the method's name are written: the message can hold a path with the player's user name.
    private void LogOnce(ref bool logged, string step, Exception ex)
    {
        if (logged)
        {
            return;
        }

        logged = true;
        var method = MethodOf(ex);
        log.Error("Settings window {Step} failed in {Method} ({Kind})", step, method, ex.GetType().Name);
    }
}
