using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>Shares hover delay timing across descendant <see cref="MdTooltip"/> instances.</summary>
public sealed class MdTooltipProvider : Component
{
    public int DelayMs { get; set; } = 350;
    public int SkipDelayMs { get; set; } = 250;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.TooltipProvider
    {
        DelayMs = DelayMs,
        SkipDelayMs = SkipDelayMs,
        ChildContent = ChildContent,
    }.Render();
}

/// <summary>Material Design 3 plain or rich tooltip powered by <c>NwUi.Primitives</c> <c>Tooltip</c>.</summary>
public sealed class MdTooltip : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }
    public int? DelayMs { get; set; }
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Tooltip
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        DelayMs = DelayMs,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-tooltip"), .. Attributes],
    }.Render();
}

/// <summary>Button trigger that shows the tooltip on hover or keyboard focus. Pass <c>Variant="none"</c> for custom styling.</summary>
public sealed class MdTooltipTrigger : Component
{
    public string Variant { get; set; } = "outlined";
    public string Size { get; set; } = "sm";
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.TooltipTrigger
    {
        ChildContent = ChildContent,
        Attributes = Variant == "none"
            ? [Attr("data-slot", "md-tooltip-trigger"), .. Attributes]
            : [Attr("data-slot", "md-tooltip-trigger"), Class(MdButton.Classes(Variant, Size)), .. Attributes],
    }.Render();
}

/// <summary>Tooltip popup supporting <c>plain</c> (inverse surface) and <c>rich</c> (<c>surface-container</c> card) variants.</summary>
public sealed class MdTooltipContent : Component
{
    public static class Variants
    {
        public const string Plain = "plain";
        public const string Rich = "rich";
    }

    public string Variant { get; set; } = Variants.Plain;
    public string Side { get; set; } = "top";
    public string Align { get; set; } = "center";
    public double SideOffset { get; set; } = 6;
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var style = Variant == Variants.Rich
            ? "max-w-72 rounded-m3-md bg-m3-surface-container px-4 py-3 text-sm text-m3-on-surface shadow-m3-2"
            : "rounded-m3-xs bg-m3-on-surface px-2.5 py-1 text-xs font-medium text-m3-surface shadow-m3-1";

        return new P.TooltipContent
        {
            Side = Side,
            Align = Align,
            SideOffset = SideOffset,
            CollisionPadding = 8,
            ChildContent = ChildContent,
            Attributes =
            [
                Attr("data-slot", "md-tooltip-content"),
                Attr("data-variant", Variant == Variants.Rich ? Variants.Rich : Variants.Plain),
                Class(
                    "not-open:hidden opacity-0 transition-[opacity,translate,scale] duration-200 ease-m3-fast-spatial " +
                    "open:opacity-100 open:scale-100 starting:open:opacity-0 starting:open:scale-92 data-[side=top]:starting:open:translate-y-1.5 data-[side=bottom]:starting:open:-translate-y-1.5 motion-reduce:transition-none " + style),
                .. Attributes,
            ],
        }.Render();
    }
}
