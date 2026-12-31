using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive search bar and expandable search view powered by <c>NwUi.Primitives</c> <c>Command</c>.
/// </summary>
public sealed class MdSearchBar : Component
{
    public Signal<string>? Search { get; set; }
    public bool ShouldFilter { get; set; } = true;
    public string Label { get; set; } = "Search";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Command
    {
        Search = Search,
        ShouldFilter = ShouldFilter,
        Label = Label,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-search-bar"),
            Class("flex w-full flex-col overflow-hidden rounded-[28px] bg-m3-surface-container-high text-m3-on-surface shadow-m3-1 transition-[box-shadow,background-color] duration-200 ease-m3-default-effects focus-within:bg-m3-surface-container-highest focus-within:shadow-m3-2 motion-reduce:transition-none"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Pill search input row with leading magnifying glass icon.</summary>
public sealed class MdSearchInput : Component
{
    public string Placeholder { get; set; } = "Search...";
    public string AriaLabel { get; set; } = "Search";

    protected override Node Build() => Div(
        Attr("data-slot", "md-search-input-wrapper"),
        Class("flex h-14 items-center gap-3 px-4"),
        SvgEl("svg",
            Attr("aria-hidden", "true"),
            Attr("viewBox", "0 0 24 24"),
            Class("size-5 shrink-0 fill-none stroke-current text-m3-on-surface-variant"),
            Attr("stroke-width", "2"),
            Attr("stroke-linecap", "round"),
            Attr("stroke-linejoin", "round"),
            SvgEl("circle", Attr("cx", "11"), Attr("cy", "11"), Attr("r", "8")),
            SvgEl("path", Attr("d", "m21 21-4.3-4.3"))),
        new P.CommandInput
        {
            Attributes =
            [
                Attr("data-slot", "md-search-input"),
                Attr("placeholder", Placeholder),
                Attr("aria-label", AriaLabel),
                Class("h-full min-w-0 flex-1 bg-transparent text-base text-m3-on-surface placeholder:text-m3-on-surface-variant outline-none"),
                .. Attributes,
            ],
        });
}

/// <summary>Scrollable suggestions list below <see cref="MdSearchInput"/>.</summary>
public sealed class MdSearchList : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.CommandList
    {
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-search-list"),
            Class("max-h-72 overflow-y-auto border-t border-m3-outline-variant/60 p-2"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Selectable search result item.</summary>
public sealed class MdSearchItem : Component
{
    public string Value { get; set; } = "";
    public string[]? Keywords { get; set; }
    public Prop<bool> Disabled { get; set; } = false;
    public Action<string>? OnSelect { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.CommandItem
    {
        Value = Value,
        Keywords = Keywords,
        Disabled = Disabled,
        OnSelect = OnSelect,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-search-item"),
            Class(
                "flex w-full cursor-pointer items-center gap-3 rounded-m3-md px-3 py-2.5 text-sm text-m3-on-surface outline-hidden select-none " +
                "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/8 data-[selected=true]:bg-m3-secondary-container data-[selected=true]:text-m3-on-secondary-container " +
                "data-[disabled=true]:pointer-events-none data-[disabled=true]:opacity-38"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Empty state shown when no <see cref="MdSearchItem"/> matches the query.</summary>
public sealed class MdSearchEmpty : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.CommandEmpty
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-search-empty"), Class("py-6 text-center text-sm text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}
