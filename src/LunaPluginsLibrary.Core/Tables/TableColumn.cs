// LunaPluginsLibrary (AGPL-3.0). Plugins get a copy of this file from the sync script: change it in the library, never in a plugin.
namespace LunaPluginsLibrary.Tables;

/// <summary>One column of a library table. Every column is sortable: there is no way to declare one that is not.</summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class TableColumn<T>
{
    /// <summary>Makes a column.</summary>
    /// <param name="title">The header text; not blank.</param>
    /// <param name="key">What the column sorts on. A column that shows an action sorts on whatever it acts on.</param>
    /// <param name="tooltip">Optional plain-language explanation shown over the header.</param>
    /// <param name="columnWidth">Stretch weight; 0 means automatic.</param>
    public TableColumn(string title, Func<T, IComparable?> key, string? tooltip = null, float columnWidth = 0f)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(key);
        if (float.IsNaN(columnWidth) || float.IsInfinity(columnWidth) || columnWidth < 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(columnWidth), columnWidth, "The width must be 0 or a positive number.");
        }

        Title = title;
        Key = key;
        Tooltip = tooltip;
        ColumnWidth = columnWidth;
    }

    /// <summary>The header text.</summary>
    public string Title { get; }

    /// <summary>What the column sorts on.</summary>
    public Func<T, IComparable?> Key { get; }

    /// <summary>The header tooltip, or null for none.</summary>
    public string? Tooltip { get; }

    /// <summary>Stretch weight; 0 means automatic.</summary>
    public float ColumnWidth { get; }
}
