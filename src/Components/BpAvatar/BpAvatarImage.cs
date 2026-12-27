using System;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint;

/// <summary>Shared reactive image state between <see cref="BpAvatar"/>, <see cref="BpAvatarImage"/> and <see cref="BpAvatarFallback"/>.</summary>
internal sealed class AvatarContext
{
    internal static readonly Context<AvatarContext?> Current = new("NetWasmBlueprint.BpAvatar.Context", null);

    internal Signal<string?> LoadedSource { get; } = new(null);

    internal Signal<Func<string?>?> ActiveSource { get; } = new(null);

    internal bool IsImageLoaded =>
        ActiveSource.Value is { } getSource
        && getSource() is { } src
        && !string.IsNullOrWhiteSpace(src)
        && string.Equals(LoadedSource.Value, src, StringComparison.Ordinal);
}

/// <summary>
/// Displays an image within an <see cref="BpAvatar"/> with automatic error handling and fallback coordination.
/// </summary>
public sealed class BpAvatarImage : Component
{
    /// <summary>The base Tailwind classes for the avatar image element.</summary>
    public const string Classes = "absolute inset-0 aspect-square size-full object-cover";

    /// <summary>The URL of the avatar image.</summary>
    public Prop<string?> Source { get; set; }

    /// <summary>Alternative text describing the avatar image for assistive technology.</summary>
    public Prop<string?> Alt { get; set; }

    private readonly Signal<string?> failedSource = new(null);
    private readonly Signal<string?> loadedSource = new(null);

    /// <inheritdoc />
    protected override Node Build()
    {
        var ctx = Use(AvatarContext.Current);
        Func<string?> sourceGetter = () => Source.Value;

        if (ctx is not null)
        {
            ctx.ActiveSource.Value = sourceGetter;
            OnCleanup(() =>
            {
                if (ReferenceEquals(ctx.ActiveSource.Peek(), sourceGetter))
                {
                    ctx.ActiveSource.Value = null;
                    ctx.LoadedSource.Value = null;
                }
            });
        }

        string? previousSource = null;
        var hasInitialized = false;
        new Effect(() =>
        {
            var current = Source.Value;
            if (!hasInitialized || !string.Equals(previousSource, current, StringComparison.Ordinal))
            {
                hasInitialized = true;
                previousSource = current;
                failedSource.Value = null;
                loadedSource.Value = null;
                if (ctx is not null)
                {
                    ctx.LoadedSource.Value = null;
                }
            }
        });

        return Span(Class("contents"), When(
            () =>
            {
                var src = Source.Value;
                return !string.IsNullOrWhiteSpace(src)
                    && !string.Equals(failedSource.Value, src, StringComparison.Ordinal);
            },
            () => Img(
                Attr("data-slot", "avatar-image"),
                Attr("data-state", () =>
                {
                    var src = Source.Value;
                    return !string.IsNullOrWhiteSpace(src) && string.Equals(loadedSource.Value, src, StringComparison.Ordinal)
                        ? "loaded"
                        : "loading";
                }),
                On("load", () =>
                {
                    var src = Source.Value;
                    if (string.IsNullOrWhiteSpace(src))
                    {
                        return;
                    }

                    loadedSource.Value = src;
                    if (ctx is not null)
                    {
                        ctx.LoadedSource.Value = src;
                    }
                }),
                On("error", () =>
                {
                    var src = Source.Value;
                    failedSource.Value = src;
                    loadedSource.Value = null;
                    if (ctx is not null)
                    {
                        ctx.LoadedSource.Value = null;
                    }
                }),
                Attr("src", () => Source.Value),
                Attr("alt", () => Alt.Value ?? ""),
                Class(Classes),
                Splat(Attributes, Classes))));
    }
}
