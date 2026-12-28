using System.Runtime.InteropServices.JavaScript;

namespace NetWasmBlueprint.Docs.Shared;

/// <summary>Browser helpers for persisting and syncing the active M3E theme to <c>localStorage</c> and <c>document.documentElement</c>.</summary>
internal static class SiteJs
{
    private const string Module = "blueprint.site";

    [JSImport("loadTheme", Module)]
    public static extern string LoadTheme();

    [JSImport("prefersDark", Module)]
    public static extern bool PrefersDark();

    [JSImport("applyDocumentTheme", Module)]
    public static extern void ApplyDocumentTheme(bool dark, string style, string serialized);
}
