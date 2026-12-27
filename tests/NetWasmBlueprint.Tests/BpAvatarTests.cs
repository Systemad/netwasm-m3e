using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class AvatarTests
{
    [Test]
    public async Task DefaultAvatarRendersFallbackAndNormalizesUnknownSizes()
    {
        using var view = TestRenderer.Render(new BpAvatar
        {
            Size = "unknown-size",
            ChildContent = new Slot(() => new BpAvatarFallback { ChildContent = new Slot("JD") }),
        });

        var root = view.Find("[data-slot=avatar]");
        var fallback = view.Find("[data-slot=avatar-fallback]");

        await Assert.That(root.Tag).IsEqualTo("span");
        await Assert.That(root.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(root.GetAttribute("class")).Contains("size-10");
        await Assert.That(root.GetAttribute("class")).Contains("text-sm");
        await Assert.That(fallback.Text).IsEqualTo("JD");
        await Assert.That(view.FindAll("[data-slot=avatar-dot]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task SizeVariantsEmitExpectedClasses()
    {
        var cases = new (string Input, string Normalized, string SizeClass, string TextClass)[]
        {
            ("sm", "sm", "size-8", "text-xs"),
            ("default", "default", "size-10", "text-sm"),
            ("lg", "lg", "size-12", "text-base"),
            ("xl", "xl", "size-16", "text-lg"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new BpAvatar
            {
                Size = item.Input,
                ChildContent = new Slot(() => new BpAvatarFallback { ChildContent = new Slot("AB") }),
            });

            var root = view.Find("[data-slot=avatar]");
            var cls = root.GetAttribute("class") ?? "";

            await Assert.That(root.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(cls).Contains(item.SizeClass);
            await Assert.That(cls).Contains(item.TextClass);
        }
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToParts()
    {
        using var view = TestRenderer.Render(new BpAvatar
        {
            Attributes = [Class("ring-2 ring-primary"), Attr("data-testid", "profile-avatar"), Attr("aria-label", "Profile")],
            ChildContent = new Slot(() => Spread(
                new BpAvatarImage
                {
                    Source = "https://example.com/user.png",
                    Alt = "Ada",
                    Attributes = [Attr("data-testid", "profile-img"), Class("grayscale")],
                },
                new BpAvatarFallback
                {
                    Attributes = [Attr("data-testid", "profile-fallback"), Class("bg-accent")],
                    ChildContent = new Slot("AL"),
                })),
        });

        var root = view.Find("[data-testid=profile-avatar]");
        var img = view.Find("[data-testid=profile-img]");
        var fallback = view.Find("[data-testid=profile-fallback]");

        await Assert.That(root.GetAttribute("aria-label")).IsEqualTo("Profile");
        await Assert.That(root.GetAttribute("class")).Contains("ring-2 ring-primary");
        await Assert.That(root.GetAttribute("class")).Contains("rounded-full");
        await Assert.That(img.GetAttribute("class")).Contains("grayscale");
        await Assert.That(img.GetAttribute("class")).Contains("object-cover");
        await Assert.That(fallback.GetAttribute("class")).Contains("bg-accent");
        await Assert.That(fallback.GetAttribute("class")).Contains("rounded-full");
    }

    [Test]
    public async Task ImageLifecycleHidesFallbackOnLoadAndRestoresOnErrorOrSourceChange()
    {
        var source = new Signal<string?>("https://example.com/ada.png");

        using var view = TestRenderer.Render(new BpAvatar
        {
            ChildContent = new Slot(() => Spread(
                new BpAvatarImage { Source = source, Alt = "Ada Lovelace" },
                new BpAvatarFallback { ChildContent = new Slot("AL") })),
        });

        // Initially loading: image is mounted and fallback is visible underneath.
        var img = view.Find("[data-slot=avatar-image]");
        await Assert.That(img.GetAttribute("src")).IsEqualTo("https://example.com/ada.png");
        await Assert.That(img.GetAttribute("alt")).IsEqualTo("Ada Lovelace");
        await Assert.That(img.GetAttribute("data-state")).IsEqualTo("loading");
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(1);

        // Once load completes, fallback unmounts to avoid duplicate accessible text.
        view.Dispatch(img, new DomEvent("load"));
        await Assert.That(img.GetAttribute("data-state")).IsEqualTo("loaded");
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(0);

        // Changing to a broken source restores fallback immediately and updates src.
        source.Value = "https://example.com/broken.png";
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(1);
        var updatedImg = view.Find("[data-slot=avatar-image]");
        await Assert.That(updatedImg.GetAttribute("src")).IsEqualTo("https://example.com/broken.png");
        await Assert.That(updatedImg.GetAttribute("data-state")).IsEqualTo("loading");

        // Error event removes the broken img element and keeps fallback visible.
        view.Dispatch(updatedImg, new DomEvent("error"));
        await Assert.That(view.FindAll("[data-slot=avatar-image]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(1);

        // Changing back to a valid URL remounts img and allows load again.
        source.Value = "https://example.com/ada.png";
        var retriedImg = view.Find("[data-slot=avatar-image]");
        await Assert.That(retriedImg.GetAttribute("data-state")).IsEqualTo("loading");
        view.Dispatch(retriedImg, new DomEvent("load"));
        await Assert.That(retriedImg.GetAttribute("data-state")).IsEqualTo("loaded");
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(0);

        // Clearing Source unmounts img and restores fallback.
        source.Value = "   ";
        await Assert.That(view.FindAll("[data-slot=avatar-image]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(1);
    }

    [Test]
    public async Task StatusDotTogglesReactivelyWithoutRemountingImage()
    {
        var showDot = new Signal<bool>(false);
        var dotClass = new Signal<string?>(null);

        using var view = TestRenderer.Render(new BpAvatar
        {
            Size = "lg",
            ShowDot = showDot,
            DotClass = dotClass,
            ChildContent = new Slot(() => Spread(
                new BpAvatarImage { Source = "https://example.com/user.png", Alt = "User" },
                new BpAvatarFallback { ChildContent = new Slot("US") })),
        });

        var img = view.Find("[data-slot=avatar-image]");
        view.Dispatch(img, new DomEvent("load"));
        await Assert.That(img.GetAttribute("data-state")).IsEqualTo("loaded");
        await Assert.That(view.FindAll("[data-slot=avatar-dot]").Count).IsEqualTo(0);

        showDot.Value = true;
        var dot = view.Find("[data-slot=avatar-dot]");
        await Assert.That(dot.GetAttribute("aria-hidden")).IsEqualTo("true");
        await Assert.That(dot.GetAttribute("class")).Contains("end-0");
        await Assert.That(dot.GetAttribute("class")).Contains("z-10");
        await Assert.That(dot.GetAttribute("class")).Contains("size-3");
        await Assert.That(dot.GetAttribute("class")).Contains("bg-primary");
        // Image stayed loaded and was not remounted.
        await Assert.That(view.Find("[data-slot=avatar-image]").GetAttribute("data-state")).IsEqualTo("loaded");

        dotClass.Value = "bg-emerald-500";
        await Assert.That(dot.GetAttribute("class")).Contains("bg-emerald-500");
        await Assert.That(dot.GetAttribute("class")).DoesNotContain("bg-primary");

        showDot.Value = false;
        await Assert.That(view.FindAll("[data-slot=avatar-dot]").Count).IsEqualTo(0);
    }

    [Test]
    public async Task AvatarGroupAppliesLogicalOverlapAndChildBackgroundBorders()
    {
        using var view = TestRenderer.Render(new BpAvatarGroup
        {
            ChildContent = new Slot(() => Spread(
                new BpAvatar { ChildContent = new Slot(() => new BpAvatarFallback { ChildContent = new Slot("A") }) },
                new BpAvatar { ChildContent = new Slot(() => new BpAvatarFallback { ChildContent = new Slot("B") }) })),
        });

        var group = view.Find("[data-slot=avatar-group]");
        var avatars = view.FindAll("[data-slot=avatar]");

        await Assert.That(group.GetAttribute("class")).Contains("-ms-2");
        await Assert.That(avatars.Count).IsEqualTo(2);
        foreach (var avatar in avatars)
        {
            await Assert.That(avatar.GetAttribute("class")).Contains("border-2");
            await Assert.That(avatar.GetAttribute("class")).Contains("border-background");
        }
    }

    [Test]
    public async Task UnmountingImageRestoresFallbackAndSupportsTwentyLifecycleCycles()
    {
        var showImage = new Signal<bool>(true);
        using var view = TestRenderer.Render(new BpAvatar
        {
            ChildContent = new Slot(() => Spread(
                When(() => showImage.Value, () => new BpAvatarImage { Source = "https://example.com/a.png", Alt = "A" }.Render()),
                new BpAvatarFallback { ChildContent = new Slot("A") })),
        });

        for (var i = 0; i < 20; i++)
        {
            showImage.Value = true;
            var img = view.Find("[data-slot=avatar-image]");
            view.Dispatch(img, new DomEvent("load"));
            await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(0);

            showImage.Value = false;
            await Assert.That(view.FindAll("[data-slot=avatar-image]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=avatar-fallback]").Count).IsEqualTo(1);
        }
    }
}
