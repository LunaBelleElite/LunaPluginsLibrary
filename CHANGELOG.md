# Changelog

## ver-0.7.0.0 - 2026-12-26

- New: a plugin can add its own presets to the Appearance dropdown. Pass `extraPresets` (and optionally `defaultPresetId`) to `ThemeProfile`; a bad id, a repeat, a clash with a built-in id, a blank name or an unknown default throws `ArgumentException`. `NewSettings<T>()` gives a configuration default on your default preset.
- New: Copy and Save to My themes write a theme any plugin can read. A plugin-only preset is written as `dark-ledger` plus all 18 colours, so the colours match everywhere, including in older versions. That theme keeps gain, loss and warning fixed, so the colour-vision choice does not change them.
- New: `PluginLook.DrawDecoration` lets a plugin draw a frame or ornaments over its settings window, title bar included. If your hook throws, it is logged once and the window carries on.
- Plugins that add nothing see no change.
- Not seen in game yet: the dropdown with a plugin preset, and whether ImGui paints the title bar from that draw list.

## ver-0.6.0.1 - 2026-12-16

- Fixed: a sort set from code on a column shown in the same frame (`SetColumnHidden` false plus `SetLevels` or `SetChoice`) now keeps its arrow; the arrow move waits one frame until ImGui has the column enabled.
- Fixed: a column in `NotSortableColumns` no longer counts sort-arrow room, so a short title like Export is not shown as cut when `CutHeaderText` is on.
- Fixed: headers of columns ImGui does not show are skipped, like ImGui's own header row, so a hidden column draws no header and cannot show a neighbour's tooltip.
- Docs corrected: sorting by several columns uses the modifier key ImGui uses for multi-sort (Shift in Dear ImGui's own documentation; not confirmed in game), not ctrl-click.
- Found by the Profit Board plugin while adopting 0.6.0.0. Covered by tests of the rules and checks of the source; not seen in game yet.

## ver-0.6.0.0 - 2026-12-16

Versions 0.4.1.0, 0.5.0.0 and 0.6.0.0 are released together; the entries below list what each added.

- New: `SortableTableOptions<T>` gains `OuterSizeProvider`, `NotSortableColumns`, `DrawFooter`, `WidthScale`, `RowLimit` and `RowId`. All are off by default, so a table without them behaves as before.
- New: a column can be `preferDescending`, `TotalRows` and `ShownRows` report counts for a "first N of M" note, and `FirstVisibleColumn` helps with full-row Selectables.
- Fixed: hiding the column a table is sorted by now drops that sort level instead of leaving rows sorted by a column nobody can see.
- Not seen in game yet.

## ver-0.5.0.0 - 2026-12-16

- New: sorting by several columns. Turn on `MultiLevel` in `SortableTableOptions<T>` and ctrl-click adds a level (up to four, no column twice). `TableSortLevels` holds the levels and saves them as text like `2:desc,0:asc`.
- New: `AllowUnsorted` lets a third click clear the sort, so rows go back to their natural order.
- New: `Levels` and `SetLevels` on the table to read or move the arrows from code without calling your callbacks, plus `StartLevels`, `ChangedLevels` and `OrderLevels` options. Leave the options out and nothing changes.
- Not seen in game yet.

## ver-0.4.1.0 - 2026-12-16

- New: `SortableTableOptions<T>`, an optional last argument to `SortableTable<T>`: table flags, outer size, frozen rows and columns, the full header title on hover when it is cut, your own sort, a header-style hook, and a callback when the player hides a column. Leave it out and nothing changes.
- New: columns can be `NoHide`, `FixedWidth` (in pixels) or `NoResize`.
- New: from code you can hide a column, move the sort arrow, set or clear a column's width, and ask the table for its rows as last drawn.
- Not seen in game yet.

## ver-0.4.0.0 - 2026-12-16

- New: sortable tables. Every column header a plugin draws should be sortable, so draw tables through `SortableTable<T>`; its `TableColumn<T>` has no way to opt out. An action column sorts on whatever it acts on.
- New: `TableSortChoice` keeps the chosen sort as short text for your own settings, and `TableSort` is the stable sort behind it (empty values last in both directions).

## ver-0.3.2.0 - 2026-12-15

- New: a settings tab can be drawn after the Appearance tab (`SettingsTab.AfterAppearance`). The default order is unchanged.
- Fixed: the label of a picked or hovered settings tab now reads against the tab's colour.
- New: `ThemeColour.LabelOn` picks a readable label colour for any fill, for your own tab bars and toggles.

## ver-0.3.1.0 - 2026-12-15

- New: a plugin can set its own tooltip for the Reset button beside a colour (`PluginLook.ResetSlotTip`).

## ver-0.3.0.0 - 2026-12-14

- New: a colour-vision choice (red-green or blue-yellow) that swaps in gain, loss and warning colours that are easier to tell apart. Every plugin shares it, and colours you set yourself are left alone.
- New: window sizes. A window you haven't opened before can start at the size you last gave one of its kind.
- New: tooltips on tabs, a tab bar that stays put while the contents scroll, and a few shared widgets.
- The settings window's title now reads "Your Plugin: Settings", with a capital.
- `ThemeSettings.Revision` also rises when the colour-vision choice changes, so a palette cached by it rebuilds itself.
- Fixed: hovering a colour square on the Appearance tab now shows one tooltip, not two on top of each other.
- Fixed: a hand-edited bad window size in a settings file no longer stops the settings loading; it just counts as no size.
- You can give your plugin a log prefix, so the library's log lines are easy to tell apart from other plugins'.

## ver-0.2.0.1 - 2026-12-14

- First release: 18 colour slots, six presets, saved themes in one folder shared between plugins, and copy-and-paste theme text.
- A settings window that takes your own tabs, with an Appearance tab, tooltips and a title-bar gear.
- A check that tells you when a plugin's copy has been edited or is out of date.
