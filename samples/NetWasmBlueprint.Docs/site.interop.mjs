// [JSImport] module "blueprint.site" (see Shared/SiteJs.cs).

export function applyDocumentTheme(dark, style) {
  const root = document.documentElement;
  root.classList.toggle("dark", Boolean(dark));
  root.style.cssText = style || "";
  root.style.colorScheme = dark ? "dark" : "light";
}
