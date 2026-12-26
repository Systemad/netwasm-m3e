using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class StepperTests
{
    [Test]
    public async Task DefaultStepperRendersSemanticOlLiStatesCheckmarkAndNormalizesOrientation()
    {
        using var view = TestRenderer.Render(new Stepper
        {
            Orientation = "diagonal",
            DefaultActiveStep = 1,
            ChildContent = new Slot(() => Spread(
                new Step { Index = 0, Title = "Account", Description = "Profile details" },
                new Step { Index = 1, Title = "Shipping", Description = "Address" },
                new Step { Index = 2, Title = "Payment", Description = "Billing" })),
        });

        var stepper = view.Find("[data-slot=stepper]");
        var steps = view.FindAll("[data-slot=step]");

        await Assert.That(stepper.Tag).IsEqualTo("ol");
        await Assert.That(stepper.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(stepper.GetAttribute("aria-label")).IsEqualTo("Progress");
        await Assert.That(stepper.GetAttribute("class")).Contains("flex-row");

        await Assert.That(steps.Count).IsEqualTo(3);

        // Step 0: completed -> inline checkmark SVG, no aria-current
        await Assert.That(steps[0].Tag).IsEqualTo("li");
        await Assert.That(steps[0].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[0].GetAttribute("aria-current")).IsNull();
        await Assert.That(steps[0].FindAll("svg").Count).IsEqualTo(1);
        await Assert.That(steps[0].FindAll("[data-slot=step-number]").Count).IsEqualTo(0);
        await Assert.That(steps[0].Find("[data-slot=step-title]").Text).IsEqualTo("Account");
        await Assert.That(steps[0].Find("[data-slot=step-description]").Text).IsEqualTo("Profile details");
        await Assert.That(steps[0].Find("[data-slot=step-trigger]").Tag).IsEqualTo("div");

        // Step 1: active -> step number "2", aria-current="step"
        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(steps[1].GetAttribute("aria-current")).IsEqualTo("step");
        await Assert.That(steps[1].Find("[data-slot=step-number]").Text).IsEqualTo("2");
        await Assert.That(steps[1].FindAll("svg").Count).IsEqualTo(0);
        await Assert.That(steps[1].Find("[data-slot=step-trigger]").Tag).IsEqualTo("div");

        // Step 2: upcoming -> step number "3", no aria-current
        await Assert.That(steps[2].GetAttribute("data-state")).IsEqualTo("upcoming");
        await Assert.That(steps[2].GetAttribute("aria-current")).IsNull();
        await Assert.That(steps[2].Find("[data-slot=step-number]").Text).IsEqualTo("3");
    }

    [Test]
    public async Task ControlledActiveStepUpdatesStatesCheckmarksAndActiveContentReactively()
    {
        var active = new Signal<int>(0);

        using var view = TestRenderer.Render(new Stepper
        {
            ActiveStep = active,
            ChildContent = new Slot(() => Spread(
                new Step
                {
                    Index = 0,
                    Title = "Step One",
                    ChildContent = new Slot(() => P(Attr("data-testid", "panel-0"), "First content")),
                },
                new Step
                {
                    Index = 1,
                    Title = "Step Two",
                    ChildContent = new Slot(() => P(Attr("data-testid", "panel-1"), "Second content")),
                },
                new Step
                {
                    Index = 2,
                    Title = "Step Three",
                    ChildContent = new Slot(() => P(Attr("data-testid", "panel-2"), "Third content")),
                })),
        });

        var steps = view.FindAll("[data-slot=step]");
        await Assert.That(steps[0].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(steps[0].GetAttribute("aria-current")).IsEqualTo("step");
        await Assert.That(view.FindAll("[data-testid=panel-0]").Count).IsEqualTo(1);
        await Assert.That(view.FindAll("[data-testid=panel-1]").Count).IsEqualTo(0);

        active.Value = 2;

        await Assert.That(steps[0].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[0].GetAttribute("aria-current")).IsNull();
        await Assert.That(steps[0].FindAll("svg").Count).IsEqualTo(1);

        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[1].FindAll("svg").Count).IsEqualTo(1);

        await Assert.That(steps[2].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(steps[2].GetAttribute("aria-current")).IsEqualTo("step");
        await Assert.That(steps[2].Find("[data-slot=step-number]").Text).IsEqualTo("3");
        await Assert.That(view.FindAll("[data-testid=panel-0]").Count).IsEqualTo(0);
        await Assert.That(view.FindAll("[data-testid=panel-2]").Count).IsEqualTo(1);
    }

    [Test]
    public async Task ClickableModeRendersButtonsForEnabledStepsAndBlocksDisabledSteps()
    {
        var active = new Signal<int>(0);
        var changes = new List<int>();

        using var view = TestRenderer.Render(new Stepper
        {
            ActiveStep = active,
            Clickable = true,
            OnActiveStepChange = index => changes.Add(index),
            ChildContent = new Slot(() => Spread(
                new Step { Index = 0, Title = "Start" },
                new Step { Index = 1, Title = "Middle" },
                new Step { Index = 2, Title = "Locked", Disabled = true })),
        });

        var steps = view.FindAll("[data-slot=step]");
        var trigger0 = steps[0].Find("[data-slot=step-trigger]");
        var trigger1 = steps[1].Find("[data-slot=step-trigger]");
        var trigger2 = steps[2].Find("[data-slot=step-trigger]");

        await Assert.That(trigger0.Tag).IsEqualTo("button");
        await Assert.That(trigger0.GetAttribute("type")).IsEqualTo("button");
        await Assert.That(trigger1.Tag).IsEqualTo("button");
        await Assert.That(trigger1.GetAttribute("type")).IsEqualTo("button");

        // Disabled step does not render an interactive button
        await Assert.That(trigger2.Tag).IsEqualTo("div");
        await Assert.That(trigger2.GetAttribute("aria-disabled")).IsEqualTo("true");
        await Assert.That(steps[2].GetAttribute("data-disabled")).IsEqualTo("true");

        // Clicking already-active step does not emit OnActiveStepChange
        view.Click(trigger0);
        await Assert.That(changes.Count).IsEqualTo(0);

        // Clicking enabled step 1 updates signal and fires callback
        view.Click(trigger1);
        await Assert.That(active.Value).IsEqualTo(1);
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo(1);
        await Assert.That(steps[0].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(steps[1].GetAttribute("aria-current")).IsEqualTo("step");

        // Clicking disabled step does nothing
        view.Click(trigger2);
        await Assert.That(active.Value).IsEqualTo(1);
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task UncontrolledClickableStepperTracksStateInternally()
    {
        var changes = new List<int>();

        using var view = TestRenderer.Render(new Stepper
        {
            DefaultActiveStep = 1,
            Clickable = true,
            OnActiveStepChange = index => changes.Add(index),
            ChildContent = new Slot(() => Spread(
                new Step { Index = 0, Title = "First" },
                new Step { Index = 1, Title = "Second" },
                new Step { Index = 2, Title = "Third" })),
        });

        var steps = view.FindAll("[data-slot=step]");
        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("active");

        view.Click(steps[2].Find("[data-slot=step-trigger]"));
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo(2);
        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[2].GetAttribute("data-state")).IsEqualTo("active");
    }

    [Test]
    public async Task StatusOverrideCustomIconVerticalOrientationAndLogicalCssWork()
    {
        var orientation = new Signal<string>("vertical");

        using var view = TestRenderer.Render(new Stepper
        {
            DefaultActiveStep = 0,
            Orientation = orientation,
            Attributes = [Class("max-w-md"), Attr("data-testid", "vertical-stepper"), Attr("aria-label", "Setup progress")],
            ChildContent = new Slot(() => Spread(
                new Step
                {
                    Index = 0,
                    Title = "Connect",
                    Status = "error",
                    Icon = new Slot(() => Span(Attr("data-testid", "custom-icon"), "!")),
                    Attributes = [Class("tracking-tight"), Attr("data-testid", "error-step")],
                },
                new Step
                {
                    Index = 1,
                    Title = "Confirm",
                    Status = "completed",
                },
                new Step
                {
                    Index = 2,
                    Title = "Finish",
                    Status = "unknown-status",
                })),
        });

        var stepper = view.Find("[data-testid=vertical-stepper]");
        var errorStep = view.Find("[data-testid=error-step]");
        var steps = view.FindAll("[data-slot=step]");

        await Assert.That(stepper.GetAttribute("aria-label")).IsEqualTo("Setup progress");
        await Assert.That(stepper.GetAttribute("data-orientation")).IsEqualTo("vertical");
        await Assert.That(stepper.GetAttribute("class")).Contains("max-w-md");
        await Assert.That(stepper.GetAttribute("class")).Contains("flex-col");

        // Status="error" overrides Index == ActiveStep
        await Assert.That(errorStep.GetAttribute("data-state")).IsEqualTo("error");
        await Assert.That(errorStep.GetAttribute("aria-current")).IsNull();
        await Assert.That(errorStep.GetAttribute("class")).Contains("tracking-tight");
        await Assert.That(errorStep.Find("[data-testid=custom-icon]").Text).IsEqualTo("!");
        await Assert.That(errorStep.Find("[data-slot=step-title]").GetAttribute("class")).Contains("text-destructive");

        // Vertical connector uses logical start-[15px]
        var connectorClass = errorStep.Find("[data-slot=step-connector]").GetAttribute("class") ?? "";
        await Assert.That(connectorClass).Contains("start-[15px]");
        await Assert.That(connectorClass).DoesNotContain("left-");

        // Status="completed" overrides Index > ActiveStep
        await Assert.That(steps[1].GetAttribute("data-state")).IsEqualTo("completed");
        await Assert.That(steps[1].FindAll("svg").Count).IsEqualTo(1);

        // Unknown status falls back to computed upcoming
        await Assert.That(steps[2].GetAttribute("data-state")).IsEqualTo("upcoming");

        // Reactive orientation switch updates step orientation cleanly
        orientation.Value = "horizontal";
        await Assert.That(stepper.GetAttribute("data-orientation")).IsEqualTo("horizontal");
        await Assert.That(errorStep.GetAttribute("data-orientation")).IsEqualTo("horizontal");

        // Standalone Step works outside Stepper
        view.Dispose();
        using var standalone = TestRenderer.Render(new Step
        {
            Index = 0,
            Title = "Solo",
        });

        var solo = standalone.Find("[data-slot=step]");
        await Assert.That(solo.GetAttribute("data-state")).IsEqualTo("active");
        await Assert.That(solo.GetAttribute("aria-current")).IsEqualTo("step");
        await Assert.That(solo.Find("[data-slot=step-title]").Text).IsEqualTo("Solo");
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var active = new Signal<int>(1);

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new Stepper
        {
            ActiveStep = active,
            Clickable = true,
            ChildContent = new Slot(() => Spread(
                new Step { Index = 0, Title = "One" },
                new Step { Index = 1, Title = "Two", ChildContent = new Slot("Body two") },
                new Step { Index = 2, Title = "Three" })),
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            await Assert.That(view.FindAll("[data-slot=stepper]").Count).IsEqualTo(1);
            await Assert.That(view.FindAll("[data-slot=step]").Count).IsEqualTo(3);
            await Assert.That(view.Find("[data-slot=step-content]").Text).IsEqualTo("Body two");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=stepper]").Count).IsEqualTo(0);
            await Assert.That(view.FindAll("[data-slot=step]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
