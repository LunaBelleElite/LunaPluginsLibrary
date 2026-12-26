// LunaPluginsLibrary (AGPL-3.0). Plugins get a copy of this file from the sync script: change it in the library, never in a plugin.
namespace LunaPluginsLibrary.Theme;

/// <summary>
/// What one plugin does with the theme: which slots it shows, which of them make the preview, and where it starts a preset
/// from a different colour. A slot that is not shown is still stored, pasted and resolved.
/// </summary>
public sealed class ThemeProfile
{
    private const uint Opaque = 0xFF000000u;
    private const int MaxIdLength = 40;

    /// <summary>Describes a plugin's slots; everything given is copied.</summary>
    /// <param name="slots">The slots the plugin shows, in any order.</param>
    /// <param name="previewSlots">The slots drawn as preview swatches, in the order to draw them.</param>
    /// <param name="presetDefaults">By preset id (built-in or one of extraPresets), the colours this plugin starts that preset with; null for none.</param>
    /// <param name="extraPresets">Presets only this plugin offers; null for none.</param>
    /// <param name="defaultPresetId">The preset a new setting starts on and an unknown id falls back to; null means the built-in default.</param>
    /// <exception cref="ArgumentException">No slots, a slot twice or not a slot, a preview slot that is not shown, an
    /// unknown preset id, or a preset colour for something that is not a slot.</exception>
    public ThemeProfile(IReadOnlyList<ThemeSlot> slots, IReadOnlyList<ThemeSlot> previewSlots,
        IReadOnlyDictionary<string, IReadOnlyDictionary<ThemeSlot, uint>>? presetDefaults = null,
        IReadOnlyList<ThemePreset>? extraPresets = null, string? defaultPresetId = null)
    {
        ArgumentNullException.ThrowIfNull(slots);
        ArgumentNullException.ThrowIfNull(previewSlots);

        if (slots.Count == 0)
        {
            throw new ArgumentException("A profile needs at least one slot.", nameof(slots));
        }

        Slots = ThemeSlots.All.Where(slots.Contains).ToArray();

        // Shorter than what was given when a slot came twice or is not a slot.
        if (Slots.Count != slots.Count)
        {
            throw new ArgumentException("A slot is repeated or is not a theme slot.", nameof(slots));
        }

        if (!previewSlots.All(Slots.Contains))
        {
            throw new ArgumentException("A preview slot is not one of the profile's slots.", nameof(previewSlots));
        }

        PreviewSlots = previewSlots.ToArray();

        var all = new List<ThemePreset>(ThemePresets.All);
        if (extraPresets is not null)
        {
            foreach (var extra in extraPresets)
            {
                if (extra is null)
                {
                    throw new ArgumentException("An extra preset is null.", nameof(extraPresets));
                }

                if (!IsValidId(extra.Id))
                {
                    throw new ArgumentException("A preset id must be 1 to " + MaxIdLength + " lowercase letters, digits or hyphens.", nameof(extraPresets));
                }

                if (all.Any(p => string.Equals(p.Id, extra.Id, StringComparison.Ordinal)))
                {
                    throw new ArgumentException("The preset id " + extra.Id + " is a built-in id or is repeated.", nameof(extraPresets));
                }

                if (string.IsNullOrWhiteSpace(extra.DisplayName) || extra.Colours is null)
                {
                    throw new ArgumentException("The preset " + extra.Id + " has a blank display name or no colours.", nameof(extraPresets));
                }

                all.Add(extra);
            }
        }

        var defaultId = defaultPresetId ?? ThemePresets.DefaultId;
        var defaultAt = all.FindIndex(p => string.Equals(p.Id, defaultId, StringComparison.Ordinal));
        if (defaultAt < 0)
        {
            throw new ArgumentException("No preset has the id " + defaultId + ".", nameof(defaultPresetId));
        }

        var first = all[defaultAt];
        all.RemoveAt(defaultAt);
        all.Insert(0, first);
        Presets = all;
        DefaultPresetId = first.Id;

        var defaults = new Dictionary<string, IReadOnlyDictionary<ThemeSlot, uint>>(StringComparer.Ordinal);
        if (presetDefaults is not null)
        {
            foreach (var (id, colours) in presetDefaults)
            {
                if (!TryGetPreset(id, out _))
                {
                    throw new ArgumentException("No preset has the id " + id + ".", nameof(presetDefaults));
                }

                if (!colours.Keys.All(ThemeSlots.All.Contains))
                {
                    throw new ArgumentException("A preset colour is for something that is not a theme slot.", nameof(presetDefaults));
                }

                defaults[id] = colours.ToDictionary(kv => kv.Key, kv => kv.Value);
            }
        }

        PresetDefaults = defaults;
        Groups = ThemeSlots.Groups.Where(g => Slots.Any(s => ThemeSlots.GroupOf(s) == g)).ToArray();
    }

    /// <summary>Every slot, the six main colours as the preview, and the presets unchanged.</summary>
    public static ThemeProfile Everything { get; } = new(
        ThemeSlots.All,
        [ThemeSlot.Page, ThemeSlot.Panel, ThemeSlot.Accent, ThemeSlot.Text, ThemeSlot.Gain, ThemeSlot.Loss]);

    /// <summary>The slots shown, in editor order.</summary>
    public IReadOnlyList<ThemeSlot> Slots { get; }

    /// <summary>The slots drawn as preview swatches.</summary>
    public IReadOnlyList<ThemeSlot> PreviewSlots { get; }

    /// <summary>By preset id, the colours this plugin starts that preset with.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<ThemeSlot, uint>> PresetDefaults { get; }

    /// <summary>The groups with at least one shown slot, in editor order.</summary>
    public IReadOnlyList<ThemeSlotGroup> Groups { get; }

    /// <summary>Whether a slot is shown.</summary>
    /// <param name="slot">The slot.</param>
    /// <returns>True when the plugin shows it.</returns>
    public bool Shows(ThemeSlot slot) => Slots.Contains(slot);

    /// <summary>The shown slots of one group, in editor order.</summary>
    /// <param name="group">The group.</param>
    /// <returns>Its slots; none when the group is not shown.</returns>
    public IReadOnlyList<ThemeSlot> SlotsInGroup(ThemeSlotGroup group) => Slots.Where(s => ThemeSlots.GroupOf(s) == group).ToArray();

    /// <summary>A preset as this plugin starts it: the built-in colours, then this profile's own, made opaque.</summary>
    /// <param name="presetId">The preset id; an unknown one means the default preset.</param>
    /// <returns>The colours.</returns>
    public ThemeColours PresetColours(string? presetId)
    {
        var preset = TryGetPreset(presetId, out var found) ? found : Presets[0];
        var colours = preset.Colours;
        if (PresetDefaults.TryGetValue(preset.Id, out var own))
        {
            foreach (var (slot, colour) in own)
            {
                colours = colours.With(slot, colour | Opaque);
            }
        }

        return colours;
    }

    /// <summary>Every preset this plugin offers: the default first, then the rest (built-ins, then its own) in order.</summary>
    public IReadOnlyList<ThemePreset> Presets { get; }

    /// <summary>The id of the preset a new setting starts on and an unknown id falls back to.</summary>
    public string DefaultPresetId { get; }

    /// <summary>Finds one of this plugin's presets by id (ordinal).</summary>
    /// <param name="id">The id.</param>
    /// <param name="preset">The preset when found.</param>
    /// <returns>True when found.</returns>
    public bool TryGetPreset(string? id, out ThemePreset preset)
    {
        foreach (var p in Presets)
        {
            if (string.Equals(p.Id, id, StringComparison.Ordinal))
            {
                preset = p;
                return true;
            }
        }

        preset = null!;
        return false;
    }

    /// <summary>Settings on this plugin's default preset, for the plugin's configuration default.</summary>
    /// <typeparam name="T">The settings type.</typeparam>
    /// <returns>New settings with no overrides.</returns>
    public T NewSettings<T>()
        where T : ThemeSettings, new() => new() { PresetId = DefaultPresetId };

    /// <summary>A copy that any plugin loads with the same colours: a built-in preset id is left alone; a plugin-only id
    /// (or an unknown one) becomes the built-in default preset plus an override for every slot, taken from
    /// <see cref="PresetColours"/>, with the player's own overrides kept on top. Colour vision is not applied (it is a
    /// separate, shared choice). The input is not changed.</summary>
    /// <typeparam name="T">The settings type.</typeparam>
    /// <param name="settings">The settings; null means this plugin's default.</param>
    /// <returns>The copy, of the caller's own type.</returns>
    public T ToPortable<T>(T? settings)
        where T : ThemeSettings, new()
    {
        var copy = new T();
        copy.CopyFrom(settings);
        if (settings is null)
        {
            copy.PresetId = DefaultPresetId;
        }

        if (ThemePresets.TryGet(copy.PresetId, out _))
        {
            return copy;
        }

        var resolved = PresetColours(copy.PresetId);
        var own = copy.Overrides;
        copy.PresetId = ThemePresets.DefaultId;
        copy.Overrides = new Dictionary<string, uint>();
        foreach (var slot in ThemeSlots.All)
        {
            copy.Overrides[slot.ToString()] = resolved[slot];
        }

        foreach (var kv in own)
        {
            copy.Overrides[kv.Key] = kv.Value;
        }

        return copy;
    }

    private static bool IsValidId(string? id) =>
        !string.IsNullOrEmpty(id) && id.Length <= MaxIdLength && id.All(c => c is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '-');
}
