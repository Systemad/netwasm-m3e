using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasmBlueprint.Tests;

[NotInParallel]
public sealed class TableTests
{
    [Test]
    public async Task FullTableRendersSemanticElementsDataSlotsAndLogicalClasses()
    {
        using var view = TestRenderer.Render(new Table
        {
            ChildContent = new Slot(() => Spread(
                new TableCaption { ChildContent = new Slot("Recent invoices") },
                new TableHeader
                {
                    ChildContent = new Slot(() => new TableRow
                    {
                        ChildContent = new Slot(() => Spread(
                            new TableHead { ChildContent = new Slot("Invoice") },
                            new TableHead { Attributes = [Class("text-end")], ChildContent = new Slot("Amount") })),
                    }),
                },
                new TableBody
                {
                    ChildContent = new Slot(() => new TableRow
                    {
                        ChildContent = new Slot(() => Spread(
                            new TableCell { ChildContent = new Slot("INV001") },
                            new TableCell { Attributes = [Class("text-end")], ChildContent = new Slot("$250.00") })),
                    }),
                },
                new TableFooter
                {
                    ChildContent = new Slot(() => new TableRow
                    {
                        ChildContent = new Slot(() => Spread(
                            new TableCell { ChildContent = new Slot("Total") },
                            new TableCell { Attributes = [Class("text-end")], ChildContent = new Slot("$250.00") })),
                    }),
                })),
        });

        var container = view.Find("[data-slot=table-container]");
        var table = view.Find("[data-slot=table]");
        var caption = view.Find("[data-slot=table-caption]");
        var header = view.Find("[data-slot=table-header]");
        var body = view.Find("[data-slot=table-body]");
        var footer = view.Find("[data-slot=table-footer]");
        var heads = view.FindAll("[data-slot=table-head]");
        var cells = view.FindAll("[data-slot=table-cell]");
        var rows = view.FindAll("[data-slot=table-row]");

        await Assert.That(container.Tag).IsEqualTo("div");
        await Assert.That(container.GetAttribute("class")).Contains("overflow-x-auto");
        await Assert.That(table.Tag).IsEqualTo("table");
        await Assert.That(table.GetAttribute("class")).Contains("caption-bottom");
        await Assert.That(caption.Tag).IsEqualTo("caption");
        await Assert.That(caption.Text).IsEqualTo("Recent invoices");
        await Assert.That(caption.GetAttribute("class")).Contains("text-muted-foreground");
        await Assert.That(header.Tag).IsEqualTo("thead");
        await Assert.That(body.Tag).IsEqualTo("tbody");
        await Assert.That(footer.Tag).IsEqualTo("tfoot");
        await Assert.That(footer.GetAttribute("class")).Contains("bg-muted/50");
        await Assert.That(rows.Count).IsEqualTo(3);

        await Assert.That(heads.Count).IsEqualTo(2);
        await Assert.That(heads[0].Tag).IsEqualTo("th");
        await Assert.That(heads[0].GetAttribute("scope")).IsEqualTo("col");
        await Assert.That(heads[0].GetAttribute("class")).Contains("text-start");
        await Assert.That(heads[0].GetAttribute("class")).Contains("pe-0");
        await Assert.That(heads[0].GetAttribute("class")).DoesNotContain("text-left");
        await Assert.That(heads[1].GetAttribute("class")).Contains("text-end");

        await Assert.That(cells.Count).IsEqualTo(4);
        await Assert.That(cells[0].Tag).IsEqualTo("td");
        await Assert.That(cells[0].GetAttribute("class")).Contains("pe-0");
        await Assert.That(cells[0].Text).IsEqualTo("INV001");
        await Assert.That(cells[3].Text).IsEqualTo("$250.00");
    }

    [Test]
    public async Task CallerAttributesAndClassesForwardToEveryTablePart()
    {
        using var view = TestRenderer.Render(new Table
        {
            ContainerClass = "rounded-md border",
            Attributes = [Attr("data-testid", "custom-table"), Attr("aria-label", "Invoices"), Class("min-w-full")],
            ChildContent = new Slot(() => Spread(
                new TableCaption { Attributes = [Attr("data-testid", "custom-caption"), Class("italic")], ChildContent = new Slot("Summary") },
                new TableHeader
                {
                    Attributes = [Attr("data-testid", "custom-header"), Class("bg-muted/30")],
                    ChildContent = new Slot(() => new TableRow
                    {
                        Attributes = [Attr("data-testid", "custom-header-row"), Class("h-12")],
                        ChildContent = new Slot(() => new TableHead
                        {
                            Attributes = [Attr("data-testid", "custom-head"), Attr("scope", "row"), Class("uppercase")],
                            ChildContent = new Slot("Name"),
                        }),
                    }),
                },
                new TableBody
                {
                    Attributes = [Attr("data-testid", "custom-body"), Class("divide-y")],
                    ChildContent = new Slot(() => new TableRow
                    {
                        Attributes = [Attr("data-testid", "custom-body-row"), Attr("data-state", "selected")],
                        ChildContent = new Slot(() => new TableCell
                        {
                            Attributes = [Attr("data-testid", "custom-cell"), Attr("colspan", "2"), Class("font-mono")],
                            ChildContent = new Slot("Ada"),
                        }),
                    }),
                },
                new TableFooter
                {
                    Attributes = [Attr("data-testid", "custom-footer"), Class("text-xs")],
                    ChildContent = new Slot(() => new TableRow
                    {
                        ChildContent = new Slot(() => new TableCell { ChildContent = new Slot("1 row") }),
                    }),
                })),
        });

        var container = view.Find("[data-slot=table-container]");
        var table = view.Find("[data-testid=custom-table]");
        var caption = view.Find("[data-testid=custom-caption]");
        var header = view.Find("[data-testid=custom-header]");
        var head = view.Find("[data-testid=custom-head]");
        var body = view.Find("[data-testid=custom-body]");
        var bodyRow = view.Find("[data-testid=custom-body-row]");
        var cell = view.Find("[data-testid=custom-cell]");
        var footer = view.Find("[data-testid=custom-footer]");

        await Assert.That(container.GetAttribute("class")).Contains("overflow-x-auto");
        await Assert.That(container.GetAttribute("class")).Contains("rounded-md border");
        await Assert.That(table.GetAttribute("aria-label")).IsEqualTo("Invoices");
        await Assert.That(table.GetAttribute("class")).Contains("min-w-full");
        await Assert.That(table.GetAttribute("class")).Contains("w-full");
        await Assert.That(caption.GetAttribute("class")).Contains("italic");
        await Assert.That(header.GetAttribute("class")).Contains("bg-muted/30");
        await Assert.That(head.GetAttribute("scope")).IsEqualTo("row");
        await Assert.That(head.GetAttribute("class")).Contains("uppercase");
        await Assert.That(body.GetAttribute("class")).Contains("divide-y");
        await Assert.That(bodyRow.GetAttribute("data-state")).IsEqualTo("selected");
        await Assert.That(cell.GetAttribute("colspan")).IsEqualTo("2");
        await Assert.That(cell.GetAttribute("class")).Contains("font-mono");
        await Assert.That(footer.GetAttribute("class")).Contains("text-xs");
    }

    [Test]
    public async Task TableRowSelectedPropTogglesDataStateReactivelyAndSupportsTwentyCycles()
    {
        var selected = new Signal<bool>(false);
        var containerClass = new Signal<string?>(null);

        using var view = TestRenderer.Render(new Table
        {
            ContainerClass = containerClass,
            ChildContent = new Slot(() => new TableBody
            {
                ChildContent = new Slot(() => new TableRow
                {
                    Selected = selected,
                    ChildContent = new Slot(() => new TableCell { ChildContent = new Slot("Row 1") }),
                }),
            }),
        });

        var container = view.Find("[data-slot=table-container]");
        var row = view.Find("[data-slot=table-row]");

        await Assert.That(row.GetAttribute("data-state")).IsNull();
        await Assert.That(row.GetAttribute("class")).Contains("data-[state=selected]:bg-muted");
        await Assert.That(row.GetAttribute("class")).Contains("hover:bg-muted/50");

        for (var i = 0; i < 20; i++)
        {
            selected.Value = true;
            await Assert.That(row.GetAttribute("data-state")).IsEqualTo("selected");

            selected.Value = false;
            await Assert.That(row.GetAttribute("data-state")).IsNull();
        }

        containerClass.Value = "max-h-64";
        await Assert.That(container.GetAttribute("class")).Contains("max-h-64");
        containerClass.Value = null;
        await Assert.That(container.GetAttribute("class")).DoesNotContain("max-h-64");
    }
}
