# LunaPluginsLibrary

**Luna's FF14 plugins share their themes and settings screens here, so a fix is written once.**

It's source code, not a plugin. You don't install it, and there's nothing to add to Dalamud. Each plugin that uses it carries its own copy and compiles it in, so updating one plugin can't break another.

## Who it's for

The Luna Dalamud plugins. It's also yours to read, or to use under the licence in your own plugin.

## What it costs to use

- You copy the `.cs` files into your plugin, and you make changes here rather than in that copy. A `library-manifest.txt` records the version and a hash of each file, and `SharedCopyCheck` tells you if the copy has been edited.
- You tell it which colour slots you use. Only those show up.
- You keep your own drawing code. You give the library a function that pushes your style.
- The colour-vision choice only changes colours you take from `ThemeResolver.Resolve`. A gain or loss colour written into your own drawing code stays as it is.
- Saved themes live in one `LunaThemes` folder beside the plugins' config folders, so deleting a theme deletes it for every plugin that shares it.
- It's AGPL-3.0, so your plugin has to meet those terms too. See [LICENSE](LICENSE).

## What's in it

- `src/LunaPluginsLibrary.Core`: 18 colour slots, six built-in presets (plus any your plugin adds), the colour-vision choice, saved themes, copy-and-paste text and window-size memory. No Dalamud.
- `src/LunaPluginsLibrary.Ui`: a settings window with your tabs plus Appearance, wrapped tooltips, a title-bar gear and a few shared widgets.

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

## Colour vision

On the Appearance tab you can pick Red-green or Blue-yellow, and the gain, loss and warning colours change to ones that are easier to tell apart. A colour you set yourself is never replaced. The choice sits in the shared `LunaThemes` folder, so picking it in one plugin changes the others too.

It switches on when your settings window is built, so build that when your plugin loads, not the first time someone opens it.

## Your own presets and a window frame

Add presets only your plugin offers, and the Appearance dropdown lists them after the six built-in ones. Say which one new settings start on, and what to put in your configuration:

```csharp
var velvet = new ThemePreset("velvet-table", "Velvet Table", velvetColours);   // 18 slots, 0xAABBGGRR
var profile = new ThemeProfile(slots, previewSlots,
    extraPresets: [velvet], defaultPresetId: "velvet-table");
// configuration: public MyTheme Theme { get; set; } = profile.NewSettings<MyTheme>();
```

- An id is 1 to 40 characters of `a-z`, `0-9` and `-`. A repeated id, a built-in id, a blank name or an unknown default throws `ArgumentException` when you build the profile.
- Pass the profile to `ThemeText.TryParse` and `ThemeResolver.Repair` as the last argument so they accept your ids; without it only the built-in ones are known.
- Copy and Save to My themes write a theme any plugin can read: your preset is written as `dark-ledger` plus all 18 colours, so the colours match everywhere, including in 0.6.0.1. The cost is that such a theme fixes gain, loss and warning, so the colour-vision choice does not change them. After pasting or loading one, the dropdown shows `dark-ledger` with your colours as changes, not your preset.
- A hand-placed file that names your preset id is refused by a plugin that does not have it.

`PluginLook.DrawDecoration` lets you draw over your settings window, such as a frame or corner ornaments. It receives the theme, the window's draw list, and the window's position and size, runs after the tabs, and may draw over the title bar and edges. It draws on top of the contents at the window's own layer (not above other windows), and there is no background layer, so keep it clear of your controls. If it throws, the error is logged once and the window carries on.

The dropdown with a plugin preset and the decoration are compile-checked and covered by tests, not seen in game. Whether ImGui paints the title bar from that draw list is still to check live. Plugins that use neither see no change.

## Sortable tables

Every column header a plugin draws should be sortable. Draw tables through `SortableTable<T>`: its `TableColumn<T>` has no way to opt out, so there is no unsortable column to forget. A button column sorts on whatever it acts on, such as the item name. A raw `ImGui.BeginTable` is the thing to replace.

```csharp
var columns = new List<TableColumn<ItemRow>>
{
    new("Item", r => r.Name, "The item's name.", columnWidth: 3f),
    new("Qty", r => r.Quantity, "How many you hold."),
    new("Remove", r => r.Name, "Sorts by item name."),
};

// Make it once and keep it in a field, so the sort survives between frames.
var table = new SortableTable<ItemRow>(
    "itemsTable",                                    // unique inside the window
    columns,
    TableSortChoice.TryParse(config.ItemsSort, columns.Count, out var saved) ? saved : null,
    choice => { config.ItemsSort = choice.ToText(); config.Save(); });

table.Draw(rows, row =>                              // the table has already started the row
{
    ImGui.TableSetColumnIndex(0); ImGui.TextUnformatted(row.Name);
    ImGui.TableNextColumn();      ImGui.TextUnformatted(row.Quantity.ToString());
    ImGui.TableNextColumn();      if (ImGui.SmallButton($"Remove##{row.Name}")) { /* ... */ }
});
```

- Pick keys that sort the way people read them: text for names (case ignored), real numbers for numbers (never text), a date for dates. `null` or `NaN` sorts last in both directions. A key that throws counts as empty.
- Rows are re-sorted only when you pass a different list object, its count changes, or the choice changes. If you change values in place, pass a new list.
- `changed` is not called for the starting sort, only for a click.
- Table ids must be unique per window. `Draw` doesn't catch exceptions from your own row drawing.
- The drawing is compile-checked only and hasn't been seen in game.

**More control.** An optional `SortableTableOptions<T>` is the last constructor argument. It sets your own table flags, an outer size, frozen rows and columns, a custom sort (`Order`), a header-style hook and a callback when the player hides a column (`HiddenChanged`); `CutHeaderText` shows a cut header's full title on hover. A column can be `noHide`, `fixedWidth` (in pixels) or `noResize`. From code, `SetColumnHidden`, `SetChoice` and `SetColumnWidth` change the table without calling your callbacks. Leave the options out and the table behaves as before. Like the rest, this is compile-checked only.

**Several sort levels and natural order.** Set `MultiLevel` in `SortableTableOptions<T>` and the player can click headers with ImGui's multi-sort modifier key (Shift in Dear ImGui's own documentation; not confirmed in game) to sort by up to four columns, with the arrows showing the order. Set `AllowUnsorted` and a third click on a header clears the sort, so the rows return to the order you passed in. `TableSortLevels` holds the levels (`ToText` and `TryParse` keep them in your settings as text like `2:desc,0:asc`); read them from `table.Levels`, change them from code with `SetLevels`, and hear about the player's clicks in `ChangedLevels`. `StartLevels` sets the opening sort and `OrderLevels` swaps in your own ordering. Compile-checked only, not seen in game.

**More table options (0.6.0.0).** All off by default. `OuterSizeProvider` gives the table's size every frame, for a table that follows its window. `NotSortableColumns` lists columns (an action or blank column) that are shown but never sort: a click on their header does nothing, and the constructor throws for an index out of range, a repeat, or every column. `preferDescending` on a column makes its first click sort high to low. `RowLimit` shows only the first N rows after sorting; `TotalRows` and `ShownRows` give the counts for a "first N of M" note. `DrawFooter` draws extra rows after the last row (call `ImGui.TableNextRow()` yourself); ImGui has no sticky footer, so it scrolls with the rows. `WidthScale` multiplies fixed pixel widths by your UI scale. `RowId` gives each row a stable id so a menu, input or checkbox stays with its row after a re-sort. `FirstVisibleColumn` is the first shown column, for a full-row `Selectable`. Hiding the column the table is sorted by now drops that sort level; showing it again does not bring the sort back. Compile-checked only, not seen in game.

Things to know:

- The table re-sorts only for a new list object, a changed count, a changed sort, or `table.Invalidate()`. If your sort depends on outside data that changes over time (owned counts, readiness), call `Invalidate()` on your own timer.
- To cut rows before showing them, filter the list and pass the result. There is no row-filter option, on purpose. Use `RowLimit` only for "the first N of the sorted order".
- For many small tables of one shape, keep one `SortableTable<T>` per key in a dictionary and keep their sorts in step with `ChangedLevels` and `SetLevels`. There is no shared-state object.
- Not built: a row filter, a per-frame table id suffix, sort state shared across tables, a `preferDescending` that changes at run time, and a list clipper (every row is drawn every frame).

To stop raw tables creeping back in, add a test to your plugin that fails if its own source contains `BeginTable(` outside the synced `Shared/` folder.

## Window sizes

For windows whose ids change, such as one per list or per result, the library can remember the last size you gave that kind and open the next new one at it. Each window still keeps its own size, which relies on ImGui and Dalamud saving it between restarts.

As of ver-0.3.0.0, the library's screens, these two features included, hadn't been seen running in game.

## Build it

You need the .NET 10 SDK, and XIVLauncher with Dalamud installed for the UI project, which uses `Dalamud.NET.Sdk/15.0.0`.

```bash
dotnet build LunaPluginsLibrary.sln -c Release
```

## Where it came from

The code was brought together from the near-identical copies in Luna Gil Tracker, Luna Profit Board and Luna Shopping List. [CHANGELOG.md](CHANGELOG.md) has the changes.
