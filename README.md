# LunaPluginsLibrary

**Luna's FF14 plugins share their themes and settings screens here, so a fix is written once.**

It's source code, not a plugin. You don't install it, and there's nothing to add to Dalamud. Each plugin that uses it carries its own copy and compiles it in, so updating one plugin can't break another.

## Who it's for

The Luna Dalamud plugins. It's also yours to read, or to use under the licence in your own plugin.

## What it costs to use

- You copy the `.cs` files into your plugin, and you make changes here rather than in that copy. A `library-manifest.txt` records the version and a hash of each file, and `SharedCopyCheck` tells you if the copy has been edited.
- You tell it which colour slots you use. Only those show up.
- You keep your own drawing code. You give the library a function that pushes your style.
- Saved themes live in one `LunaThemes` folder beside the plugins' config folders, so deleting a theme deletes it for every plugin that shares it.
- It's AGPL-3.0, so your plugin has to meet those terms too. See [LICENSE](LICENSE).

## What's in it

- `src/LunaPluginsLibrary.Core`: 18 colour slots, six presets, saved themes and copy-and-paste text. No Dalamud.
- `src/LunaPluginsLibrary.Ui`: a settings window with your tabs plus Appearance, wrapped tooltips and a title-bar gear.

## At a glance

A `ThemeProfile` says which slots you show, which make the preview, and where a preset starts from a different colour. A slot you don't show is still stored and pasted.

A `PluginLook` describes your plugin to the window:

```csharp
var look = new PluginLook
{
    PluginName = "My Plugin",
    WindowId = "myPluginSettings",
    Profile = new ThemeProfile(
        slots: [ThemeSlot.Page, ThemeSlot.Panel, ThemeSlot.Text, ThemeSlot.Accent],
        previewSlots: [ThemeSlot.Page, ThemeSlot.Accent]),
    GetTheme = () => config.Theme,
    Save = () => config.Save(),
    PushStyle = theme => MyStyle.Push(theme),   // returns something disposable
    ThemesFolder = ThemeLibrary.SharedFolder(pluginInterface.GetPluginConfigDirectory()),
    ExtraTabs = [new SettingsTab("General", DrawGeneral)],
};

var settings = new LunaSettingsWindow(look, log);
windowSystem.AddWindow(settings);
SettingsGear.AddTo(mainWindow, () => settings.IsOpen = true);
```

Call `settings.Dispose()` when your plugin unloads, so a last edit is saved.

`ThemeSettings` is the object you store in your configuration, and `ThemeResolver.Resolve(settings, profile)` turns it into colours.

## Build it

You need the .NET 10 SDK, and XIVLauncher with Dalamud installed for the UI project, which uses `Dalamud.NET.Sdk/15.0.0`.

```bash
dotnet build LunaPluginsLibrary.sln -c Release
```

## Where it came from

The code was brought together from the near-identical copies in Luna Gil Tracker, Luna Profit Board and Luna Shopping List. [CHANGELOG.md](CHANGELOG.md) has the changes.
