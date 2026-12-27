using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace NetWasmBlueprint;

/// <summary>
/// Material Design 3 Expressive select powered by <c>NwUi.Primitives</c> <c>Select</c> (keyboard navigation, typeahead, form integration).
/// </summary>
public sealed class MdSelect : Component
{
    public Signal<string?>? Value { get; set; }
    public string? DefaultValue { get; set; }
    public Action<string>? OnValueChange { get; set; }
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Prop<bool> Disabled { get; set; } = false;
    public bool Required { get; set; }
    public string? Name { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Select
    {
        Value = Value,
        DefaultValue = DefaultValue,
        OnValueChange = OnValueChange,
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        Disabled = Disabled,
        Required = Required,
        Name = Name,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-select"), .. Attributes],
    }.Render();
}

/// <summary>M3 outlined or filled select trigger box.</summary>
public sealed class MdSelectTrigger : Component
{
    public static class Variants
    {
        public const string Outlined = "outlined";
        public const string Filled = "filled";
    }

    public string Variant { get; set; } = Variants.Outlined;
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var content = ChildContent;
        var style = Variant == Variants.Filled
            ? "rounded-t-m3-xs rounded-b-none border-b-2 border-m3-outline bg-m3-surface-container-highest text-m3-on-surface hover:bg-m3-on-surface/8 focus-visible:border-m3-primary"
            : "rounded-m3-xs border border-m3-outline bg-transparent text-m3-on-surface hover:bg-m3-on-surface/8 focus-visible:border-m3-primary focus-visible:ring-2 focus-visible:ring-m3-primary/30";

        return new P.SelectTrigger
        {
            ChildContent = new Slot(() => new Content[]
            {
                content is null ? Spread() : content,
                SvgEl("svg",
                    Attr("aria-hidden", "true"),
                    Attr("viewBox", "0 0 24 24"),
                    Class("size-4 shrink-0 fill-none stroke-current opacity-75"),
                    Attr("stroke-width", "2"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    SvgEl("path", Attr("d", "m6 9 6 6 6-6"))),
            }),
            Attributes =
            [
                Attr("data-slot", "md-select-trigger"),
                Attr("data-variant", Variant == Variants.Filled ? Variants.Filled : Variants.Outlined),
                Class(
                    "flex h-12 min-w-44 cursor-pointer items-center justify-between gap-2 px-3.5 text-sm outline-none " +
                    "transition-[border-color,background-color,box-shadow] duration-150 data-[placeholder]:text-m3-on-surface-variant " +
                    "disabled:pointer-events-none disabled:opacity-38 " + style),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Displays the currently selected option's text or placeholder.</summary>
public sealed class MdSelectValue : Component
{
    public string? Placeholder { get; set; }

    protected override Node Build() => new P.SelectValue
    {
        Placeholder = Placeholder,
        Attributes = [Attr("data-slot", "md-select-value"), Class("truncate"), .. Attributes],
    }.Render();
}

/// <summary>Dropdown list surface for <see cref="MdSelectItem"/> options.</summary>
public sealed class MdSelectContent : Component
{
    public string Side { get; set; } = "bottom";
    public string Align { get; set; } = "start";
    public double SideOffset { get; set; } = 4;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.SelectContent
    {
        Side = Side,
        Align = Align,
        SideOffset = SideOffset,
        CollisionPadding = 8,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-select-content"),
            Class(
                "max-h-[min(20rem,var(--nwui-available-height))] min-w-[max(11rem,var(--nwui-anchor-width))] overflow-x-hidden overflow-y-auto " +
                "rounded-m3-md bg-m3-surface-container p-1.5 text-m3-on-surface shadow-m3-2 outline-hidden " +
                "not-open:hidden opacity-0 transition-[opacity,translate] duration-150 open:opacity-100 starting:open:opacity-0 " +
                "data-[side=bottom]:starting:open:-translate-y-1 data-[side=top]:starting:open:translate-y-1 motion-reduce:transition-none"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Selectable option inside <see cref="MdSelectContent"/>.</summary>
public sealed class MdSelectItem : Component
{
    public string Value { get; set; } = "";
    public string? TextValue { get; set; }
    public Prop<bool> Disabled { get; set; } = false;
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var content = ChildContent;
        var text = TextValue ?? Value;
        return new P.SelectItem
        {
            Value = Value,
            TextValue = TextValue,
            Disabled = Disabled,
            ChildContent = new Slot(() => new Content[]
            {
                content is null ? Text(text) : content,
                SvgEl("svg",
                    Attr("aria-hidden", "true"),
                    Attr("viewBox", "0 0 24 24"),
                    Class("absolute end-3 size-4 fill-none stroke-current opacity-0 group-data-[state=checked]/md-select-item:opacity-100"),
                    Attr("stroke-width", "2.5"),
                    Attr("stroke-linecap", "round"),
                    Attr("stroke-linejoin", "round"),
                    SvgEl("path", Attr("d", "M20 6 9 17l-5-5"))),
            }),
            Attributes =
            [
                Attr("data-slot", "md-select-item"),
                Class(
                    "group/md-select-item relative flex w-full cursor-pointer items-center gap-2 rounded-m3-sm py-2.5 ps-3 pe-9 text-sm outline-hidden select-none " +
                    "transition-colors duration-100 hover:bg-m3-on-surface/10 data-[highlighted]:bg-m3-on-surface/10 data-[state=checked]:bg-m3-secondary-container data-[state=checked]:text-m3-on-secondary-container " +
                    "data-[disabled]:pointer-events-none data-[disabled]:opacity-38"),
                .. Attributes,
            ],
        }.Render();
    }
}

/// <summary>Groups related <see cref="MdSelectItem"/> options.</summary>
public sealed class MdSelectGroup : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.SelectGroup
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-select-group"), .. Attributes],
    }.Render();
}

/// <summary>Heading label inside an <see cref="MdSelectGroup"/>.</summary>
public sealed class MdSelectLabel : Component
{
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.SelectLabel
    {
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-select-label"), Class("px-3 py-1.5 text-xs font-semibold text-m3-on-surface-variant"), .. Attributes],
    }.Render();
}

/// <summary>Divider between select groups.</summary>
public sealed class MdSelectSeparator : Component
{
    protected override Node Build() => new P.SelectSeparator
    {
        Attributes = [Attr("data-slot", "md-select-separator"), Class("my-1 h-px bg-m3-outline-variant/70"), .. Attributes],
    }.Render();
}
