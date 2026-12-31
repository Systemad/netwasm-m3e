using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;
using P = NetWasm.UI.Primitives;

namespace MaterialExpressive;

/// <summary>
/// Material Design 3 Expressive hover card powered by <c>NwUi.Primitives</c> <c>Tooltip</c> for zero-JS hover and focus preview cards.
/// Compose with <see cref="MdHoverCardTrigger"/> and <see cref="MdHoverCardContent"/>.
/// </summary>
public sealed class MdHoverCard : Component
{
    public Signal<bool>? Open { get; set; }
    public bool DefaultOpen { get; set; }
    public Action<bool>? OnOpenChange { get; set; }

    /// <summary>Delay in milliseconds before opening on hover (defaults to 250ms).</summary>
    public int? OpenDelayMs { get; set; } = 250;

    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.Tooltip
    {
        Open = Open,
        DefaultOpen = DefaultOpen,
        OnOpenChange = OnOpenChange,
        DelayMs = OpenDelayMs,
        ChildContent = ChildContent,
        Attributes = [Attr("data-slot", "md-hover-card"), .. Attributes],
    }.Render();
}

/// <summary>Interactive trigger that reveals <see cref="MdHoverCardContent"/> on hover or keyboard focus.</summary>
public sealed class MdHoverCardTrigger : Component
{
    public string Variant { get; set; } = "link";
    public Slot? ChildContent { get; set; }

    protected override Node Build()
    {
        var cls = Variant == "none"
            ? ""
            : "inline-flex cursor-pointer items-center gap-1 rounded-m3-xs font-medium text-m3-primary underline-offset-4 hover:underline outline-none focus-visible:ring-2 focus-visible:ring-m3-primary focus-visible:ring-offset-2 focus-visible:ring-offset-m3-surface";

        return new P.TooltipTrigger
        {
            ChildContent = ChildContent,
            Attributes = string.IsNullOrEmpty(cls)
                ? [Attr("data-slot", "md-hover-card-trigger"), .. Attributes]
                : [Attr("data-slot", "md-hover-card-trigger"), Class(cls), .. Attributes],
        }.Render();
    }
}

/// <summary>Elevated M3 card surface revealed by <see cref="MdHoverCardTrigger"/>.</summary>
public sealed class MdHoverCardContent : Component
{
    public string Side { get; set; } = "bottom";
    public string Align { get; set; } = "center";
    public double SideOffset { get; set; } = 8;
    public Slot? ChildContent { get; set; }

    protected override Node Build() => new P.TooltipContent
    {
        Side = Side,
        Align = Align,
        SideOffset = SideOffset,
        CollisionPadding = 12,
        ChildContent = ChildContent,
        Attributes =
        [
            Attr("data-slot", "md-hover-card-content"),
            Class(
                "w-80 rounded-m3-lg border border-m3-outline-variant bg-m3-surface-container p-4 text-start text-sm text-m3-on-surface shadow-m3-3 outline-hidden " +
                "not-open:hidden opacity-0 transition-[opacity,translate,scale] duration-200 ease-m3-fast-spatial " +
                "open:opacity-100 open:scale-100 starting:open:opacity-0 starting:open:scale-95 data-[side=bottom]:starting:open:-translate-y-1.5 data-[side=top]:starting:open:translate-y-1.5 motion-reduce:transition-none"),
            .. Attributes,
        ],
    }.Render();
}
