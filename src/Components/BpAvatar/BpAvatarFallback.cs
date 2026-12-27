using NetWasm.UI;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>
/// Displays fallback content (such as initials or an icon) inside an <see cref="BpAvatar"/> while its image
/// is loading, when no image is provided, or when image loading fails.
/// </summary>
public sealed class BpAvatarFallback : Component
{
    /// <summary>The base Tailwind classes for the fallback container.</summary>
    public const string Classes = "flex size-full items-center justify-center rounded-full bg-muted font-medium text-muted-foreground select-none";

    /// <summary>The fallback content, such as initials or an icon.</summary>
    public Slot? ChildContent { get; set; }

    /// <inheritdoc />
    protected override Node Build()
    {
        var ctx = Use(AvatarContext.Current);
        return Span(Class("contents"), When(
            () => ctx is null || !ctx.IsImageLoaded,
            () => Span(
                Attr("data-slot", "avatar-fallback"),
                Class(Classes),
                Splat(Attributes, Classes),
                ChildContent is null ? Spread() : ChildContent)));
    }
}
