// LunaPluginsLibrary (AGPL-3.0). Plugins get a copy of this file from the sync script: change it in the library, never in a plugin.
namespace LunaPluginsLibrary.Ui;

/// <summary>One tab a plugin adds to the settings window, beside Appearance.</summary>
/// <param name="Title">The tab's title: not blank, not repeated and not the Appearance tab's.</param>
/// <param name="Draw">Draws the tab's contents. It must leave ImGui's pushes and pops balanced, also when it throws.</param>
public sealed record SettingsTab(string Title, Action Draw);
