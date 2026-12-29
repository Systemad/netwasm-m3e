using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace NetWasm.M3E.Tests;

[NotInParallel]
public sealed class DataTableTests
{
    [Test]
    public async Task BuiltInColumnsWorkWithoutDocsStyles()
    {
        var actions = MdDataColumn<string>.Actions(x => "Actions for " + x,
            new(x => new MdMenuItem { ChildContent = new NetWasm.UI.Slot(x) }));
        using var view = TestRenderer.Render(new MdDataTable<string>
        {
            Items = ["Anna"],
            Columns = [
                MdDataColumn<string>.Avatar("user", "User", x => x, _ => "A"),
                MdDataColumn<string>.Status("state", "State", _ => "Active", _ => true),
                actions,
            ],
        });
        var cells = view.FindAll("td");
        await Assert.That(cells[0].Text).Contains("Anna");
        await Assert.That(cells[1].Text).IsEqualTo("Active");
        await Assert.That(cells[1].GetAttribute("class") ?? "").Contains("text-center");
        await Assert.That(view.Find("[data-slot=md-menu-trigger]").GetAttribute("aria-label")).IsEqualTo("Actions for Anna");
        await Assert.That(actions.Filterable).IsFalse();
        await Assert.That(actions.Sortable).IsFalse();
    }

    [Test]
    public async Task AlignmentDefaultsAndOverridesApplyToHeadersAndCells()
    {
        using var view = TestRenderer.Render(new MdDataTable<string>
        {
            Items = ["Row"],
            Columns = [
                new() { Key = "first" },
                new() { Key = "second" },
                new() { Key = "third", Sortable = false },
                new() { Key = "name", Align = "start" },
                new() { Key = "amount", Align = "end" },
            ],
        });
        string[] expected = ["text-start", "text-center", "text-center", "text-start", "text-end"];
        foreach (var tag in new[] { "th", "td" })
        {
            var cells = view.FindAll(tag);
            await Assert.That(cells.Count).IsEqualTo(expected.Length);
            for (var i = 0; i < expected.Length; i++)
                await Assert.That(cells[i].GetAttribute("class") ?? "").Contains(expected[i]);
        }
    }

    [Test]
    public async Task TemplatesKeepSearchAndSortIndependent()
    {
        using var view = TestRenderer.Render(new MdDataTable<string>
        {
            Items = ["Zoe", "Anna"],
            Filterable = true,
            Columns = [
                new() { Key = "name", HeaderTemplate = new("Person"), Value = x => x,
                    FilterBy = x => x == "Zoe" ? "north" : "south",
                    CellTemplate = new(x => Span(Attr("data-person", x), x)) },
                new() { Key = "action", Sortable = false, Filterable = false, Value = _ => "north" },
            ],
        });
        var sort = view.Find("[data-slot=md-data-table-sort]");
        await Assert.That(sort.Text).Contains("Person");
        view.Click(sort);
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("Anna");
        view.Input(view.Find("[data-slot=md-data-table-filter]"), "NORTH");
        var rows = view.FindAll("[data-slot=md-data-table-row]");
        await Assert.That(rows.Count).IsEqualTo(1);
        await Assert.That(rows[0].Text).Contains("Zoe");
    }
}
