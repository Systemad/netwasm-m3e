using System;
using System.Collections.Generic;
using System.Linq;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>Column definition for <see cref="MdDataTable{TItem}"/>.</summary>
public sealed class MdDataColumn<TItem>
{
    public string Key { get; set; } = "";
    public string Header { get; set; } = "";
    public Func<TItem, string> Value { get; set; } = _ => "";
    public Func<TItem, IComparable?>? SortBy { get; set; }
    public string? CellClass { get; set; }
}

/// <summary>
/// Material Design 3 typed data table with reactive sorting, text filtering, and pagination powered by <see cref="MdPaginator"/>.
/// </summary>
public sealed class MdDataTable<TItem> : Component
{
    public IReadOnlyList<TItem> Items { get; set; } = Array.Empty<TItem>();
    public IReadOnlyList<MdDataColumn<TItem>> Columns { get; set; } = Array.Empty<MdDataColumn<TItem>>();
    public bool Filterable { get; set; }
    public string FilterPlaceholder { get; set; } = "Filter rows...";
    public int PageSize { get; set; } = 5;
    public string EmptyText { get; set; } = "No matching rows.";

    private readonly Signal<string> query = new("");
    private readonly Signal<string?> sortKey = new(null);
    private readonly Signal<bool> sortDesc = new(false);
    private readonly Signal<int> page = new(1);

    private List<TItem> FilteredAndSorted()
    {
        var q = (query.Value ?? "").Trim();
        IEnumerable<TItem> seq = Items;

        if (Filterable && q.Length > 0)
        {
            seq = seq.Where(item => Columns.Any(col =>
                (col.Value(item) ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0));
        }

        var sk = sortKey.Value;
        if (!string.IsNullOrEmpty(sk))
        {
            var col = Columns.FirstOrDefault(c => c.Key == sk);
            if (col is not null)
            {
                Func<TItem, IComparable?> keyFn = col.SortBy ?? (item => col.Value(item));
                seq = sortDesc.Value ? seq.OrderByDescending(keyFn) : seq.OrderBy(keyFn);
            }
        }

        return seq.ToList();
    }

    private IReadOnlyList<TItem> CurrentPageRows()
    {
        var all = FilteredAndSorted();
        if (all.Count == 0) return Array.Empty<TItem>();
        var size = Math.Max(1, PageSize);
        var totalPages = Math.Max(1, (all.Count + size - 1) / size);
        var cur = Math.Clamp(page.Value, 1, totalPages);
        return all.Skip((cur - 1) * size).Take(size).ToList();
    }

    private void ToggleSort(string key)
    {
        if (sortKey.Peek() == key)
        {
            sortDesc.Value = !sortDesc.Peek();
        }
        else
        {
            sortKey.Value = key;
            sortDesc.Value = false;
        }

        page.Value = 1;
    }

    protected override Node Build() => Div(
        Attr("data-slot", "md-data-table"),
        Splat(Attributes, "flex w-full flex-col gap-3"),
        Filterable
            ? Div(
                Class("flex items-center gap-2"),
                El("input",
                    Attr("type", "search"),
                    Attr("data-slot", "md-data-table-filter"),
                    Attr("placeholder", FilterPlaceholder),
                    Attr("aria-label", FilterPlaceholder),
                    Attr("value", () => query.Value),
                    OnInput(e => { query.Value = e.Value ?? ""; page.Value = 1; }),
                    Class("h-10 w-full max-w-xs rounded-m3-full border border-m3-outline-variant bg-m3-surface-container-low px-4 text-sm text-m3-on-surface placeholder:text-m3-on-surface-variant outline-none focus-visible:border-m3-primary focus-visible:ring-2 focus-visible:ring-m3-primary/30")))
            : Spread(),
        Div(
            Class("w-full overflow-x-auto rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low"),
            El("table",
                Class("w-full text-start text-sm text-m3-on-surface"),
                El("thead",
                    Class("border-b border-m3-outline-variant bg-m3-surface-container-high text-xs text-m3-on-surface-variant"),
                    El("tr",
                        Spread(Columns.Select(col => (Content)El("th",
                            Attr("scope", "col"),
                            Attr("aria-sort", () => sortKey.Value == col.Key ? (sortDesc.Value ? "descending" : "ascending") : "none"),
                            Class("h-11 px-4 text-start align-middle font-medium whitespace-nowrap"),
                            Button(
                                Attr("type", "button"),
                                Attr("data-slot", "md-data-table-sort"),
                                Attr("data-column", col.Key),
                                Class("inline-flex cursor-pointer items-center gap-1.5 font-medium text-m3-on-surface-variant transition-colors duration-150 ease-m3-fast-effects hover:text-m3-on-surface outline-none focus-visible:underline"),
                                On("click", () => ToggleSort(col.Key)),
                                Span(col.Header),
                                SvgEl("svg",
                                    Attr("aria-hidden", "true"),
                                    Attr("viewBox", "0 0 24 24"),
                                    Attr("class", () => "size-3.5 shrink-0 fill-none stroke-current transition-transform duration-350 ease-m3-fast-spatial motion-reduce:transition-none " +
                                        (sortKey.Value == col.Key
                                            ? (sortDesc.Value ? "rotate-180 text-m3-primary opacity-100" : "rotate-0 text-m3-primary opacity-100")
                                            : "opacity-35")),
                                    Attr("stroke-width", "2.2"),
                                    Attr("stroke-linecap", "round"),
                                    Attr("stroke-linejoin", "round"),
                                    SvgEl("path", Attr("d", "m18 15-6-6-6 6")))))).ToArray()))),
                El("tbody",
                    Class("divide-y divide-m3-outline-variant/60"),
                    new Show(
                        () => FilteredAndSorted().Count == 0,
                        () => El("tr",
                            El("td",
                                Attr("colspan", Columns.Count.ToString()),
                                Class("px-4 py-8 text-center text-sm text-m3-on-surface-variant"),
                                EmptyText))),
                    new For<TItem, int>(
                        CurrentPageRows,
                        item => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(item),
                        item => El("tr",
                            Attr("data-slot", "md-data-table-row"),
                            Class("transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/5"),
                            Spread(Columns.Select(col => (Content)El("td",
                                Class("px-4 py-3 align-middle " + (col.CellClass ?? "text-m3-on-surface")),
                                col.Value(item) ?? "")).ToArray())))))),
        new MdPaginator
        {
            Page = page,
            PageSize = PageSize,
            TotalItems = new Prop<int>(() => FilteredAndSorted().Count),
        });
}
