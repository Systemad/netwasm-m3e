# MdCarousel

> Material Design 3 Expressive snap-scrolling multi-browse and hero carousel with rounded-m3-xl slides.

## Install

```bash
dotnet nwui add @m3e/mdcarousel
```

- **Registry ID:** `mdcarousel`
- **Live Demo:** https://systemad.github.io/material-expressive/mdcarousel
- **Files:** `MdCarousel.nwui`, `MdCarouselItem.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Multi-browse dynamic morphing (M3 Expressive)

```nwui
<MdCarousel Mode="multi-browse" Loop="@(true)" ShowIndicators="@(showIndicators.Value)">
    <MdCarouselItem Title="Valley" Subtitle="Wander beyond the ridge">...</MdCarouselItem>
    <MdCarouselItem Title="Lakeside" Subtitle="Make time for the view">...</MdCarouselItem>
    <MdCarouselItem Title="Alpine lake" Subtitle="Find your quiet corner">...</MdCarouselItem>
    <MdCarouselItem Title="Forest trail" Subtitle="Follow the sunlit path">...</MdCarouselItem>
</MdCarousel>
```

### Hero dynamic morphing (auto-play 3.5s, no indicators)

```nwui
<MdCarousel Mode="hero" Loop="@(true)" ShowIndicators="@(false)" AutoPlayMs="@(3500)">
    <MdCarouselItem Title="Expressive Color" Subtitle="9 official M3 schemes">...</MdCarouselItem>
    <MdCarouselItem Title="Spring Motion" Subtitle="Spatial & effects curves">...</MdCarouselItem>
</MdCarousel>
```

### Paged single-slide carousel

```nwui
<MdCarousel Mode="paged" Loop="@(true)">
    <MdCarouselItem Title="Slide 1" Subtitle="Full-width slide">...</MdCarouselItem>
    <MdCarouselItem Title="Slide 2" Subtitle="Smooth track">...</MdCarouselItem>
</MdCarousel>
```

## API Reference

### MdCarousel & MdCarouselItem Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Mode` | `string` | `"multi-browse"` | Layout mode: multi-browse (dynamic focal + medium + sliver morph), hero (wide focal + previews), or paged. |
| `ActiveIndex` | `Signal<int>?` | `null` | Controlled 0-based active slide index. |
| `DefaultIndex` | `int` | `0` | Initial slide index when uncontrolled. |
| `ShowArrows` | `bool` | `true` | Displays RTL-aware previous/next navigation buttons. |
| `ShowIndicators` | `bool` | `true` | Displays M3E morphing pill dot indicators (set false to hide). |
| `Loop` | `bool` | `true` | Enables infinite wrap-around from last slide back to first. |
| `AutoPlayMs` | `int` | `0` | Auto-advance delay in milliseconds (0 disables; pauses on hover). |
| `OnIndexChange` | `Action<int>?` | `null` | Callback invoked when active slide changes. |
| `Item.Title / Subtitle` | `string` | `""` | Bottom overlay title and subtitle (automatically fades in on focal slides). |
| `Item.Scrim` | `bool` | `true` | Applies a dark bottom gradient scrim behind Title/Subtitle. |

