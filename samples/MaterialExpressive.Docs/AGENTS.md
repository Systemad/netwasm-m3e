# Instructions for AI coding agents

<!-- nwui:begin: nwui init replaces what is between this and nwui:end -->
## User interface: NetWasm.UI Kit

The app's components come from [NetWasm.UI Kit](https://matengo.github.io/NetWasm.UI.Kit/), in the manner of
shadcn/ui. Their source is in `Components/UI`, belongs to this app and may be changed.

- Look for a component before writing one: `dotnet nwui search <words>`, such as `search modal`. It also finds
  whole pages to start from.
- Read how it is used first: `dotnet nwui view <name>` shows examples and every parameter. Do not guess them
  from shadcn/ui or Blazor.
- Add it with `dotnet nwui add <name>`. `dotnet nwui info` shows what is here already.
- In a `.nwui` file: `@using MaterialExpressive.Docs.Components.UI`. In C#: `using MaterialExpressive.Docs.Components.UI;`.
- Style with Tailwind CSS classes and the theme's colours (`bg-background`, `bg-card`, `bg-primary`,
  `text-muted-foreground`, `border`, `var(--chart-1)`), not `bg-blue-500` or hex values. Themes and dark mode
  depend on it.
- Write class names out in full. Tailwind finds them by reading the source, so `"p-" + size` gives no CSS.
- Use `ms-`, `pe-`, `start-` and `text-start`, not `ml-`, `pr-`, `left-` and `text-left`, so that the page also
  works from right to left.
- A button with only an icon needs an `aria-label`. A form control needs a `Label` or a `FormItem`.
- `wwwroot/app.css` is generated. Edit `styles/app.css`. Change the theme with `dotnet nwui apply <theme>`.
- The Kit's documentation in one file: https://matengo.github.io/NetWasm.UI.Kit/llms-full.txt
- The framework's: https://matengo.github.io/NetWasm.UI/llms-full.txt
<!-- nwui:end -->
