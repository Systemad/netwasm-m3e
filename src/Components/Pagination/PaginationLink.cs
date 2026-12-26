using System;
using NetWasm.UI;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// A page navigation control inside <see cref="PaginationItem"/>. Renders an anchor (<c>&lt;a&gt;</c>) when
/// <see cref="Href"/> is non-empty, or a native <c>&lt;button type="button"&gt;</c> otherwise, using outline styling
/// when active and ghost styling when inactive.
/// </summary>
public sealed class PaginationLink : Component
{
    /// <summary>Whether this link represents the active current page.</summary>
    public Prop<bool> IsActive { get; set; } = false;

    /// <summary>Button size variant: <c>icon</c>, <c>default</c>, <c>sm</c>, or <c>lg</c>.</summary>
    public Prop<string> Size { get; set; } = "icon";

    /// <summary>Optional navigation URL. When non-whitespace at build time, renders an <c>&lt;a&gt;</c> element; otherwise renders a <c>&lt;button type="button"&gt;</c>.</summary>
    public Prop<string?> Href { get; set; }

    /// <summary>Disables activation, navigation, and click callbacks for this link.</summary>
    public Prop<bool> Disabled { get; set; } = false;

    /// <summary>Optional click callback invoked when the link is activated while enabled.</summary>
    public Action? OnClick { get; set; }

    /// <summary>The page number, label, or icon content rendered inside the link.</summary>
    public Slot? ChildContent { get; set; }

    /// <summary>Normalizes the size variant to <c>icon</c>, <c>default</c>, <c>sm</c>, or <c>lg</c>.</summary>
    public static string NormalizeSize(string? size) => size switch
    {
        "default" => "default",
        "sm" => "sm",
        "lg" => "lg",
        _ => "icon",
    };

    /// <summary>Computes self-contained Kit-styled button classes for the given active state and size.</summary>
    public static string Classes(bool isActive = false, string? size = "icon")
    {
        const string baseClasses =
            "inline-flex shrink-0 cursor-pointer items-center justify-center gap-2 whitespace-nowrap rounded-md text-sm font-medium transition-all outline-none select-none " +
            "focus-visible:border-ring focus-visible:ring-[3px] focus-visible:ring-ring/50 " +
            "disabled:pointer-events-none disabled:opacity-50 data-[disabled]:pointer-events-none data-[disabled]:opacity-50 " +
            "[&_svg]:pointer-events-none [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4";

        var variantClasses = isActive
            ? "border bg-background shadow-xs hover:bg-accent hover:text-accent-foreground dark:border-input dark:bg-input/30 dark:hover:bg-input/50"
            : "hover:bg-accent hover:text-accent-foreground dark:hover:bg-accent/50";

        var sizeClasses = NormalizeSize(size) switch
        {
            "sm" => "h-8 gap-1.5 rounded-md px-3 has-[>svg]:px-2.5",
            "lg" => "h-10 rounded-md px-6 has-[>svg]:px-4",
            "default" => "h-9 px-4 py-2 has-[>svg]:px-3",
            _ => "size-9",
        };

        return baseClasses + " " + variantClasses + " " + sizeClasses;
    }

    /// <inheritdoc />
    protected override Node Build()
    {
        var isLink = !string.IsNullOrWhiteSpace(Href.Value);
        var children = ChildContent is null ? Spread() : ChildContent;

        if (isLink)
        {
            return A(
                Attr("data-slot", "pagination-link"),
                Attr("data-active", () => IsActive.Value ? "true" : null),
                Attr("data-state", () => IsActive.Value ? "active" : "inactive"),
                Attr("data-size", () => NormalizeSize(Size.Value)),
                Attr("data-disabled", () => Disabled.Value ? "" : null),
                Attr("aria-current", () => IsActive.Value ? "page" : null),
                Attr("href", () => string.IsNullOrWhiteSpace(Href.Value) ? null : Href.Value),
                Attr("aria-disabled", () => Disabled.Value ? "true" : null),
                Attr("tabindex", () => Disabled.Value ? "-1" : null),
                On("click", e => HandleClick(e, isLink: true)),
                Splat([Class(() => Classes(IsActive.Value, Size.Value)), .. Attributes]),
                children);
        }

        return Button(
            Attr("type", "button"),
            Attr("data-slot", "pagination-link"),
            Attr("data-active", () => IsActive.Value ? "true" : null),
            Attr("data-state", () => IsActive.Value ? "active" : "inactive"),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-disabled", () => Disabled.Value ? "" : null),
            Attr("aria-current", () => IsActive.Value ? "page" : null),
            Attr("disabled", () => Disabled.Value ? "" : null),
            On("click", e => HandleClick(e, isLink: false)),
            Splat([Class(() => Classes(IsActive.Value, Size.Value)), .. Attributes]),
            children);
    }

    private void HandleClick(DomEvent e, bool isLink)
    {
        if (Disabled.Value)
        {
            if (isLink)
            {
                e.PreventDefault();
            }

            return;
        }

        OnClick?.Invoke();
    }
}
