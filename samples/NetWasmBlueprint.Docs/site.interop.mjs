// [JSImport] module "blueprint.site" (see Shared/SiteJs.cs).

const THEME_KEY = "m3e-theme";

export function loadTheme() {
  try { return localStorage.getItem(THEME_KEY) ?? ""; } catch { return ""; }
}

export function prefersDark() {
  return document.documentElement.classList.contains("dark");
}

export function applyDocumentTheme(dark, style, serialized) {
  const root = document.documentElement;
  const isDark = Boolean(dark);
  root.classList.toggle("dark", isDark);
  root.style.cssText = style || "";
  root.style.colorScheme = isDark ? "dark" : "light";
  try { if (serialized) localStorage.setItem(THEME_KEY, serialized); } catch { }
}
