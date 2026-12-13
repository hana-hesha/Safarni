# UI Design Guide

Palette: Navy `#142B45`, Teal `#2A9D8F`, Off-white `#F7F8F5`, Sand `#E9E2D5`, Charcoal `#263238` (CSS variables in `css/main.css`).
Fonts: Cairo (Arabic) and Inter (English), loaded from Google Fonts; `html[lang="ar"]` switches the font stack.
Direction: `I18n.apply()` sets `lang` and `dir`, and swaps the Bootstrap stylesheet between LTR and the official RTL build. Custom CSS uses logical properties; arrows that must flip use `.rtl-flip`.
Components: navbar/footer/logo (`navigation.js`), place cards (grid/list), city cards, stat boxes, numbered map markers, toasts (`Utils.toast`), alerts, empty/loading states.
Accessibility: skip link, labelled form controls, `role="alert"/"status"` for messages, visible focus outline, charts have `aria-label`. Not yet audited with a screen reader or automated contrast tool.
Images: none are bundled; cards use an inline SVG placeholder until `ImageUrl` is set.


## Theme and logo (updated)

All theme colours are defined once, in the `:root` block at the top of `Frontend/css/main.css`. Change them there only.

| Variable | Value | Use |
|----------|-------|-----|
| `--brand-navy` | `#00004d` | Text, hero, footer, outline buttons |
| `--brand-orange` | `#eb5436` | Primary buttons, accents, map markers, charts |
| `--brand-light` | `#f5f5f5` | Page and navbar background (same as the logo background) |
| `--orange-text` | `#c23a1c` | Derived: darker orange for small orange text on light backgrounds |
| `--navy-soft` | `#4b4b75` | Derived: secondary (muted) text |
| `--tint`, `--line` | `#e9e9f0`, `#d8d8e4` | Derived: soft sections, placeholders, borders |

### Contrast (WCAG AA needs 4.5:1 for normal text, 3:1 for large text and graphics)

| Combination | Ratio | Result |
|-------------|-------|--------|
| Navy on light / white | 17.4 / 19.0 | Pass |
| White on navy | 19.0 | Pass |
| Navy text on orange (buttons, CTA) | 5.3 | Pass |
| Orange on navy | 5.3 | Pass |
| White text on orange | 3.6 | Fails for normal text, so it is not used |
| Orange text on light | 3.3 | Fails for text, so small orange text uses `--orange-text` (4.9) |
| Orange icons and borders on white | 3.6 | Pass for graphics (3:1) |

### Logo

The logo is the PNG supplied by the project owner (`Frontend/assets/logo/safarni-logo.png`). It has a `#f5f5f5` background and navy lettering, so it is placed on light surfaces: the navbar is light, and in the footer it sits on a light plate. It is cropped with CSS (`.safarni-logo`), and the file is untouched. To replace it, change `Layout.logoHtml()` in `js/navigation.js` and the `.safarni-logo` rule. A transparent or light-on-dark version would allow a navy navbar.
