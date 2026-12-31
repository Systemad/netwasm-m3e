using System.Collections.Generic;
using NetWasm.UI;
using NetWasm.UI.Reactive;
using NetWasm.UI.Testing;
using static NetWasm.UI.Html;

namespace MaterialExpressive.Tests;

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
            Items = new[] { "Anna" },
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
            Items = new[] { "Row" },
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
            Items = new[] { "Zoe", "Anna" },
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

    private sealed record Playlist(string Id, string Title, int Tracks);

    [Test]
    public async Task AvatarFallbackIsFlexCentered()
    {
        using var view = TestRenderer.Render(new MdAvatar { Fallback = "AB" });
        var cls = view.Find("[data-slot=md-avatar-fallback]").GetAttribute("class") ?? "";
        await Assert.That(cls).Contains("inline-flex");
        await Assert.That(cls).Contains("items-center");
        await Assert.That(cls).Contains("justify-center");
    }

    [Test]
    public async Task ReactiveItemsPreserveSortAndControlledPageResets()
    {
        var items = new Signal<IReadOnlyList<Playlist>>(new[]
        {
            new Playlist("1", "Bravo", 20),
            new Playlist("2", "Alpha", 10),
            new Playlist("3", "Delta", 40),
            new Playlist("4", "Charlie", 30),
        });
        var currentPage = new Signal<int>(2);
        var selected = new Signal<HashSet<string>>(["1"]);

        using var view = TestRenderer.Render(new MdDataTable<Playlist>
        {
            Items = new Prop<IReadOnlyList<Playlist>>(() => items.Value),
            CurrentPage = currentPage,
            PageSize = 2,
            RowSelected = p => selected.Value.Contains(p.Id),
            Columns = [
                new() { Key = "title", Header = "Title", Value = p => p.Title },
                new() { Key = "tracks", Header = "Tracks", Value = p => p.Tracks.ToString(), SortBy = p => p.Tracks },
            ],
        });

        // Sort ascending by Title (resets controlled page to 1)
        view.Click(view.Find("[data-column=title]"));
        await Assert.That(currentPage.Value).IsEqualTo(1);
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("Alpha");
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[1].GetAttribute("data-selected")).IsEqualTo("true");

        // Toggle selection reactively
        selected.Value = ["2"];
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].GetAttribute("data-selected")).IsEqualTo("true");
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[1].GetAttribute("data-selected")).IsNull();

        // Advance to page 2, then externally filter items — sort stays ascending and page clamps cleanly
        currentPage.Value = 2;
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("Charlie");

        items.Value = new[]
        {
            new Playlist("5", "Echo", 50),
            new Playlist("2", "Alpha", 15),
        };
        currentPage.Value = 1;
        var rows = view.FindAll("[data-slot=md-data-table-row]");
        await Assert.That(rows.Count).IsEqualTo(2);
        await Assert.That(rows[0].Text).Contains("Alpha");
        await Assert.That(rows[0].Text).Contains("15");
        await Assert.That(rows[1].Text).Contains("Echo");
    }

    [Test]
    public async Task RowKeyReusesOrUpdatesRowOnRefresh()
    {
        var items = new Signal<IReadOnlyList<Playlist>>(new[] { new Playlist("p1", "Morning", 10) });
        using var view = TestRenderer.Render(new MdDataTable<Playlist>
        {
            Items = new Prop<IReadOnlyList<Playlist>>(() => items.Value),
            RowKey = p => p.Id,
            Columns = [
                new() { Key = "title", Header = "Title", Value = p => p.Title },
                new() { Key = "tracks", Header = "Tracks", Value = p => p.Tracks.ToString(), SortBy = p => p.Tracks },
            ],
        });
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("10");
        items.Value = new[] { new Playlist("p1", "Morning", 25) };
        await Assert.That(view.FindAll("[data-slot=md-data-table-row]")[0].Text).Contains("25");
    }
}
