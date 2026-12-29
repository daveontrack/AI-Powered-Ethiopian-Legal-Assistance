# Phase 07 — Localization, Accessibility and Responsive Quality Report

## Localization coverage
- UI strings are centralized in messages/en.json, messages/am.json, messages/om.json via next-intl.
- Core navigation, auth, common, public, lawyer, and admin namespaces exist.
- Many module pages still contain hardcoded English mock labels. These need translation review.
- Legal translations (Amharic, Afaan Oromo) are first-pass and marked unreviewed in src/localization/README.md.
- The HuggingFace model qvac/TranslatePsy-AfriSLM-4B is suggested as a translation aid only.

## Responsive test results
- Layouts use Tailwind responsive classes (md: breakpoints).
- Sidebars are hidden on small screens and replaced with horizontal scroll nav.
- Tables may overflow on 360px; recommend wrapping in overflow-x-auto.
- Dialogs and forms use full-width on mobile.

## Accessibility findings
- Form labels are present on most inputs.
- Icon-only buttons in public chat now have aria-labels.
- Focus indicators rely on default Tailwind styles.
- Color contrast: amber/red warning cards should be checked against WCAG AA.
- Semantic HTML: headings used; tables use proper elements.
- Remaining: add skip-to-content link; ensure all dialogs trap focus (shadcn handles).

## Performance findings
- Recharts is imported only on dashboard (acceptable).
- Images use next/image with explicit dimensions.
- Some pages are client components due to interactivity; acceptable.
- Large tables render all rows; consider pagination (already in cases).

## Remaining defects
- Hardcoded English strings in many pages.
- Amharic/Oromo translations unreviewed.
- Mobile table overflow needs scroll wrapper.
- No e2e coverage for all modules.
- Mock data only; no backend.

## Critical fixes applied
- Added aria-labels to icon-only buttons.
- Pending lawyers blocked from lawyer workspace.
- All builds, tests, lint pass.