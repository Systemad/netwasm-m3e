# MdTabs

> Material Design 3 primary and secondary tabs with rounded-top and full-width active indicators.

## Install

```bash
dotnet nwui add @m3e/mdtabs
```

- **Registry ID:** `mdtabs`
- **Live Demo:** https://systemad.github.io/netwasm-m3e/mdtabs
- **Files:** `MdTab.nwui`, `MdTabPanel.nwui`, `MdTabs.nwui`, `MdTabsList.nwui`
- **NuGet Dependencies:** `NwUi`

## Examples

### Primary tabs

```nwui
<MdTabs Value="@primaryTab">
    <MdTabsList>
        <MdTab Value="flights">Flights</MdTab>
        <MdTab Value="trips">Trips</MdTab>
    </MdTabsList>
    <MdTabPanel Value="flights">Upcoming flights.</MdTabPanel>
    <MdTabPanel Value="trips">Saved itineraries.</MdTabPanel>
</MdTabs>
```

### Secondary tabs

```nwui
<MdTabs Variant="secondary" DefaultValue="overview">
    <MdTabsList>
        <MdTab Value="overview">Overview</MdTab>
        <MdTab Value="tokens">Tokens</MdTab>
    </MdTabsList>
    <MdTabPanel Value="overview">Overview panel.</MdTabPanel>
    <MdTabPanel Value="tokens">Tokens panel.</MdTabPanel>
</MdTabs>
```

### Full-width stretched tabs with Icon slot

```nwui
<MdTabs FullWidth="@(true)" DefaultValue="flights">
    <MdTabsList>
        <MdTab Value="flights">
            <template slot="Icon"><Icon Of="@Lucide.Plane" /></template>
            Flights
        </MdTab>
        <MdTab Value="trips">
            <template slot="Icon"><Icon Of="@Lucide.Briefcase" /></template>
            Trips
        </MdTab>
    </MdTabsList>
    <MdTabPanel Value="flights">Flights panel.</MdTabPanel>
    <MdTabPanel Value="trips">Trips panel.</MdTabPanel>
</MdTabs>
```

### Bottom header position

```nwui
<MdTabs Variant="secondary" FullWidth="@(true)" HeaderPosition="bottom" DefaultValue="overview">
    <MdTabsList>
        <MdTab Value="overview">
            <template slot="Icon"><Icon Of="@Lucide.House" /></template>
            Overview
        </MdTab>
        <MdTab Value="settings">
            <template slot="Icon"><Icon Of="@Lucide.Settings" /></template>
            Settings
        </MdTab>
    </MdTabsList>
    <MdTabPanel Value="overview">Overview panel.</MdTabPanel>
    <MdTabPanel Value="settings">Settings panel.</MdTabPanel>
</MdTabs>
```

### Scrollable tabs

```nwui
<MdTabs DefaultValue="tab1">
    <MdTabsList Scrollable="@(true)">
        <MdTab Value="tab1">Overview</MdTab>
        <MdTab Value="tab2">Architecture</MdTab>
        <MdTab Value="tab3">Color Tokens</MdTab>
    </MdTabsList>
    <MdTabPanel Value="tab1">Scrollable tab list.</MdTabPanel>
    <MdTabPanel Value="tab2">Architecture panel.</MdTabPanel>
    <MdTabPanel Value="tab3">Color tokens panel.</MdTabPanel>
</MdTabs>
```

## API Reference

### MdTabs Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `Variant` | `string` | `"primary"` | Tab style: primary (pill indicator) or secondary (full-width indicator). |
| `FullWidth` | `bool` | `false` | Stretches tabs evenly across the header via flex-1 on tabs and w-full on the tab list. |
| `HeaderPosition` | `string` | `"top"` | Places the tab header at top or bottom of the tab panels. |
| `Value` | `Signal<string?>?` | `null` | Controlled active tab value. |
| `DefaultValue` | `string?` | `null` | Initial active tab when uncontrolled. |
| `OnValueChange` | `Action<string?>?` | `null` | Callback when active tab changes. |

### MdTabsList & MdTab Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `MdTabsList.Scrollable` | `bool` | `false` | Enables horizontal overflow scrolling (overflow-x-auto) with non-shrinking tabs. |
| `MdTab.Icon` | `Slot?` | `null` | Optional icon slot (<template slot="Icon">) stacked above the label for primary tabs or inline for secondary tabs. |
| `MdTab.Value` | `string` | `""` | Tab identifier matched against MdTabs Value and MdTabPanel Value. |
| `MdTab.Disabled` | `bool` | `false` | Disables interaction on the tab. |

