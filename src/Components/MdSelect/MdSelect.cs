using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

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

    public Prop<bool> Clearable { get; set; } = false;
    public Prop<bool> FullWidth { get; set; } = false;
    public Slot? Leading { get; set; }
    public Prop<bool> Error { get; set; } = false;
    public Prop<string?> SupportingText { get; set; }

    internal static readonly Context<MdSelect?> Context = new("MaterialExpressive.MdSelect", null);
    private Signal<string?>? local;
    private Signal<string?> Active => Value ?? (local ??= new Signal<string?>(DefaultValue));

    internal bool CanClear() => Clearable.Value && !Disabled.Value && !string.IsNullOrEmpty(Active.Value);

    internal void Clear()
    {
        if (!CanClear()) return;
        Active.Value = null;
        OnValueChange?.Invoke("");
    }

    protected override Node Build()
    {
        Provide(Context, this);
        return new P.Select
        {
            Value = Active,
            OnValueChange = OnValueChange,
            Open = Open,
            DefaultOpen = DefaultOpen,
            OnOpenChange = OnOpenChange,
            Disabled = Disabled,
            Required = Required,
            Name = Name,
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-select"),
                Attr("class", () => FullWidth.Value ? "w-full" : ""),
                .. Attributes,
            ],
        }.Render();
    }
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
        var root = Use(MdSelect.Context);
        var filled = Variant == Variants.Filled;
        string TriggerClasses()
        {
            var shape = filled
                ? "rounded-t-m3-xs rounded-b-none border-b-2 bg-m3-surface-container-highest "
                : "rounded-m3-xs border bg-transparent focus-visible:ring-2 ";
            var colors = root?.Error.Value == true
                ? "border-m3-error text-m3-error focus-visible:ring-m3-error/30"
                : "border-m3-outline text-m3-on-surface data-[placeholder]:text-m3-on-surface-variant focus-visible:border-m3-primary focus-visible:ring-m3-primary/30";
            return "flex h-12 cursor-pointer items-center justify-between gap-2 px-3.5 text-sm outline-none " +
                "transition-[border-color,background-color,box-shadow] duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/8 " +
                "disabled:pointer-events-none disabled:opacity-38 " +
                (root?.FullWidth.Value == true ? "w-full min-w-0 " : "min-w-44 ") + shape + colors;
        }

        var trigger = new P.SelectTrigger
        {
            ChildContent = new Slot(() => new Content[]
            {
                root?.Leading is Slot leading
                    ? El("span", Class("shrink-0 [&>svg]:size-5"), Attr("aria-hidden", "true"), leading)
                    : Spread(),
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
                Attr("aria-invalid", () => root?.Error.Value == true ? "true" : null),
                Attr("class", TriggerClasses),
                .. Attributes,
            ],
        }.Render();

        if (root is null) return trigger;
        return El("div", Attr("class", () => root.FullWidth.Value ? "flex w-full flex-col gap-1" : "inline-flex w-fit flex-col gap-1"),
            El("div", Attr("class", () => root.FullWidth.Value ? "flex w-full items-center gap-1" : "inline-flex items-center gap-1"),
                trigger,
                new Show(root.CanClear, () =>
                    El("button", Attr("type", "button"), Attr("aria-label", "Clear"), Attr("data-slot", "md-select-clear"),
                        Class("inline-flex size-10 shrink-0 cursor-pointer items-center justify-center rounded-[20px] text-m3-on-surface-variant hover:bg-m3-on-surface/8 focus-visible:ring-2 focus-visible:ring-m3-primary"),
                        On("click", root.Clear),
                        SvgEl("svg", Attr("aria-hidden", "true"), Attr("viewBox", "0 0 24 24"),
                            Class("size-5 fill-none stroke-current"), Attr("stroke-width", "2"), Attr("stroke-linecap", "round"),
                            SvgEl("path", Attr("d", "M6 6l12 12M18 6 6 18")))))),
            new Show(() => !string.IsNullOrWhiteSpace(root.SupportingText.Value), () =>
                El("span", Attr("data-slot", "md-select-supporting"),
                    Attr("class", () => "ps-0.5 text-xs " + (root.Error.Value ? "text-m3-error" : "text-m3-on-surface-variant")),
                    Text(() => root.SupportingText.Value ?? ""))));
    }
}

/// <summary>Displays the currently selected option's text or placeholder.</summary>
public sealed class MdSelectValue : Component
{
    public string? Placeholder { get; set; }

    protected override Node Build() => new P.SelectValue
    {
        Placeholder = Placeholder,
        Attributes = [Attr("data-slot", "md-select-value"), Class("me-auto truncate"), .. Attributes],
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
                "not-open:hidden opacity-0 transition-[opacity,translate,scale] duration-200 ease-m3-fast-spatial open:opacity-100 open:scale-100 starting:open:opacity-0 starting:open:scale-95 " +
                "data-[side=bottom]:starting:open:-translate-y-1.5 data-[side=top]:starting:open:translate-y-1.5 motion-reduce:transition-none"),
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
                    "transition-colors duration-150 ease-m3-fast-effects hover:bg-m3-on-surface/10 data-[highlighted]:bg-m3-on-surface/10 data-[state=checked]:bg-m3-secondary-container data-[state=checked]:text-m3-on-secondary-container " +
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
