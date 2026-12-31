using NetWasm.UI;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class KitParityComponentsTests
{
    [Test]
    public async Task MdPopoverMdAlertDialogAndMdCollapsibleWrapPrimitives()
    {
        using var popView = TestRenderer.Render(new MdPopover
        {
            ChildContent = new Slot(() => Spread(
                new MdPopoverTrigger { ChildContent = new Slot("Open") },
                new MdPopoverContent
                {
                    ChildContent = new Slot(() => Spread(
                        Span("Body"),
                        new MdPopoverClose { ChildContent = new Slot("Close") })),
                })),
        });
        await Assert.That(popView.Find("[data-slot=md-popover-trigger]").Text).IsEqualTo("Open");
        await Assert.That(popView.Find("[data-slot=md-popover-content]").GetAttribute("class") ?? "").Contains("rounded-m3-lg");
        popView.Dispose();

        using var alertDlgView = TestRenderer.Render(new MdAlertDialog
        {
            ChildContent = new Slot(() => Spread(
                new MdAlertDialogTrigger { ChildContent = new Slot("Delete") },
                new MdAlertDialogContent
                {
                    ChildContent = new Slot(() => Spread(
                        new MdAlertDialogHeader
                        {
                            ChildContent = new Slot(() => Spread(
                                new MdAlertDialogTitle { ChildContent = new Slot("Confirm?") },
                                new MdAlertDialogDescription { ChildContent = new Slot("Permanent action.") })),
                        },
                        new MdAlertDialogFooter
                        {
                            ChildContent = new Slot(() => Spread(
                                new MdAlertDialogCancel { ChildContent = new Slot("Cancel") },
                                new MdAlertDialogAction { Destructive = true, ChildContent = new Slot("Delete") })),
                        })),
                })),
        });
        await Assert.That(alertDlgView.Find("[data-slot=md-alert-dialog-title]").Text).IsEqualTo("Confirm?");
        await Assert.That(alertDlgView.Find("[data-slot=md-alert-dialog-action]").GetAttribute("class") ?? "").Contains("!bg-m3-error");
        alertDlgView.Dispose();

        using var colView = TestRenderer.Render(new MdCollapsible
        {
            DefaultOpen = true,
            Trigger = new Slot("Details"),
            ChildContent = new Slot("Hidden content"),
        });
        await Assert.That(colView.Find("[data-slot=md-collapsible]").GetAttribute("data-state")).IsEqualTo("open");
    }

    [Test]
    public async Task MdAlertMdBreadcrumbAndMdLabelRenderExpectedSemantics()
    {
        var dismissed = false;
        using var alertView = TestRenderer.Render(new MdAlert
        {
            Variant = "error",
            Title = "Failed",
            Dismissible = true,
            OnDismiss = () => dismissed = true,
            ChildContent = new Slot("Details"),
        });
        var alert = alertView.Find("[data-slot=md-alert]");
        await Assert.That(alert.GetAttribute("role")).IsEqualTo("alert");
        await Assert.That(alert.GetAttribute("data-variant")).IsEqualTo("error");
        alertView.Click(alertView.Find("[data-slot=md-alert-dismiss]"));
        await Assert.That(dismissed).IsTrue();
        alertView.Dispose();

        using var crumbView = TestRenderer.Render(new MdBreadcrumb
        {
            ChildContent = new Slot(() => Spread(
                new MdBreadcrumbItem { Href = "/", ChildContent = new Slot("Home") },
                new MdBreadcrumbItem { Current = true, ChildContent = new Slot("Current") })),
        });
        await Assert.That(crumbView.Find("[data-slot=md-breadcrumb-link]").GetAttribute("href")).IsEqualTo("/");
        await Assert.That(crumbView.Find("[data-slot=md-breadcrumb-current]").GetAttribute("aria-current")).IsEqualTo("page");
        crumbView.Dispose();

        using var labelView = TestRenderer.Render(new MdLabel
        {
            For = "field-1",
            Required = true,
            Error = true,
            Size = "lg",
            ChildContent = new Slot("Email"),
        });
        var label = labelView.Find("[data-slot=md-label]");
        await Assert.That(label.GetAttribute("for")).IsEqualTo("field-1");
        await Assert.That(label.GetAttribute("data-error")).IsEqualTo("true");
        await Assert.That(label.GetAttribute("class") ?? "").Contains("text-m3-error");
        await Assert.That(label.Text).Contains("*");
    }
}
