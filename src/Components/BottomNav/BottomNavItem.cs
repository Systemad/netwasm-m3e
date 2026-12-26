using System;
using NetWasm.UI;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// A destination item inside a <see cref="BottomNav"/>. Renders a native anchor (<c>&lt;a&gt;</c>) when <see cref="Href"/>
/// is set, or a native <c>&lt;button type="button"&gt;</c> otherwise, reflecting active state from the parent <see cref="BottomNav"/>.
/// </summary>
public sealed class BottomNavItem : Component
{
    /// <summary>The base Tailwind classes for a bottom navigation item, maintaining a 56px minimum height and 44px minimum width.</summary>
    public const string Classes =
        "relative flex min-h-[56px] min-w-[44px] flex-1 flex-col items-center justify-center gap-1 rounded-xl px-2 py-2 text-xs font-medium no-underline transition-colors select-none " +
        "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 " +
        "data-[state=active]:bg-accent/60 data-[state=active]:text-primary " +
        "data-[state=inactive]:text-muted-foreground data-[state=inactive]:hover:bg-accent/40 data-[state=inactive]:hover:text-foreground " +
        "data-[disabled]:pointer-events-none data-[disabled]:opacity-50";

    /// <summary>The base Tailwind classes for the visible destination label.</summary>
    public const string LabelClasses = "max-w-full truncate leading-none";

    /// <summary>The base Tailwind classes for a string badge positioned over an icon.</summary>
    public const string BadgeClasses =
        "pointer-events-none absolute -top-1.5 -end-2.5 inline-flex min-w-4 items-center justify-center rounded-full bg-primary px-1 text-[10px] font-semibold leading-4 text-primary-foreground";

    /// <summary>The base Tailwind classes for a string badge rendered inline when no icon is provided.</summary>
    public const string InlineBadgeClasses =
        "inline-flex min-w-4 items-center justify-center rounded-full bg-primary px-1.5 text-[10px] font-semibold leading-4 text-primary-foreground";

    /// <summary>Unique value compared against the parent <see cref="BottomNav"/> selection to determine active state.</summary>
    public Prop<string> Value { get; set; } = "";

    /// <summary>Destination text label. Remains accessible to assistive technologies even when <see cref="BottomNav.ShowLabels"/> is <c>false</c>.</summary>
    public Prop<string> Label { get; set; } = "";

    /// <summary>Optional navigation URL. When non-empty, renders an <c>&lt;a&gt;</c> element; otherwise renders a <c>&lt;button type="button"&gt;</c>.</summary>
    public Prop<string?> Href { get; set; }

    /// <summary>Optional short badge text (such as an unread count) displayed on the item.</summary>
    public Prop<string?> Badge { get; set; }

    /// <summary>Disables activation, navigation, and click callbacks for this destination.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Optional icon slot rendered above the label.</summary>
    public Slot? Icon { get; set; }

    /// <summary>Optional custom badge slot taking precedence over <see cref="Badge"/>.</summary>
    public Slot? BadgeContent { get; set; }

    /// <summary>Callback invoked when an enabled destination is activated, after the parent selection updates.</summary>
    public Action? OnClick { get; set; }

    /// <inheritdoc />
    protected override Node Build()
    {
        var ctx = Use(BottomNav.NavContext.Current);
        return Span(
            Class("contents"),
            When(() => HasHref(), () => BuildLink(ctx)),
            When(() => !HasHref(), () => BuildButton(ctx)));
    }

    private Node BuildLink(BottomNav.NavContext? ctx) => A(
        Attr("data-slot", "bottom-nav-item"),
        Attr("data-value", () => Value.Value ?? ""),
        Attr("data-state", () => IsActive(ctx) ? "active" : "inactive"),
        Attr("data-disabled", () => Disabled.Value ? "" : null),
        Attr("href", () => Href.Value),
        Attr("aria-current", () => IsActive(ctx) ? "page" : null),
        Attr("aria-disabled", () => Disabled.Value ? "true" : null),
        Attr("tabindex", () => Disabled.Value ? "-1" : null),
        On("click", (DomEvent e) => HandleClick(ctx, e, isLink: true)),
        Class(Classes),
        Splat(Attributes, Classes),
        BuildVisuals(ctx));

    private Node BuildButton(BottomNav.NavContext? ctx) => Button(
        Attr("type", "button"),
        Attr("data-slot", "bottom-nav-item"),
        Attr("data-value", () => Value.Value ?? ""),
        Attr("data-state", () => IsActive(ctx) ? "active" : "inactive"),
        Attr("data-disabled", () => Disabled.Value ? "" : null),
        Attr("disabled", () => Disabled.Value ? "" : null),
        Attr("aria-pressed", () => IsActive(ctx) ? "true" : "false"),
        On("click", (DomEvent e) => HandleClick(ctx, e, isLink: false)),
        Class(Classes),
        Splat(Attributes, Classes),
        BuildVisuals(ctx));

    private Content BuildVisuals(BottomNav.NavContext? ctx) => Spread(
        BuildIconAndBadge(),
        Span(
            Attr("data-slot", "bottom-nav-label"),
            Attr("class", () => IsShowingLabels(ctx) ? LabelClasses : "sr-only"),
            Text(() => Label.Value ?? "")));

    private Content BuildIconAndBadge()
    {
        if (Icon is not null)
        {
            return Span(
                Attr("data-slot", "bottom-nav-icon"),
                Class("relative inline-flex items-center justify-center [&>svg]:size-5"),
                Icon,
                BadgeContent is not null
                    ? Span(
                        Attr("data-slot", "bottom-nav-badge"),
                        Class("pointer-events-none absolute -top-1.5 -end-2.5 inline-flex items-center justify-center"),
                        BadgeContent)
                    : When(
                        () => HasBadge(),
                        () => Span(
                            Attr("data-slot", "bottom-nav-badge"),
                            Class(BadgeClasses),
                            Text(() => Badge.Value ?? ""))));
        }

        if (BadgeContent is not null)
        {
            return Span(
                Attr("data-slot", "bottom-nav-badge"),
                Class("inline-flex items-center justify-center"),
                BadgeContent);
        }

        return When(
            () => HasBadge(),
            () => Span(
                Attr("data-slot", "bottom-nav-badge"),
                Class(InlineBadgeClasses),
                Text(() => Badge.Value ?? "")));
    }

    private bool HasHref()
    {
        var href = Href.Value;
        return href is not null && !string.IsNullOrWhiteSpace(href);
    }

    private bool HasBadge()
    {
        var badge = Badge.Value;
        return badge is not null && !string.IsNullOrWhiteSpace(badge);
    }

    private bool IsActive(BottomNav.NavContext? ctx)
    {
        if (ctx is null)
        {
            return false;
        }

        var active = ctx.ActiveValue;
        var current = Value.Value;
        return active is not null
            && current is not null
            && string.Equals(active, current, StringComparison.Ordinal);
    }

    private static bool IsShowingLabels(BottomNav.NavContext? ctx) => ctx?.ShowLabels ?? true;

    private void HandleClick(BottomNav.NavContext? ctx, DomEvent e, bool isLink)
    {
        if (Disabled.Value)
        {
            if (isLink)
            {
                e.PreventDefault();
            }

            return;
        }

        var current = Value.Value ?? "";
        ctx?.Select(current);
        OnClick?.Invoke();
    }
}
