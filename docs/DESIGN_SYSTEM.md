# WorkStudy OS — Design System Specification

> **Direction:** Modern Editorial precision + Tonal Minimalism  
> **Summary:** A crisp, editorial-grade mobile productivity system designed for working students balancing shifts, classes, and academic deadlines.

---

## 1. Color Palette

- **Primary:** Deep Petrol Teal (`#003441`) — focus, reliability, academic rigor.
- **Secondary:** Warm Amber (`#A04100`) — work shifts and urgent schedule actions.
- **Domain Categories:**
  - `study`: `#D1FAE5` container / `#064E3B` ink (Botanical Emerald)
  - `work`: `#FEF3C7` container / `#78350F` ink (Warm Amber)
  - `class`: `#E0E7FF` container / `#312E81` ink (Academic Indigo)

### Light & Dark Mode Tokens

| Token | Light | Dark |
|---|---|---|
| `primary` | `#003441` | `#9ACEE1` |
| `on-primary` | `#FFFFFF` | `#003542` |
| `primary-container` | `#0F4C5C` | `#0F4C5C` |
| `on-primary-container` | `#DCF5FF` | `#DCF5FF` |
| `secondary` | `#A04100` | `#FFB693` |
| `on-secondary` | `#FFFFFF` | `#562000` |
| `secondary-container` | `#FFDBCC` | `#7A3000` |
| `on-secondary-container` | `#5E2300` | `#FFDBCC` |
| `tertiary` | `#482700` | `#F3BC87` |
| `on-tertiary` | `#FFFFFF` | `#492901` |
| `error` | `#BA1A1A` | `#FFB4AB` |
| `on-error` | `#FFFFFF` | `#690005` |
| `error-container` | `#FFDAD6` | `#93000A` |
| `on-error-container` | `#93000A` | `#FFDAD6` |
| `background` / `surface` | `#F9F9FA` | `#111415` |
| `on-background` / `on-surface` | `#191C1D` | `#E1E2E4` |
| `surface-container-lowest` | `#FFFFFF` | `#0C0F10` |
| `surface-container-low` | `#F3F4F5` | `#191C1D` |
| `surface-container` | `#EDEEEF` | `#1D2021` |
| `surface-container-high` | `#E7E8E9` | `#282A2B` |
| `surface-variant` | `#DCE4E7` | `#40484B` |
| `on-surface-variant` | `#40484B` | `#C0C8CB` |
| `outline` | `#70787C` | `#8A9295` |
| `outline-variant` | `#C0C8CB` | `#40484B` |

---

## 2. Typography

- **Headings / Display:** `Afacad Flux` (`display-lg` 36/42, `display-lg-mobile` 28/34, `headline-lg` 24/30, `headline-md` 20/26)
- **Body / Labels / Navigation:** `Instrument Sans` (`title-md` 16/22, `body-md` 14/20, `body-sm` 13/18, `label-lg` 14/18, `label-sm` 11/14)
- **Schedules / Durations / Metrics:** `Source Code Pro` (`mono-md` 13/18, `font-variant-numeric: tabular-nums`)

---

## 3. Layout, Spacing, Shapes & Motion

- **Mobile-First Fluid Grid:** `390px` target viewport, `max-width: 480px` centered container, `20px` page margins, `16px` card padding, `24px` section gaps, fixed bottom navigation dock with `84px` bottom clearance on `<main>`.
- **Elevation:** Tonal layering (`#F9F9FA` ground → `#FFFFFF` card with `1px` `outline-variant` hairline → `#F3F4F5` nested rows). Floating bottom dock & modal sheets use `0 4px 20px rgba(0, 20, 28, 0.08)`.
- **Radii:** `sm: 8px`, `DEFAULT: 10px`, `md: 12px` (buttons/inputs), `lg: 16px` (primary cards), `xl: 20px`, `full: 9999px` (category pills).
- **Motion:** `state-change` (`120ms ease-out`), `surface-enter` (`240ms cubic-bezier(0.2, 0, 0, 1)`), `surface-exit` (`160ms cubic-bezier(0.3, 0, 1, 1)`). Never animate layout-affecting properties.
- **Voice & Copy:** Sentence case everywhere (`Add work shift`, `Today at a glance`, `Study next`), verb + outcome CTAs (`Start session`, `Build my plan`), `HH:MM – HH:MM` with `tabular-nums`.

---

## 4. Canonical Component Sticker Sheets (Shared UI Mapping)

When translating the HTML sticker sheets into Blazor (`src/WorkStudyOS.Shared/Components/`):
- `components/badge.html` (`badge-numeric`, `badge-dot`) → `WsoBadge.razor`
- `components/button.html` (`button-primary`, `button-icon`, `button-with-icon`) → `WsoButton.razor`
- `components/card.html` (`card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`) → `WsoCard.razor`
- `components/input-field.html` (`input-field-text`, `input-field-icon`) → `WsoInputField.razor`
- `components/tabs.html` (`tabs-horizontal`, `tabs-with-icon`) → `WsoTabs.razor`
