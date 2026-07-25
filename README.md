# Dark Star — the TurboForth original, kept for reference

`darkstar-turboforth.fs` is the TI-99/4A TurboForth source for Dark Star,
by Mark Wills, copied verbatim from the copy-paste box on

    http://turboforth.net/fun/darkstar.html

fetched 2026-07-25. Reference material for the BasicForth port — not our code,
not built by anything here. `testing/` is gitignored, so it stays local.

The page describes it as based on the Jupiter Ace version (look and feel of
the graphics, plus a timer and three lives), with the level data taken from
the z88dk website, where Dark Star ships as a demo project.

No licence is stated on the page. Worth asking the author before publishing a
port that reuses the level data or the character art; the game *design* is his
either way, so credit him in whatever we ship.

## What is in the file

755 lines: 71 definitions, entry point `DarkStar` at line 595, then the level
table from line 605 — verified complete at 950 bytes = 25 levels x 38 bytes,
which matches the `38 * 'LevelData +` indexing in the code.

The game: collect every power crystal on each of 25 levels against a clock.
Your robot slides until it hits something, so a second robot gets parked as a
blocker to reach crystals that are otherwise unreachable.

## What has to change for BasicForth

The full mapping is in the session notes; the short version:

- **`GCHAR`/`HCHAR` — the screen IS the data structure.** Walls and orbs are
  tested by reading back the character at a cell. We have pixels, not a
  character map, so the port needs a level grid in memory (a byte per cell,
  32x24 = 768) with drawing derived from it. Decide this before writing much:
  it touches collision, orb counting and redraw.
- **`DCHAR`/`DATA` UDGs port almost as-is.** 8 bytes per 8x8 character,
  MSB-first, one byte per row — `stamp`'s format. Each 16x16 object is 2x2
  characters, so four UDG blocks merge into one 32-byte 16x16 stamp. Check how
  the placement code orders the four cells before assuming the layout.
- **`COLOR` sets disappear** — `stamp` takes its colour at draw time, so the
  TI's one-colour-per-8-characters rule is not a constraint here.
- **`SOUND` volume is inverted** (0 loud, 15 = off) and starts a continuous
  tone; our `tone` takes a duration, so the siren sweep becomes a loop of
  short tones.
- **`SAY` (speech) has no equivalent** and I would not build one. Drop it,
  print the phrase with the font, or use a distinctive blip.
- `GMODE` -> `256 192 sdl-open` with `sdl-scale 3` for the authentic 32x24
  cell grid; `SCROLL` -> redraw at an offset; `JOYST` -> `sdl-poll`/`sdl-key`
  behind the existing `Fire? Left? Right? Up? Down?` constants; `RND` ->
  `random.fs`. `VALUE`, `defer`/`is` and `CASE` port directly.

## House rules for the port itself

- Gate the launch on `booting?` inside `on-start`, so `basicforth darkstar.fs`
  plays while `:e` rebuilds without relaunching.
- If it ever lands in `examples/`, `make run-lessons` will `include` it —
  loading must define without launching.
- Keep art in colon words (`: ball-art ... ;` then `create ball ball-art`) or
  `row,`, and `keep` for setup lines, so the file round-trips through `save`.
- Do not name the file after a shipped library; a module that shadows a
  library it requires now warns and skips rather than recursing.
