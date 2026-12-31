using System;
using System.Collections.Generic;
using System.Linq;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace MaterialExpressive;

/// <summary>Column definition for <see cref="MdDataTable{TItem}"/>.</summary>
public sealed class MdDataColumn<TItem>
{
    public string Key { get; set; } = "";
    public string Header { get; set; } = "";
    /// <summary>Optional non-interactive header content inside the sort button or plain header.</summary>
    public Slot? HeaderTemplate { get; set; }
    /// <summary>Custom cell content scoped to the current row. Keep virtual cells within RowHeight.</summary>
    public Slot<TItem>? CellTemplate { get; set; }
    /// <summary>Include this column in the table search.</summary>
    public bool Filterable { get; set; } = true;
    /// <summary>Search text independent of the displayed content. Defaults to Value.</summary>
    public Func<TItem, string?>? FilterBy { get; set; }
    public Func<TItem, string> Value { get; set; } = _ => "";
    public Func<TItem, IComparable?>? SortBy { get; set; }
    /// <summary>Whether clicking this column header sorts the table. Defaults to <c>true</c>.</summary>
    public bool Sortable { get; set; } = true;
    /// <summary>Optional Tailwind width utility (e.g. <c>"w-20"</c>, <c>"w-[30%]"</c>) applied to the column header.</summary>
    public string? Width { get; set; }
    /// <summary>Header and cell alignment. Auto uses start for the first column and center for the rest.</summary>
    public string Align { get; set; } = "auto";

    internal string ResolveAlignment(int index) => Align is "start" or "center" or "end"
        ? Align : index == 0 ? "start" : "center";
    public string? CellClass { get; set; }

    /// <summary>Show a name with an optional image and initials fallback.</summary>
    public static MdDataColumn<TItem> Avatar(string key, string header, Func<TItem, string> name,
        Func<TItem, string> initials, Func<TItem, string?>? image = null, Func<TItem, string?>? filterBy = null) => new()
    {
        Key = key, Header = header, Value = name, FilterBy = filterBy,
        CellTemplate = new(item => Span(Class("inline-flex max-w-full items-center gap-2 align-middle"),
            new MdAvatar { Size = "sm", Fallback = initials(item), Src = image?.Invoke(item), Alt = "" },
            Span(Class("truncate"), name(item)))),
    };

    /// <summary>Display a non-interactive status with optional tonal emphasis.</summary>
    public static MdDataColumn<TItem> Status(string key, string header, Func<TItem, string> value,
        Func<TItem, bool>? emphasized = null) => new()
    {
        Key = key, Header = header, Value = value,
        CellTemplate = new(item => Span(Class(emphasized?.Invoke(item) == true
            ? "inline-flex rounded-m3-sm bg-m3-primary-container px-2 py-1 text-xs font-medium text-m3-on-primary-container"
            : "inline-flex rounded-m3-sm bg-m3-surface-container-high px-2 py-1 text-xs font-medium text-m3-on-surface-variant"),
            value(item))),
    };

    /// <summary>Compact row menu excluded from sorting and filtering.</summary>
    public static MdDataColumn<TItem> Actions(Func<TItem, string> label, Slot<TItem> items,
        string key = "actions", string header = "Actions") => new()
    {
        Key = key, Header = header, Sortable = false, Filterable = false, Width = "w-24",
        CellTemplate = new(item => new MdMenu
        {
            ChildContent = new Slot(() => Spread(
                new MdMenuTrigger
                {
                    Variant = "none", ChildContent = new Slot("\u2022\u2022\u2022"),
                    Attributes = [
                        Class("inline-flex size-9 cursor-pointer items-center justify-center rounded-m3-sm text-m3-on-surface-variant hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-m3-primary"),
                        Attr("aria-label", label(item))],
                },
                new MdMenuContent
                {
                    Attributes = [Class("min-w-0! w-max max-w-full")],
                    ChildContent = new Slot(() => items.With(item)),
                })),
        }),
    };
}

/// <summary>
/// Material Design 3 typed data table with alphabetical &amp; numeric reactive sorting, clear sort icons,
/// text filtering, pagination powered by <see cref="MdPaginator"/>, and optional zero-JS row virtualization
/// powered by native <c>NetWasm.UI</c> <c>DomEvent.TargetScroll</c>.
/// </summary>
public sealed class MdDataTable<TItem> : Component
{
    /// <summary>Override the default minimum of 11rem per column with a Tailwind utility. Use min-w-0 to allow compression.</summary>
    public string? MinWidthClass { get; set; }
    /// <summary>Static or reactive list of rows to display.</summary>
    public Prop<IReadOnlyList<TItem>> Items { get; set; } = Array.Empty<TItem>();
    public IReadOnlyList<MdDataColumn<TItem>> Columns { get; set; } = Array.Empty<MdDataColumn<TItem>>();
    public bool Filterable { get; set; }
    public string FilterPlaceholder { get; set; } = "Filter rows...";
    /// <summary>Accessible name distinguishing pagination landmarks on multi-table pages.</summary>
    public string PaginatorLabel { get; set; } = "Pagination";
    public int PageSize { get; set; } = 5;
    /// <summary>Optional controlled 1-based current page signal (e.g. reset to 1 when external filters change).</summary>
    public Signal<int>? CurrentPage { get; set; }
    /// <summary>Initial 1-based page when <see cref="CurrentPage"/> is not provided.</summary>
    public int DefaultPage { get; set; } = 1;
    /// <summary>Optional callback invoked when the active page changes.</summary>
    public Action<int>? OnPageChange { get; set; }
    /// <summary>Optional predicate returning <c>true</c> to visually highlight selected rows.</summary>
    public Func<TItem, bool>? RowSelected { get; set; }
    /// <summary>Optional stable key selector for row identity across reactive <see cref="Items"/> updates.</summary>
    public Func<TItem, object>? RowKey { get; set; }
    public string EmptyText { get; set; } = "No matching rows.";

    /// <summary>Optional initial column key to sort by.</summary>
    public string? DefaultSortKey { get; set; }
    /// <summary>When <c>true</c>, initial sort on <see cref="DefaultSortKey"/> starts descending.</summary>
    public bool DefaultSortDescending { get; set; }

    /// <summary>Enables windowed row virtualization using native <c>TargetScroll</c> (replaces pagination for large datasets).</summary>
    public bool Virtualize { get; set; }
    /// <summary>Viewport height in pixels when <see cref="Virtualize"/> is <c>true</c>.</summary>
    public int ViewportHeight { get; set; } = 320;
    /// <summary>Estimated row height in pixels when <see cref="Virtualize"/> is <c>true</c>.</summary>
    public int RowHeight { get; set; } = 44;
    /// <summary>Extra buffer rows rendered above and below the visible window when <see cref="Virtualize"/> is <c>true</c>.</summary>
    public int Overscan { get; set; } = 4;

    private readonly Signal<string> query = new("");
    private readonly Signal<string> sortKey = new("");
    private readonly Signal<bool> sortDesc = new(false);
    private Signal<int>? localPage;
    private readonly Signal<double> scrollTop = new(0);
    private Selector<string>? sortSelector;
    private Computed<List<TItem>>? filteredAndSorted;
    private Computed<WindowSlice>? visibleWindow;
    private bool initialized;

    private readonly struct WindowSlice
    {
        public WindowSlice(IReadOnlyList<TItem> rows, int startIdx, int endIdx, int total, int topPad, int bottomPad)
        {
            Rows = rows; StartIdx = startIdx; EndIdx = endIdx; Total = total; TopPad = topPad; BottomPad = bottomPad;
        }
        public IReadOnlyList<TItem> Rows { get; }
        public int StartIdx { get; }
        public int EndIdx { get; }
        public int Total { get; }
        public int TopPad { get; }
        public int BottomPad { get; }
    }

    private Signal<int> ActivePage() => CurrentPage ?? (localPage ??= new Signal<int>(Math.Max(1, DefaultPage)));

    private void ResetToFirstPage()
    {
        var active = ActivePage();
        if (active.Peek() != 1)
        {
            active.Value = 1;
            OnPageChange?.Invoke(1);
        }
        scrollTop.Value = 0;
    }

    private void EnsureDefaults()
    {
        if (initialized) return;
        initialized = true;
        if (!string.IsNullOrEmpty(DefaultSortKey))
        {
            sortKey.Value = DefaultSortKey;
            sortDesc.Value = DefaultSortDescending;
        }
        sortSelector = new Selector<string>(sortKey);
        filteredAndSorted = new Computed<List<TItem>>(ComputeFilteredAndSorted);
        visibleWindow = new Computed<WindowSlice>(ComputeVisibleWindow);
    }

    private List<TItem> ComputeFilteredAndSorted()
    {
        var q = (query.Value ?? "").Trim();
        IEnumerable<TItem> seq = Items.Value ?? Array.Empty<TItem>();

        if (Filterable && q.Length > 0)
        {
            seq = seq.Where(item => Columns.Any(col =>
                col.Filterable && ((col.FilterBy ?? col.Value)(item) ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0));
        }

        var sk = sortKey.Value;
        if (!string.IsNullOrEmpty(sk))
        {
            var col = Columns.FirstOrDefault(c => c.Key == sk && c.Sortable);
            if (col is not null)
            {
                Func<TItem, IComparable?> keyFn = col.SortBy ?? (item => col.Value(item));
                seq = sortDesc.Value ? seq.OrderByDescending(keyFn) : seq.OrderBy(keyFn);
            }
        }

        return seq.ToList();
    }

    private WindowSlice ComputeVisibleWindow()
    {
        var all = filteredAndSorted!.Value;
        var total = all.Count;
        if (total == 0) return new WindowSlice(Array.Empty<TItem>(), 0, 0, 0, 0, 0);

        if (!Virtualize)
        {
            var size = Math.Max(1, PageSize);
            var totalPages = Math.Max(1, (total + size - 1) / size);
            var cur = Math.Clamp(ActivePage().Value, 1, totalPages);
            var skip = (cur - 1) * size;
            var slice = all.Skip(skip).Take(size).ToList();
            return new WindowSlice(slice, skip, skip + slice.Count, total, 0, 0);
        }

        var rowH = Math.Max(24, RowHeight);
        var viewH = Math.Max(120, ViewportHeight);
        var visibleCount = (int)Math.Ceiling((double)viewH / rowH);
        var firstVisible = Math.Max(0, (int)Math.Floor(scrollTop.Value / rowH));
        var start = Math.Max(0, firstVisible - Overscan);
        var end = Math.Min(total, firstVisible + visibleCount + Overscan);
        var topPad = start * rowH;
        var bottomPad = Math.Max(0, (total - end) * rowH);
        var rows = all.GetRange(start, end - start);
        return new WindowSlice(rows, start, end, total, topPad, bottomPad);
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

        ResetToFirstPage();
    }

    private Content RenderSortIcon(string colKey) => new Show(
        () => sortSelector!.Is(colKey),
        () => SvgEl("svg",
            Attr("aria-hidden", "true"),
            Attr("viewBox", "0 0 24 24"),
            Attr("class", () => "size-3.5 shrink-0 fill-none stroke-current text-m3-primary transition-transform duration-250 ease-m3-fast-spatial motion-reduce:transition-none " +
                (sortDesc.Value ? "rotate-180" : "rotate-0")),
            Attr("stroke-width", "2.2"),
            Attr("stroke-linecap", "round"),
            Attr("stroke-linejoin", "round"),
            SvgEl("path", Attr("d", "m5 12 7-7 7 7")),
            SvgEl("path", Attr("d", "M12 19V5"))),
        () => SvgEl("svg",
            Attr("aria-hidden", "true"),
            Attr("viewBox", "0 0 24 24"),
            Class("size-3.5 shrink-0 fill-none stroke-current opacity-40 transition-opacity duration-150 group-hover/md-sort:opacity-80"),
            Attr("stroke-width", "2"),
            Attr("stroke-linecap", "round"),
            Attr("stroke-linejoin", "round"),
            SvgEl("path", Attr("d", "m7 15 5 5 5-5")),
            SvgEl("path", Attr("d", "m7 9 5-5 5 5"))));

    private static string AlignTextClass(string? align) => align switch
    {
        "center" => "text-center",
        "end" => "text-end",
        _ => "text-start",
    };

    private static string SortButtonAlignClass(string? align) => align switch
    {
        "center" => "justify-center before:w-3.5 before:shrink-0 before:content-['']",
        "end" => "flex-row-reverse",
        _ => "",
    };

    protected override Node Build()
    {
        EnsureDefaults();

        const string rootClass = "flex w-full min-w-0 max-w-full flex-col gap-3";
        var containerClass = Virtualize
            ? "w-full overflow-auto rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low"
            : "w-full overflow-x-auto rounded-m3-md border border-m3-outline-variant bg-m3-surface-container-low";

        var theadClass = Virtualize
            ? "sticky top-0 z-10 border-b border-m3-outline-variant bg-m3-surface-container-high text-xs text-m3-on-surface-variant"
            : "border-b border-m3-outline-variant bg-m3-surface-container-high text-xs text-m3-on-surface-variant";

        return Div(
            Attr("data-slot", "md-data-table"),
            Virtualize ? (Content)Attr("data-virtualized", "true") : Spread(),
            Class(rootClass), Splat(Attributes, rootClass),
            Filterable
                ? Div(
                    Class("flex flex-wrap items-center justify-between gap-3"),
                    El("input",
                        Attr("type", "search"),
                        Attr("data-slot", "md-data-table-filter"),
                        Attr("placeholder", FilterPlaceholder),
                        Attr("aria-label", FilterPlaceholder),
                        Attr("value", () => query.Value),
                        OnInput(e => { query.Value = e.Value ?? ""; ResetToFirstPage(); }),
                        Class("h-10 w-full max-w-xs rounded-m3-full border border-m3-outline-variant bg-m3-surface-container-low px-4 text-sm text-m3-on-surface placeholder:text-m3-on-surface-variant outline-none focus-visible:border-m3-primary focus-visible:ring-2 focus-visible:ring-m3-primary/30")),
                    Virtualize
                        ? Span(
                            Class("text-xs text-m3-on-surface-variant tabular-nums"),
                            Text(() =>
                            {
                                var w = visibleWindow!.Value;
                                return w.Total == 0
                                    ? "0 rows"
                                    : $"Rendering {w.Rows.Count} of {w.Total} rows (rows {w.StartIdx + 1}–{w.EndIdx})";
                            }))
                        : Spread())
                : Spread(),
            Div(
                Attr("data-slot", "md-data-table-viewport"),
                Attr("tabindex", "0"),
                Class(containerClass + " min-w-0 focus-visible:ring-2 focus-visible:ring-m3-primary"),
                Style(Virtualize ? $"max-height:{Math.Max(120, ViewportHeight)}px" : ""),
                On("scroll", e =>
                {
                    if (!Virtualize) return;
                    var top = e.TargetScroll.Top;
                    if (Math.Abs(top - scrollTop.Peek()) >= 4)
                    {
                        scrollTop.Value = top;
                    }
                }),
                El("table",
                    string.IsNullOrWhiteSpace(MinWidthClass) ? (Content)Style($"min-width:{Columns.Count * 11}rem") : Spread(),
                    Class("w-full table-fixed text-start text-sm text-m3-on-surface " + MinWidthClass),
                    El("thead",
                        Class(theadClass),
                        El("tr",
                            Spread(Columns.Select((col, index) => (Content)El("th",
                                Attr("scope", "col"),
                                Attr("aria-sort", () => !col.Sortable ? null : (sortSelector!.Is(col.Key) ? (sortDesc.Value ? "descending" : "ascending") : "none")),
                                Class("h-11 px-4 align-middle font-medium whitespace-nowrap " + AlignTextClass(col.ResolveAlignment(index)) + (string.IsNullOrEmpty(col.Width) ? "" : " " + col.Width)),
                                col.Sortable
                                    ? Button(
                                        Attr("type", "button"),
                                        Attr("data-slot", "md-data-table-sort"),
                                        Attr("data-column", col.Key),
                                        Class("group/md-sort inline-flex cursor-pointer items-center gap-1.5 font-medium text-m3-on-surface-variant transition-colors duration-150 ease-m3-fast-effects hover:text-m3-on-surface outline-none focus-visible:underline " + SortButtonAlignClass(col.ResolveAlignment(index))),
                                        On("click", () => ToggleSort(col.Key)),
                                        Span(col.HeaderTemplate ?? new Slot(col.Header)),
                                        RenderSortIcon(col.Key))
                                    : Span(Class("font-medium text-m3-on-surface-variant"), col.HeaderTemplate ?? new Slot(col.Header)))).ToArray()))),
                    El("tbody",
                        Class("divide-y divide-m3-outline-variant/60"),
                        new Show(
                            () => filteredAndSorted!.Value.Count == 0,
                            () => El("tr",
                                El("td",
                                    Attr("colspan", Columns.Count.ToString()),
                                    Class("px-4 py-8 text-center text-sm text-m3-on-surface-variant"),
                                    EmptyText))),
                        When(
                            () => Virtualize && visibleWindow!.Value.TopPad > 0,
                            () => El("tr",
                                Attr("aria-hidden", "true"),
                                Class("border-0"),
                                El("td",
                                    Attr("colspan", Columns.Count.ToString()),
                                    Class("p-0"),
                                    Style(() => $"height:{visibleWindow!.Value.TopPad}px")))),
                        new For<TItem, object>(
                            () => visibleWindow!.Value.Rows,
                            item => RowKey?.Invoke(item) ?? (object)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(item),
                            item => El("tr",
                                Attr("data-slot", "md-data-table-row"),
                                Attr("data-selected", () => RowSelected?.Invoke(item) == true ? "true" : null),
                                Style(Virtualize ? $"height:{Math.Max(24, RowHeight)}px" : ""),
                                Attr("class", () => RowSelected?.Invoke(item) == true
                                    ? "bg-m3-secondary-container/45 transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-secondary-container/60"
                                    : "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/5"),
                                Spread(Columns.Select((col, index) => (Content)El("td",
                                    Class((col.CellTemplate is null ? "truncate " : "") + "h-11 px-4 align-middle leading-5 " + AlignTextClass(col.ResolveAlignment(index)) + " " + (col.CellClass ?? "text-m3-on-surface")),
                                    col.CellTemplate is { } template ? template.With(item) : (Content)(col.Value(item) ?? ""))).ToArray()))),
                        When(
                            () => Virtualize && visibleWindow!.Value.BottomPad > 0,
                            () => El("tr",
                                Attr("aria-hidden", "true"),
                                Class("border-0"),
                                El("td",
                                    Attr("colspan", Columns.Count.ToString()),
                                    Class("p-0"),
                                    Style(() => $"height:{visibleWindow!.Value.BottomPad}px"))))))),
            Virtualize
                ? Spread()
                : new MdPaginator
                {
                    Label = PaginatorLabel,
                    Page = ActivePage(),
                    PageSize = PageSize,
                    TotalItems = new Prop<int>(() => filteredAndSorted!.Value.Count),
                    OnPageChange = OnPageChange,
                });
    }
}
