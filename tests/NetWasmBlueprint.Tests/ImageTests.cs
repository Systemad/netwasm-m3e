using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class ImageTests
{
    [Test]
    public async Task DefaultImageRendersImgWithLoadingStateAndNormalizesUnknownProps()
    {
        using var view = TestRenderer.Render(new Image
        {
            Source = "https://example.com/photo.jpg",
            Alt = "Mountain view",
            Fit = "unknown-fit",
            AspectRatio = "unknown-aspect",
            Radius = "unknown-radius",
        });

        var root = view.Find("[data-slot=image]");
        var img = view.Find("[data-slot=image-img]");

        await Assert.That(root.Tag).IsEqualTo("div");
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loading");
        await Assert.That(root.GetAttribute("data-fit")).IsEqualTo("cover");
        await Assert.That(root.GetAttribute("data-aspect")).IsEqualTo("auto");
        await Assert.That(root.GetAttribute("data-radius")).IsEqualTo("none");
        await Assert.That(root.GetAttribute("data-fallback")).IsNull();
        await Assert.That(root.GetAttribute("class")).Contains("aspect-auto");
        await Assert.That(root.GetAttribute("class")).Contains("rounded-none");

        await Assert.That(img.Tag).IsEqualTo("img");
        await Assert.That(img.GetAttribute("src")).IsEqualTo("https://example.com/photo.jpg");
        await Assert.That(img.GetAttribute("alt")).IsEqualTo("Mountain view");
        await Assert.That(img.GetAttribute("loading")).IsEqualTo("lazy");
        await Assert.That(img.GetAttribute("decoding")).IsEqualTo("async");
        await Assert.That(img.GetAttribute("class")).Contains("object-cover");
    }

    [Test]
    public async Task FitAspectRatioRadiusAndLazyVariantsEmitExpectedClassesAndAttributes()
    {
        var fits = new (string Input, string ClassName)[]
        {
            ("cover", "object-cover"),
            ("contain", "object-contain"),
            ("fill", "object-fill"),
            ("none", "object-none"),
            ("scale-down", "object-scale-down"),
        };

        foreach (var item in fits)
        {
            using var view = TestRenderer.Render(new Image
            {
                Source = "https://example.com/a.jpg",
                Alt = "A",
                Fit = item.Input,
                Lazy = false,
            });

            var root = view.Find("[data-slot=image]");
            var img = view.Find("[data-slot=image-img]");
            await Assert.That(root.GetAttribute("data-fit")).IsEqualTo(item.Input);
            await Assert.That(img.GetAttribute("class")).Contains(item.ClassName);
            await Assert.That(img.GetAttribute("loading")).IsNull();
        }

        var aspects = new (string Input, string ClassName)[]
        {
            ("auto", "aspect-auto"),
            ("square", "aspect-square"),
            ("video", "aspect-video"),
            ("4/3", "aspect-[4/3]"),
            ("3/2", "aspect-[3/2]"),
            ("21/9", "aspect-[21/9]"),
        };

        foreach (var item in aspects)
        {
            using var view = TestRenderer.Render(new Image
            {
                Source = "https://example.com/a.jpg",
                Alt = "A",
                AspectRatio = item.Input,
            });

            var root = view.Find("[data-slot=image]");
            await Assert.That(root.GetAttribute("data-aspect")).IsEqualTo(item.Input);
            await Assert.That(root.GetAttribute("class")).Contains(item.ClassName);
        }

        var radii = new (string Input, string ClassName)[]
        {
            ("none", "rounded-none"),
            ("sm", "rounded-sm"),
            ("md", "rounded-md"),
            ("lg", "rounded-lg"),
            ("xl", "rounded-xl"),
            ("full", "rounded-full"),
        };

        foreach (var item in radii)
        {
            using var view = TestRenderer.Render(new Image
            {
                Source = "https://example.com/a.jpg",
                Alt = "A",
                Radius = item.Input,
            });

            var root = view.Find("[data-slot=image]");
            await Assert.That(root.GetAttribute("data-radius")).IsEqualTo(item.Input);
            await Assert.That(root.GetAttribute("class")).Contains(item.ClassName);
        }
    }

    [Test]
    public async Task LoadErrorPlaceholderCallbacksAndSourceChangeResetLifecycle()
    {
        var source = new Signal<string?>("https://example.com/hero.jpg");
        var loads = 0;
        var errors = 0;

        using var view = TestRenderer.Render(new Image
        {
            Source = source,
            Alt = "Hero banner",
            Placeholder = new Slot(() => Span("Loading...")),
            OnLoad = () => loads++,
            OnError = () => errors++,
        });

        var root = view.Find("[data-slot=image]");
        var img = view.Find("[data-slot=image-img]");
        var placeholder = view.Find("[data-slot=image-placeholder]");

        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loading");
        await Assert.That(placeholder.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(placeholder.Text).IsEqualTo("Loading...");
        await Assert.That(img.GetAttribute("class")).Contains("opacity-0");

        // Primary load hides placeholder, clears opacity-0, sets state to loaded, and invokes OnLoad.
        view.Dispatch(img, new DomEvent("load"));
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loaded");
        await Assert.That(view.FindAll("[data-slot=image-placeholder]").Count).IsEqualTo(0);
        await Assert.That(img.GetAttribute("class")).DoesNotContain("opacity-0");
        await Assert.That(loads).IsEqualTo(1);

        // Changing Source resets state back to loading and restores placeholder.
        source.Value = "https://example.com/broken.jpg";
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loading");
        await Assert.That(view.FindAll("[data-slot=image-placeholder]").Count).IsEqualTo(1);
        var brokenImg = view.Find("[data-slot=image-img]");
        await Assert.That(brokenImg.GetAttribute("src")).IsEqualTo("https://example.com/broken.jpg");

        // Error unmounts img, hides placeholder, shows accessible fallback, and invokes OnError.
        view.Dispatch(brokenImg, new DomEvent("error"));
        await Assert.That(errors).IsEqualTo(1);
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("error");
        await Assert.That(view.FindAll("[data-slot=image-img]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=image-placeholder]").Count).IsEqualTo(0);

        var fallback = view.Find("[data-slot=image-fallback]");
        await Assert.That(fallback.GetAttribute("role")).IsEqualTo("img");
        await Assert.That(fallback.GetAttribute("aria-label")).IsEqualTo("Hero banner");
        await Assert.That(fallback.GetAttribute("aria-hidden")).IsNull();

        // Changing Source to a new valid URL remounts img and allows load again.
        source.Value = "https://example.com/recovered.jpg";
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loading");
        var recoveredImg = view.Find("[data-slot=image-img]");
        view.Dispatch(recoveredImg, new DomEvent("load"));
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loaded");
        await Assert.That(loads).IsEqualTo(2);

        // Clearing Source transitions to empty state with fallback displayed.
        source.Value = "   ";
        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(view.FindAll("[data-slot=image-img]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=image-fallback]").Count).IsEqualTo(1);
    }

    [Test]
    public async Task FallbackSlotTakesPrecedenceAndFallbackSourceTransitionsCleanlyWithoutLooping()
    {
        // Case 1: FallbackSource used when Fallback slot is null.
        var loads = 0;
        var errors = 0;
        using (var view = TestRenderer.Render(new Image
        {
            Source = "https://example.com/missing.jpg",
            FallbackSource = "https://example.com/backup.jpg",
            Alt = "Product image",
            OnLoad = () => loads++,
            OnError = () => errors++,
        }))
        {
            var root = view.Find("[data-slot=image]");
            var primary = view.Find("[data-slot=image-img]");

            view.Dispatch(primary, new DomEvent("error"));
            await Assert.That(errors).IsEqualTo(1);
            await Assert.That(root.GetAttribute("data-fallback")).IsEqualTo("true");
            await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loading");

            var backup = view.Find("[data-slot=image-img]");
            await Assert.That(backup.GetAttribute("src")).IsEqualTo("https://example.com/backup.jpg");
            await Assert.That(backup.GetAttribute("data-fallback")).IsEqualTo("true");

            view.Dispatch(backup, new DomEvent("load"));
            await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loaded");
            await Assert.That(loads).IsEqualTo(1);

            // If fallback URL also fails, switch to default icon fallback without looping.
            view.Dispatch(backup, new DomEvent("error"));
            await Assert.That(root.GetAttribute("data-state")).IsEqualTo("error");
            await Assert.That(root.GetAttribute("data-fallback")).IsNull();
            await Assert.That(view.FindAll("[data-slot=image-img]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=image-fallback]").Count).IsEqualTo(1);
        }

        // Case 2: Fallback slot takes precedence over FallbackSource.
        using (var view = TestRenderer.Render(new Image
        {
            Source = "https://example.com/missing.jpg",
            FallbackSource = "https://example.com/backup.jpg",
            Alt = "Avatar photo",
            Fallback = new Slot(() => Span("Custom fallback")),
        }))
        {
            var root = view.Find("[data-slot=image]");
            view.Dispatch(view.Find("[data-slot=image-img]"), new DomEvent("error"));

            await Assert.That(root.GetAttribute("data-state")).IsEqualTo("error");
            await Assert.That(root.GetAttribute("data-fallback")).IsNull();
            await Assert.That(view.FindAll("[data-slot=image-img]").Count).IsEqualTo(0);
            await Assert.That(view.Find("[data-slot=image-fallback]").Text).IsEqualTo("Custom fallback");
        }
    }

    [Test]
    public async Task DecorativeImageHidesFallbackFromAssistiveTechAndForwardsAttributes()
    {
        using var view = TestRenderer.Render(new Image
        {
            Alt = "",
            AspectRatio = "square",
            Radius = "full",
            Attributes = [Attr("data-testid", "decorative-img"), Class("size-16 border")],
        });

        var root = view.Find("[data-testid=decorative-img]");
        var fallback = view.Find("[data-slot=image-fallback]");

        await Assert.That(root.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(root.GetAttribute("class")).Contains("size-16 border");
        await Assert.That(root.GetAttribute("class")).Contains("aspect-square");
        await Assert.That(root.GetAttribute("class")).Contains("rounded-full");

        await Assert.That(fallback.GetAttribute("role")).IsNull();
        await Assert.That(fallback.GetAttribute("aria-label")).IsNull();
        await Assert.That(fallback.GetAttribute("aria-hidden")).IsEqualTo("true");
    }

    [Test]
    public async Task SupportsTwentyMountUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var source = new Signal<string?>("https://example.com/cycle-0.jpg");

        using var view = TestRenderer.Render(new Host(() => Div(When(
            () => visible.Value,
            () => new Image
            {
                Source = source,
                Alt = "Cycle image",
                Placeholder = new Slot(() => Span("...")),
                Fallback = new Slot(() => Span("FB")),
            }.Render()))));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=image]").Count).IsEqualTo(0);

            source.Value = $"https://example.com/cycle-{i}.jpg";
            visible.Value = true;
            var root = view.Find("[data-slot=image]");
            var img = view.Find("[data-slot=image-img]");

            if (i % 2 == 0)
            {
                view.Dispatch(img, new DomEvent("load"));
                await Assert.That(root.GetAttribute("data-state")).IsEqualTo("loaded");
            }
            else
            {
                view.Dispatch(img, new DomEvent("error"));
                await Assert.That(root.GetAttribute("data-state")).IsEqualTo("error");
                await Assert.That(view.Find("[data-slot=image-fallback]").Text).IsEqualTo("FB");
            }
        }
    }

    private sealed class Host(Func<Node> build) : Component
    {
        protected override Node Build() => build();
    }
}
