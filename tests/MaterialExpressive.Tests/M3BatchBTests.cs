using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

[NotInParallel]
public sealed class M3BatchBTests
{
    [Test]
    public async Task MdTopAppBarAndMdToolbarRenderVariantsAndStates()
    {
        using var barView = TestRenderer.Render(new MdTopAppBar
        {
            Variant = MdTopAppBar.Variants.Medium,
            Scrolled = true,
            Title = "Library",
            Subtitle = "24 items",
        });

        var bar = barView.Find("[data-slot=md-top-app-bar]");
        await Assert.That(bar.GetAttribute("data-variant")).IsEqualTo("medium");
        await Assert.That(bar.GetAttribute("data-scrolled")).IsEqualTo("true");
        await Assert.That(bar.GetAttribute("class")).Contains("bg-m3-surface-container");
        barView.Dispose();

        using var tbView = TestRenderer.Render(new MdToolbar
        {
            Variant = MdToolbar.Variants.Vibrant,
            Layout = MdToolbar.Layouts.Floating,
            Orientation = MdOrientation.Vertical,
            ChildContent = new Slot("Tools"),
        });

        var tb = tbView.Find("[data-slot=md-toolbar]");
        await Assert.That(tb.GetAttribute("role")).IsEqualTo("toolbar");
        await Assert.That(tb.GetAttribute("aria-orientation")).IsEqualTo("vertical");
        await Assert.That(tb.GetAttribute("class")).Contains("bg-m3-primary-container");
    }

    [Test]
    public async Task MdNavigationBarAndMdNavigationRailSwitchActiveDestination()
    {
        var nav = new Signal<string?>("home");
        using var navView = TestRenderer.Render(new MdNavigationBar
        {
            Value = nav,
            ChildContent = new Slot(() => Spread(
                new MdNavigationBarItem { Value = "home", Label = "Home" },
                new MdNavigationBarItem { Value = "inbox", Label = "Inbox" })),
        });

        var items = navView.FindAll("[data-slot=md-navigation-bar-item]");
        await Assert.That(items[0].GetAttribute("aria-current")).IsEqualTo("page");
        navView.Click(items[1]);
        await Assert.That(nav.Value).IsEqualTo("inbox");
        await Assert.That(items[1].GetAttribute("aria-current")).IsEqualTo("page");
        navView.Dispose();

        var railVal = new Signal<string?>("mail");
        using var railView = TestRenderer.Render(new MdNavigationRail
        {
            Value = railVal,
            Expanded = true,
            ChildContent = new Slot(() => Spread(
                new MdNavigationRailItem { Value = "mail", Label = "Mail" },
                new MdNavigationRailItem { Value = "chat", Label = "Chat" })),
        });

        var rail = railView.Find("[data-slot=md-navigation-rail]");
        await Assert.That(rail.GetAttribute("data-expanded")).IsEqualTo("true");
        railView.Click(railView.FindAll("[data-slot=md-navigation-rail-item]")[1]);
        await Assert.That(railVal.Value).IsEqualTo("chat");
    }

    [Test]
    public async Task MdAppShellMdSnackbarAndMdTableRenderExpectedStructure()
    {
        using var shellView = TestRenderer.Render(new MdAppShell
        {
            Contained = true,
            TopBar = new Slot(() => new MdTopAppBar { Title = "Shell" }.Render()),
            ChildContent = new Slot("Body"),
        });
        await Assert.That(shellView.Find("[data-slot=md-app-shell]").GetAttribute("data-contained")).IsEqualTo("true");
        await Assert.That(shellView.Find("[data-slot=md-app-shell-main]").Text).IsEqualTo("Body");
        shellView.Dispose();

        var open = new Signal<bool>(true);
        var acted = false;
        using var snackView = TestRenderer.Render(new MdSnackbar
        {
            Open = open,
            Message = "Saved",
            ActionLabel = "Undo",
            ShowClose = true,
            OnAction = () => acted = true,
        });
        snackView.Click(snackView.Find("[data-slot=md-snackbar-action]"));
        await Assert.That(acted).IsTrue();
        snackView.Click(snackView.Find("[data-slot=md-snackbar-close]"));
        await Assert.That(open.Value).IsFalse();
        snackView.Dispose();

        using var tableView = TestRenderer.Render(new MdTable
        {
            ChildContent = new Slot(() => Spread(
                new MdTableHeader
                {
                    ChildContent = new Slot(() => new MdTableRow
                    {
                        ChildContent = new Slot(() => new MdTableHead { ChildContent = new Slot("Name") }.Render()),
                    }.Render()),
                },
                new MdTableBody
                {
                    ChildContent = new Slot(() => new MdTableRow
                    {
                        Selected = true,
                        ChildContent = new Slot(() => new MdTableCell { ChildContent = new Slot("Alpha") }.Render()),
                    }.Render()),
                })),
        });

        await Assert.That(tableView.Find("[data-slot=md-table-head]").Text).IsEqualTo("Name");
        await Assert.That(tableView.Find("[data-slot=md-table-cell]").Text).IsEqualTo("Alpha");
        await Assert.That(tableView.FindAll("[data-slot=md-table-row]")[1].GetAttribute("data-selected")).IsEqualTo("true");
    }

    [Test]
    public async Task MdDialogAndMdBottomSheetWrapNwUiPrimitives()
    {
        using var dialogView = TestRenderer.Render(new MdDialog
        {
            ChildContent = new Slot(() => Spread(
                new MdDialogTrigger { ChildContent = new Slot("Open") },
                new MdDialogContent
                {
                    ChildContent = new Slot(() => Spread(
                        new MdDialogHeader
                        {
                            ChildContent = new Slot(() => Spread(
                                new MdDialogTitle { ChildContent = new Slot("Confirm") },
                                new MdDialogDescription { ChildContent = new Slot("Proceed?") })),
                        },
                        new MdDialogFooter
                        {
                            ChildContent = new Slot(() => new MdDialogClose { ChildContent = new Slot("Close") }.Render()),
                        })),
                })),
        });

        await Assert.That(dialogView.Find("[data-slot=md-dialog-trigger]").Text).IsEqualTo("Open");
        await Assert.That(dialogView.Find("[data-slot=md-dialog-content]").GetAttribute("class")).Contains("rounded-m3-xl");
        dialogView.Dispose();

        using var sheetView = TestRenderer.Render(new MdBottomSheet
        {
            ChildContent = new Slot(() => Spread(
                new MdBottomSheetTrigger { ChildContent = new Slot("Sheet") },
                new MdBottomSheetContent
                {
                    ChildContent = new Slot(() => new MdBottomSheetTitle { ChildContent = new Slot("Actions") }.Render()),
                })),
        });

        await Assert.That(sheetView.Find("[data-slot=md-bottom-sheet-handle]")).IsNotNull();
        await Assert.That(sheetView.Find("[data-slot=md-bottom-sheet-content]").GetAttribute("class")).Contains("rounded-t-m3-xl");
    }
}
