using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Routing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>Shared reactive context propagated from <see cref="NavTabs"/> to child <see cref="NavTab"/> items.</summary>
internal sealed class NavTabsContext
{
    internal static readonly Context<NavTabsContext?> Current = new("NetWasmBlueprint.NavTabs.Context", null);

    private readonly Func<string> getVariant;
    private readonly Func<string> getOrientation;
    private readonly Func<string> getSize;
    private readonly Func<string?> getActiveValue;
    private readonly Action<string> selectValue;

    internal NavTabsContext(
        Func<string> getVariant,
        Func<string> getOrientation,
        Func<string> getSize,
        Func<string?> getActiveValue,
        Action<string> selectValue)
    {
        this.getVariant = getVariant;
        this.getOrientation = getOrientation;
        this.getSize = getSize;
        this.getActiveValue = getActiveValue;
        this.selectValue = selectValue;
    }

    internal string Variant => getVariant();

    internal string Orientation => getOrientation();

    internal string Size => getSize();

    internal string? ActiveValue => getActiveValue();

    internal void Select(string value) => selectValue(value);
}

/// <summary>
/// A navigation item inside <see cref="NavTabs"/>. Renders a semantic <c>&lt;a&gt;</c> when <see cref="Href"/> is set
/// (supporting explicit <see cref="Active"/>, parent <see cref="NavTabs.Value"/> selection, or automatic
/// <see cref="Router.Current"/> matching) and a native <c>&lt;button type="button"&gt;</c> otherwise.
/// </summary>
public sealed class NavTab : Component
{
    /// <summary>Optional key matched against the parent <see cref="NavTabs"/> active value and selected on click.</summary>
    public Prop<string?> Value { get; set; }

    /// <summary>
    /// Optional navigation URL. When non-whitespace at build time, renders an <c>&lt;a&gt;</c> element; otherwise
    /// renders a <c>&lt;button type="button"&gt;</c>.
    /// </summary>
    public Prop<string?> Href { get; set; }

    /// <summary>Optional explicit active override. When null, active state derives from parent selection or <see cref="Router.Current"/>.</summary>
    public Prop<bool?> Active { get; set; }

    /// <summary>Whether router-based matching requires an exact path match instead of a prefix match.</summary>
    public Prop<bool> Exact { get; set; } = false;

    /// <summary>Whether the tab is disabled and blocks click, selection, and navigation.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Optional leading icon content rendered before the tab label.</summary>
    public Slot? Icon { get; set; }

    /// <summary>Optional trailing badge or counter rendered after the tab label.</summary>
    public Slot? Badge { get; set; }

    /// <summary>The tab label or primary content.</summary>
    public Slot? ChildContent { get; set; }

    /// <summary>Optional click callback invoked when the tab is activated while enabled.</summary>
    public Action? OnClick { get; set; }

    /// <summary>The tab classes for the given variant, orientation, size, active state, and disabled state.</summary>
    public static string Classes(
        string? variant = "underline",
        string? orientation = "horizontal",
        string? size = "default",
        bool active = false,
        bool disabled = false)
    {
        var normalizedVariant = NavTabs.NormalizeVariant(variant);
        var normalizedOrientation = NavTabs.NormalizeOrientation(orientation);
        var normalizedSize = NavTabs.NormalizeSize(size);

        var baseClasses =
            "relative inline-flex shrink-0 cursor-pointer items-center gap-2 whitespace-nowrap font-medium outline-none transition-colors select-none " +
            "focus-visible:border-ring focus-visible:ring-[3px] focus-visible:ring-ring/50 " +
            "disabled:pointer-events-none disabled:opacity-50 [&_svg]:pointer-events-none [&_svg]:shrink-0";

        var sizeClasses = normalizedSize switch
        {
            "sm" => "px-2.5 py-1.5 text-xs",
            "lg" => "px-4 py-2.5 text-base",
            _ => "px-3 py-2 text-sm",
        };

        var alignmentClasses = normalizedOrientation == "vertical"
            ? "w-full justify-start text-start"
            : "justify-center";

        var visualClasses = normalizedVariant switch
        {
            "pill" => active
                ? "rounded-md bg-background text-foreground shadow-xs dark:border dark:border-input dark:bg-input/30"
                : "rounded-md text-muted-foreground hover:bg-background/50 hover:text-foreground",
            _ => normalizedOrientation == "vertical"
                ? active
                    ? "rounded-e-md border-s-2 border-primary bg-accent/50 text-foreground"
                    : "rounded-e-md border-s-2 border-transparent text-muted-foreground hover:border-border hover:bg-accent/30 hover:text-foreground"
                : active
                    ? "border-b-2 border-primary text-foreground"
                    : "border-b-2 border-transparent text-muted-foreground hover:border-border hover:text-foreground",
        };

        var disabledClasses = disabled ? " pointer-events-none opacity-50" : "";
        return baseClasses + " " + sizeClasses + " " + alignmentClasses + " " + visualClasses + disabledClasses;
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        var ctx = Use(NavTabsContext.Current);
        var isLink = !string.IsNullOrWhiteSpace(Href.Value);
        var children = BuildChildren();
        var classAndAttributes = Splat(
        [
            Attr("class", () => Classes(CurrentVariant(ctx), CurrentOrientation(ctx), CurrentSize(ctx), ResolveActive(ctx), Disabled.Value)),
            Splat(Attributes),
        ]);

        if (isLink)
        {
            return Html.A(
                Attr("data-slot", "nav-tab"),
                Attr("data-variant", () => CurrentVariant(ctx)),
                Attr("data-orientation", () => CurrentOrientation(ctx)),
                Attr("data-size", () => CurrentSize(ctx)),
                Attr("data-state", () => ResolveActive(ctx) ? "active" : "inactive"),
                Attr("data-disabled", () => Disabled.Value ? "true" : null),
                Attr("aria-current", () => ResolveActive(ctx) ? "page" : null),
                Attr("href", () => string.IsNullOrWhiteSpace(Href.Value) ? null : Href.Value),
                Attr("aria-disabled", () => Disabled.Value ? "true" : null),
                Attr("tabindex", () => Disabled.Value ? "-1" : null),
                On("click", e => HandleClick(e, ctx, isLink: true)),
                classAndAttributes,
                children);
        }

        return Html.Button(
            Attr("type", "button"),
            Attr("data-slot", "nav-tab"),
            Attr("data-variant", () => CurrentVariant(ctx)),
            Attr("data-orientation", () => CurrentOrientation(ctx)),
            Attr("data-size", () => CurrentSize(ctx)),
            Attr("data-state", () => ResolveActive(ctx) ? "active" : "inactive"),
            Attr("data-disabled", () => Disabled.Value ? "true" : null),
            Attr("aria-current", () => ResolveActive(ctx) ? "page" : null),
            Attr("disabled", () => Disabled.Value ? "" : null),
            On("click", e => HandleClick(e, ctx, isLink: false)),
            classAndAttributes,
            children);
    }

    private Content BuildChildren()
    {
        Content iconNode = Icon is null
            ? Spread()
            : Html.Span(
                Attr("data-slot", "nav-tab-icon"),
                Attr("aria-hidden", "true"),
                Class("inline-flex shrink-0 items-center justify-center [&>svg]:size-4"),
                Icon);

        Content labelNode = ChildContent is null
            ? Spread()
            : Html.Span(
                Attr("data-slot", "nav-tab-label"),
                Class("truncate"),
                ChildContent);

        Content badgeNode = Badge is null
            ? Spread()
            : Html.Span(
                Attr("data-slot", "nav-tab-badge"),
                Class("inline-flex shrink-0 items-center"),
                Badge);

        return Spread(iconNode, labelNode, badgeNode);
    }

    private void HandleClick(DomEvent e, NavTabsContext? ctx, bool isLink)
    {
        if (Disabled.Value)
        {
            e.PreventDefault();
            return;
        }

        var tabValue = Value.Value;
        if (ctx is not null && !string.IsNullOrWhiteSpace(tabValue))
        {
            ctx.Select(tabValue!);
        }

        OnClick?.Invoke();

        if (isLink
            && e.IsPlainClick
            && Router.Current is { } router
            && Href.Value is { } href
            && IsInAppPath(href))
        {
            e.PreventDefault();
            router.Navigate(href);
        }
    }

    private bool ResolveActive(NavTabsContext? ctx)
    {
        if (Active.Value is { } explicitActive)
        {
            return explicitActive;
        }

        var tabValue = Value.Value;
        if (ctx is not null && !string.IsNullOrWhiteSpace(tabValue))
        {
            return string.Equals(ctx.ActiveValue, tabValue, StringComparison.Ordinal);
        }

        var href = Href.Value;
        if (!string.IsNullOrWhiteSpace(href) && Router.Current is { } router)
        {
            return router.IsActive(href!, Exact.Value);
        }

        return false;
    }

    private static string CurrentVariant(NavTabsContext? ctx) => ctx?.Variant ?? "underline";

    private static string CurrentOrientation(NavTabsContext? ctx) => ctx?.Orientation ?? "horizontal";

    private static string CurrentSize(NavTabsContext? ctx) => ctx?.Size ?? "default";

    private static bool IsInAppPath(string href) =>
        href.StartsWith("/", StringComparison.Ordinal) && !href.StartsWith("//", StringComparison.Ordinal);
}
