# Changelog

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
