# Product

## Register

product

## Users

Players running the multi-chapter ULTRAKILL WebGL/Wasm port directly in a desktop browser (`web-build/`), moving seamlessly between Prelude, Acts I–III, Cyber Grind, Sandbox, and Prime/Secret chapters while preserving one shared save profile.

## Product Purpose

Deliver an in-universe `--CHAPTER--` terminal launcher that faithfully mirrors ULTRAKILL's chapter selection menu, reads live completion, ranks, secrets, and preferences directly from Unity's shared IndexedDB save store (`/idbfs/ultrakill-web-shared`), and exposes focused sub-menus for difficulty selection, save import/export/slots, in-game tweaks, and WebGL/input settings without cluttering the primary screen.

## Brand Personality

Minimalist, razor-sharp, machine-terminal (high-contrast monochrome `#000`/`#fff`, authentic P-rank gold `#ffa500`/`#d69500`, clean 2px bordered bars, zero SaaS/AI chrome).

## Anti-references

- Generic SaaS dashboards, hero-plus-card grids, rounded glassmorphism panels, neon gradients, or status-badge clutter.
- Exposing every debug slider and WebGL diagnostic on the front screen when the user just wants to pick a chapter and play.
- Disconnected HTML launchers that ignore actual in-game progression, rank colors, difficulty state, or save slots.

## Design Principles

- **Faithful Front Screen First:** The root `--CHAPTER--` view matches the game's stark centered menu—chapter progress, P-rank gold fills, rank boxes, Cyber Grind, and Sandbox—while secondary tools live one click away in dedicated terminal sub-views (`-- DIFFICULTY --`, `-- SAVE DATA --`, `-- TWEAKS --`, `-- SETTINGS --`).
- **Real Save Integration:** Read and write Unity's real `/idbfs/ultrakill-web-shared` files (`Preferences/Prefs.json`, `Saves/Slot*/difficulty*progress.bepis`, `lvl*progress.bepis`, `cybergrindhighscore.bepis`) rather than duplicating parallel fake state.
- **Progressive Disclosure by Intent:** Clicking a campaign chapter opens its inline Layer/Level screen (plus `MAIN MENU`); clicking `-- STANDARD --` (difficulty), `SAVES`, `TWEAKS`, or `SETTINGS` opens clean focused terminal menus.
- **Forgiving Override:** Honor genuine progression locking by default like the game, while providing an explicit Unlock-All toggle in Tweaks so WebGL players can test or replay any stage at will.

## Accessibility & Inclusion

- Full keyboard navigation (`ArrowUp`/`ArrowDown`, `Enter`, `Escape` to go back), clear `:focus-visible` outlines, WCAG AA+ contrast on all active controls and modal/panel text, semantic roles/labels, and `@media (prefers-reduced-motion: reduce)` compliance.
