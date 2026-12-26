using NetWasm.UI;
using NetWasm.UI.Forms;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class TimeInputTests
{
    [Test]
    public async Task DefaultTimeInputRendersNativeTimeInputWithKitTokens()
    {
        using var view = TestRenderer.Render(new TimeInput());

        var input = view.Find("[data-slot=time-input]");
        await Assert.That(input.Tag).IsEqualTo("input");
        await Assert.That(input.GetAttribute("type")).IsEqualTo("time");
        await Assert.That(input.GetAttribute("data-size")).IsEqualTo("default");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(input.GetAttribute("data-disabled")).IsNull();
        await Assert.That(input.HasAttribute("disabled")).IsFalse();
        await Assert.That(input.GetAttribute("aria-invalid")).IsNull();
        await Assert.That(input.Value).IsEqualTo("");

        var cls = input.GetAttribute("class");
        await Assert.That(cls).Contains("border-input");
        await Assert.That(cls).Contains("bg-transparent");
        await Assert.That(cls).Contains("shadow-xs");
        await Assert.That(cls).Contains("focus-visible:border-ring");
        await Assert.That(cls).Contains("focus-visible:ring-[3px]");
        await Assert.That(cls).Contains("focus-visible:ring-ring/50");
        await Assert.That(cls).Contains("aria-invalid:border-destructive");
        await Assert.That(cls).Contains("disabled:opacity-50");
        await Assert.That(cls).Contains("h-9");
    }

    [Test]
    public async Task SizeVariantsAndUnknownFallbackEmitExpectedClasses()
    {
        var cases = new (string Input, string Normalized, string HeightClass)[]
        {
            ("sm", "sm", "h-8"),
            ("default", "default", "h-9"),
            ("lg", "lg", "h-10"),
            ("huge", "default", "h-9"),
        };

        foreach (var item in cases)
        {
            using var view = TestRenderer.Render(new TimeInput
            {
                Size = item.Input,
                DefaultValue = "09:30",
            });

            var input = view.Find("[data-slot=time-input]");
            await Assert.That(input.GetAttribute("data-size")).IsEqualTo(item.Normalized);
            await Assert.That(input.GetAttribute("class")).Contains(item.HeightClass);
        }
    }

    [Test]
    public async Task UncontrolledInputAndChangeDeduplicateAndSupportClearing()
    {
        var changes = new List<string?>();
        using var view = TestRenderer.Render(new TimeInput
        {
            DefaultValue = "09:00",
            OnValueChange = v => changes.Add(v),
        });

        var input = view.Find("[data-slot=time-input]");
        await Assert.That(input.Value).IsEqualTo("09:00");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("filled");

        view.Input(input, "14:30");
        await Assert.That(input.Value).IsEqualTo("14:30");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("14:30");

        // Committing the same value via change does not double-fire OnValueChange.
        view.Change(input, "14:30");
        await Assert.That(changes.Count).IsEqualTo(1);

        // Changing directly to a new value updates state and notifies once.
        view.Change(input, "16:45");
        await Assert.That(input.Value).IsEqualTo("16:45");
        await Assert.That(changes.Count).IsEqualTo(2);
        await Assert.That(changes[1]).IsEqualTo("16:45");

        // Clearing emits null and transitions data-state back to empty.
        view.Input(input, "");
        await Assert.That(input.Value).IsEqualTo("");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(changes.Count).IsEqualTo(3);
        await Assert.That(changes[2]).IsNull();
    }

    [Test]
    public async Task ControlledSignalSyncsTwoWayWithEventsAndExternalWrites()
    {
        var value = new Signal<string?>("08:15");
        var changes = new List<string?>();

        using var view = TestRenderer.Render(new TimeInput
        {
            Value = value,
            OnValueChange = v => changes.Add(v),
        });

        var input = view.Find("[data-slot=time-input]");
        await Assert.That(input.Value).IsEqualTo("08:15");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("filled");

        view.Input(input, "11:20");
        await Assert.That(value.Value).IsEqualTo("11:20");
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("11:20");

        // External signal update updates DOM without re-invoking OnValueChange.
        value.Value = null;
        await Assert.That(input.Value).IsEqualTo("");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("empty");
        await Assert.That(changes.Count).IsEqualTo(1);

        value.Value = "19:05";
        await Assert.That(input.Value).IsEqualTo("19:05");
        await Assert.That(input.GetAttribute("data-state")).IsEqualTo("filled");
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task FormFieldIntegrationBindsValueAndValidationAttributes()
    {
        var form = new Form();
        var field = form.Field("", Validators.Required("Time is required."));
        var changes = new List<string?>();

        using var view = TestRenderer.Render(new TimeInput
        {
            Field = field,
            OnValueChange = v => changes.Add(v),
        });

        var input = view.Find("[data-slot=time-input]");
        await Assert.That(input.GetAttribute("id")).IsEqualTo(field.Id);
        await Assert.That(input.GetAttribute("aria-invalid")).IsNull();

        form.Submit(() => { });
        await Assert.That(field.ShowError).IsTrue();
        await Assert.That(input.GetAttribute("aria-invalid")).IsEqualTo("true");
        await Assert.That(input.GetAttribute("aria-describedby")).IsEqualTo(field.ErrorId);

        view.Input(input, "10:30");
        await Assert.That(field.Value).IsEqualTo("10:30");
        await Assert.That(field.ShowError).IsFalse();
        await Assert.That(input.GetAttribute("aria-invalid")).IsNull();
        await Assert.That(changes.Count).IsEqualTo(1);
        await Assert.That(changes[0]).IsEqualTo("10:30");
    }

    [Test]
    public async Task ConstraintsDisabledInvalidAndAttributesForwardCleanly()
    {
        var disabled = new Signal<bool>(true);
        var invalid = new Signal<bool>(true);
        var value = new Signal<string?>("10:00");
        var changes = new List<string?>();

        using var view = TestRenderer.Render(new TimeInput
        {
            Value = value,
            Min = "08:00",
            Max = "18:00",
            Step = "900",
            Disabled = disabled,
            Invalid = invalid,
            OnValueChange = v => changes.Add(v),
            Attributes = [Attr("data-testid", "work-time"), Attr("aria-label", "Shift start"), Class("w-48")],
        });

        var input = view.Find("[data-testid=work-time]");
        await Assert.That(input.GetAttribute("min")).IsEqualTo("08:00");
        await Assert.That(input.GetAttribute("max")).IsEqualTo("18:00");
        await Assert.That(input.GetAttribute("step")).IsEqualTo("900");
        await Assert.That(input.GetAttribute("aria-label")).IsEqualTo("Shift start");
        await Assert.That(input.GetAttribute("aria-invalid")).IsEqualTo("true");
        await Assert.That(input.HasAttribute("disabled")).IsTrue();
        await Assert.That(input.GetAttribute("data-disabled")).IsEqualTo("true");
        await Assert.That(input.GetAttribute("class")).Contains("w-48");

        // Disabled blocks user input and change events.
        view.Input(input, "12:00");
        view.Change(input, "13:00");
        await Assert.That(value.Value).IsEqualTo("10:00");
        await Assert.That(changes.Count).IsEqualTo(0);

        disabled.Value = false;
        invalid.Value = false;
        await Assert.That(input.HasAttribute("disabled")).IsFalse();
        await Assert.That(input.GetAttribute("data-disabled")).IsNull();
        await Assert.That(input.GetAttribute("aria-invalid")).IsNull();

        view.Input(input, "12:00");
        await Assert.That(value.Value).IsEqualTo("12:00");
        await Assert.That(changes.Count).IsEqualTo(1);
    }

    [Test]
    public async Task SupportsTwentyMountAndUnmountLifecycleCycles()
    {
        var visible = new Signal<bool>(true);
        var value = new Signal<string?>("09:00");

        using var view = TestRenderer.Render(new ToggleHost(visible, () => new TimeInput
        {
            Value = value,
            Min = "08:00",
            Max = "18:00",
        }.Render()));

        for (var i = 0; i < 20; i++)
        {
            visible.Value = true;
            var inputs = view.FindAll("[data-slot=time-input]");
            await Assert.That(inputs.Count).IsEqualTo(1);
            await Assert.That(inputs[0].Value).IsEqualTo("09:00");

            visible.Value = false;
            await Assert.That(view.FindAll("[data-slot=time-input]").Count).IsEqualTo(0);
        }
    }

    private sealed class ToggleHost(Signal<bool> visible, Func<Node> child) : Component
    {
        protected override Node Build() => Span(When(() => visible.Value, child));
    }
}
