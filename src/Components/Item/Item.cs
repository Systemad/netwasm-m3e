using System;
using NetWasm.UI;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// A flexible, composable list item container supporting visual variants (<c>default</c>, <c>outline</c>, <c>muted</c>),
/// sizes (<c>default</c>, <c>sm</c>), and polymorphic rendering as <c>&lt;div&gt;</c>, <c>&lt;a&gt;</c>, or <c>&lt;button&gt;</c>.
/// </summary>
public sealed class Item : Component
{
    /// <summary>Visual style variant: <c>default</c>, <c>outline</c>, or <c>muted</c>.</summary>
    public Prop<string> Variant { get; set; } = "default";

    /// <summary>Padding and typography size variant: <c>default</c> or <c>sm</c>.</summary>
    public Prop<string> Size { get; set; } = "default";

    /// <summary>
    /// Element tag to render: <c>"a"</c> for an anchor, <c>"button"</c> for a native button, or <c>null</c> for a <c>&lt;div&gt;</c>.
    /// Read when the component builds.
    /// </summary>
    public string? AsChild { get; set; }

    /// <summary>Destination URL applied when <see cref="AsChild"/> is <c>"a"</c>.</summary>
    public Prop<string?> Href { get; set; }

    /// <summary>
    /// Applies interactive hover and focus styling on <c>&lt;div&gt;</c> items.
    /// Items rendered with <see cref="AsChild"/> set to <c>"a"</c> or <c>"button"</c> are automatically interactive.
    /// </summary>
    public Prop<bool> Interactive { get; set; } = false;

    /// <summary>The item content, typically composed from <see cref="ItemMedia"/>, <see cref="ItemContent"/>, and <see cref="ItemActions"/>.</summary>
    public Slot? ChildContent { get; set; }

    /// <summary>Normalizes the visual variant to <c>default</c>, <c>outline</c>, or <c>muted</c>.</summary>
    public static string NormalizeVariant(string? variant) => variant switch
    {
        "outline" => "outline",
        "muted" => "muted",
        _ => "default",
    };

    /// <summary>Normalizes the size variant to <c>default</c> or <c>sm</c>.</summary>
    public static string NormalizeSize(string? size) => size == "sm" ? "sm" : "default";

    /// <summary>Normalizes <see cref="AsChild"/> to <c>a</c>, <c>button</c>, or <c>div</c>.</summary>
    public static string NormalizeAsChild(string? asChild)
    {
        if (string.Equals(asChild, "a", StringComparison.OrdinalIgnoreCase))
        {
            return "a";
        }

        if (string.Equals(asChild, "button", StringComparison.OrdinalIgnoreCase))
        {
            return "button";
        }

        return "div";
    }

    /// <summary>The item container classes for the given variant, size, and interactive state.</summary>
    public static string Classes(string? variant = "default", string? size = "default", bool interactive = false) =>
        "group relative flex w-full flex-wrap items-center gap-3 rounded-lg text-start" +
        (interactive ? " transition-colors outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2" : "") +
        NormalizeVariant(variant) switch
        {
            "outline" => interactive
                ? " border border-border bg-background hover:bg-accent hover:text-accent-foreground"
                : " border border-border bg-background",
            "muted" => interactive
                ? " bg-muted hover:bg-muted/80"
                : " bg-muted",
            _ => interactive
                ? " hover:bg-accent hover:text-accent-foreground"
                : "",
        } +
        (NormalizeSize(size) == "sm" ? " px-3 py-2 text-sm" : " px-4 py-3");

    /// <inheritdoc />
    protected override Node Build()
    {
        var element = NormalizeAsChild(AsChild);
        if (element == "a")
        {
            return A(
                Attr("data-slot", "item"),
                Attr("data-variant", () => NormalizeVariant(Variant.Value)),
                Attr("data-size", () => NormalizeSize(Size.Value)),
                Attr("data-interactive", "true"),
                Attr("href", () => string.IsNullOrWhiteSpace(Href.Value) ? null : Href.Value),
                Splat([Class(() => Classes(Variant.Value, Size.Value, interactive: true)), .. Attributes]),
                ChildContent is null ? Spread() : ChildContent);
        }

        if (element == "button")
        {
            return Button(
                Attr("type", "button"),
                Attr("data-slot", "item"),
                Attr("data-variant", () => NormalizeVariant(Variant.Value)),
                Attr("data-size", () => NormalizeSize(Size.Value)),
                Attr("data-interactive", "true"),
                Splat([Class(() => Classes(Variant.Value, Size.Value, interactive: true)), .. Attributes]),
                ChildContent is null ? Spread() : ChildContent);
        }

        var inGroup = Use(ItemGroup.InGroup);
        return Div(
            Attr("data-slot", "item"),
            inGroup ? Attr("role", "listitem") : Spread(),
            Attr("data-variant", () => NormalizeVariant(Variant.Value)),
            Attr("data-size", () => NormalizeSize(Size.Value)),
            Attr("data-interactive", () => Interactive.Value ? "true" : null),
            Splat([Class(() => Classes(Variant.Value, Size.Value, Interactive.Value)), .. Attributes]),
            ChildContent is null ? Spread() : ChildContent);
    }
}
