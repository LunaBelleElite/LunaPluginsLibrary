// LunaPluginsLibrary (AGPL-3.0). Plugins get a copy of this file from the sync script: change it in the library, never in a plugin.
using Dalamud.Bindings.ImGui;
using LunaPluginsLibrary.Tables;

namespace LunaPluginsLibrary.Ui;

/// <summary>
/// A table whose every column header is sortable. The columns come from <see cref="TableColumn{T}"/>, which has no way to
/// opt out of sorting, and this class always sets the sortable flag and gives each column its index as the user id.
/// The rows are re-sorted only when the choice changes, the rows list is a different object, or its count changes.
/// </summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class SortableTable<T>
{
    private readonly string id;
    private readonly IReadOnlyList<TableColumn<T>> columns;
    private readonly Action<TableSortChoice>? changed;
    private TableSortChoice choice;
    private bool specsSeen;
    private IReadOnlyList<T>? lastRows;
    private int lastCount = -1;
    private TableSortChoice lastChoice;
    private List<T> ordered = new();

    /// <summary>Makes a table.</summary>
    /// <param name="id">The ImGui id of the table; must be unique in its window.</param>
    /// <param name="columns">The columns, in the order they are drawn.</param>
    /// <param name="start">The sort to start with; column 0 ascending when null or out of range.</param>
    /// <param name="changed">Called when the user clicks a header, so a plugin can save the choice. Not called for the start.</param>
    public SortableTable(string id, IReadOnlyList<TableColumn<T>> columns, TableSortChoice? start = null, Action<TableSortChoice>? changed = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(columns);
        this.id = id;
        this.columns = columns;
        this.changed = changed;
        choice = start is { } s ? TableSortChoice.From(s.Column, s.Descending, columns.Count, default) : default;
    }

    /// <summary>The sort the table is showing now.</summary>
    public TableSortChoice Choice => choice;

    /// <summary>Draws the table: the sortable header row, then drawRow for each row in the chosen order.</summary>
    /// <param name="rows">The rows to show.</param>
    /// <param name="drawRow">Draws one row's cells; the table has already started the row.</param>
    /// <param name="extra">Table flags added to the library's own.</param>
    public void Draw(IReadOnlyList<T> rows, Action<T> drawRow, ImGuiTableFlags extra = ImGuiTableFlags.None)
    {
        if (columns.Count == 0)
        {
            return;
        }

        const ImGuiTableFlags own = ImGuiTableFlags.Sortable | ImGuiTableFlags.Resizable | ImGuiTableFlags.RowBg
            | ImGuiTableFlags.Borders | ImGuiTableFlags.SizingStretchProp;
        if (!ImGui.BeginTable(id, columns.Count, own | extra))
        {
            return;
        }

        try
        {
            for (var i = 0; i < columns.Count; i++)
            {
                ImGui.TableSetupColumn(columns[i].Title, ColumnFlags(i), columns[i].ColumnWidth, (uint)i);
            }

            DrawHeaderRow();
            ReadSortSpecs();
            Refresh(rows);
            foreach (var row in ordered)
            {
                ImGui.TableNextRow();
                drawRow(row);
            }
        }
        finally
        {
            ImGui.EndTable();
        }
    }

    private ImGuiTableColumnFlags ColumnFlags(int index)
    {
        if (index != choice.Column)
        {
            return ImGuiTableColumnFlags.None;
        }

        return choice.Descending
            ? ImGuiTableColumnFlags.DefaultSort | ImGuiTableColumnFlags.PreferSortDescending
            : ImGuiTableColumnFlags.DefaultSort;
    }

    // Draws the header row cell by cell, exactly as TableHeadersRow does, so each header can carry a tooltip.
    private void DrawHeaderRow()
    {
        ImGui.TableNextRow(ImGuiTableRowFlags.Headers);
        for (var i = 0; i < columns.Count; i++)
        {
            ImGui.TableSetColumnIndex(i);
            ImGui.PushID(i);
            try
            {
                ImGui.TableHeader(columns[i].Title);
                Tip.Last(columns[i].Tooltip);
            }
            finally
            {
                ImGui.PopID();
            }
        }
    }

    private void ReadSortSpecs()
    {
        var specs = ImGui.TableGetSortSpecs();
        if (specs.IsNull || !specs.SpecsDirty)
        {
            return;
        }

        specs.SpecsDirty = false;
        if (specs.SpecsCount <= 0)
        {
            return;
        }

        var first = specs.Specs;
        var next = TableSortChoice.From((int)first.ColumnUserID, first.SortDirection == ImGuiSortDirection.Descending, columns.Count, choice);
        var firstFrame = !specsSeen;
        specsSeen = true;
        if (next == choice)
        {
            return;
        }

        choice = next;

        // The first report only repeats the starting sort, so it is not a click.
        if (!firstFrame)
        {
            changed?.Invoke(choice);
        }
    }

    private void Refresh(IReadOnlyList<T> rows)
    {
        if (ReferenceEquals(rows, lastRows) && rows.Count == lastCount && choice == lastChoice)
        {
            return;
        }

        ordered = TableSort.Order(rows, columns, choice);
        lastRows = rows;
        lastCount = rows.Count;
        lastChoice = choice;
    }
}
