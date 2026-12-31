using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive non-modal popover anchored to its trigger, powered by <c>NwUi.Primitives</c> <c>Popover</c>.
/// Compose with <see cref="MdPopoverTrigger"/>, <see cref="MdPopoverContent"/>, and <see cref="MdPopoverClose"/>.
/// </summary>
public sealed class MdPopover : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Popover
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-popover"), .. Attributes],
    }.Render();
}

/// <summary>Trigger button that toggles the parent <see cref="MdPopover"/>. Pass <c>Variant="none"</c> for custom triggers.</summary>
public sealed class MdPopoverTrigger : Component
{
    public string Variant { get; set; } = "tonal";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.PopoverTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-popover-trigger"), .. Attributes]
            : [Attr("data-slot", "md-popover-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Elevated M3 popover surface (<c>rounded-m3-lg</c>, <c>surface-container</c>, elevation 3) anchored to its trigger.</summary>
public sealed class MdPopoverContent : Component
{
    public string Side { get; set; } = "bottom";
    public string Align { get; set; } = "center";
    public double SideOffset { get; set; } = 10;
    public double AlignOffset { get; set; }
    public bool AutoFocus { get; set; } = true;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.PopoverContent
    {
        Side = Side,
        Align = Align,
        SideOffset = SideOffset,
        AlignOffset = AlignOffset,
        CollisionPadding = 12,
        AutoFocus = AutoFocus,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-popover-content"),
            Class(
                "w-auto min-w-48 max-w-[min(20rem,calc(100vw-1.5rem))] rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container p-4 text-start text-sm text-m3-on-surface shadow-m3-3 outline-hidden " +
                "not-open:hidden opacity-0 transition-[opacity,translate,scale] duration-200 ease-m3-fast-spatial " +
                "open:opacity-100 open:scale-100 starting:open:opacity-0 starting:open:scale-95 " +
                "data-[side=bottom]:starting:open:-translate-y-1.5 data-[side=top]:starting:open:translate-y-1.5 " +
                "data-[side=left]:starting:open:translate-x-1.5 rtl:data-[side=left]:starting:open:translate-x-1.5 " +
                "data-[side=right]:starting:open:-translate-x-1.5 rtl:data-[side=right]:starting:open:-translate-x-1.5 motion-reduce:transition-none"),
            .. Attributes,
        ],
    }.Render();
}

/// <summary>Button that closes the parent <see cref="MdPopover"/>. Defaults to M3 <c>text</c> button style.</summary>
public sealed class MdPopoverClose : Component
{
    public string Variant { get; set; } = "text";
    public string Size { get; set; } = "xs";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.PopoverClose
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-popover-close"), .. Attributes]
            : [Attr("data-slot", "md-popover-close"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}
