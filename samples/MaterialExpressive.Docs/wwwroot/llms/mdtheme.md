# MdTheme

> Pure C# Material Design 3 Expressive dynamic color generator supporting all 9 scheme variants and 3 contrast levels.

## Install

```bash
dotnet nwui add @m3e/mdtheme
```

- **Registry ID:** `mdtheme`
- **Live Demo:** https://systemad.github.io/material-expressive/themes
- **Files:** `MdTheme.cs`, `MdTokens.cs`
- **NuGet Dependencies:** `NwUi`

## Dynamic Theme & Tokens

MaterialExpressive uses Material Design 3 (2025 Expressive spec) OKLCH CSS custom properties (`--m3-*`) defined in `src/Styles/m3.css` and generated dynamically via `MdTheme.GenerateCss(...)`.

### Supported Schemes (`MdTheme.Scheme`)
- `tonal-spot` (default), `expressive`, `vibrant`, `fidelity`, `content`, `neutral`, `monochrome`, `fruit-salad`, `rainbow`

### Contrast & Motion
- Contrast: `standard`, `medium`, `high`
- Motion (`data-m3-motion`): `expressive`, `standard`

### Shared Spacing & Alignment Constants (`MdTokens.cs`)
- `MdSpace`: `None` (`"none"`), `Xs` (`"xs"`), `Sm` (`"sm"`), `Md` (`"md"`), `Lg` (`"lg"`), `Xl` (`"xl"`)
- `MdAlign`: `Start`, `Center`, `End`, `Stretch`, `Baseline`
- `MdJustify`: `Start`, `Center`, `End`, `Between`, `Around`, `Evenly`

