# Dark Star — TODO

Finishing work on the BasicForth port. The game is feature-complete and
playable; what is left is one real bug, the front end the original had and this
port never got, and a pass over presentation.

Each item carries a **Done when** line, so "is it finished" has an observable
answer rather than a judgement call.

Reference: `tmp/turboforth/darkstar-turboforth.fs` is the TurboForth original,
kept beside the port for exactly this purpose. Where the two disagree, the
original is evidence
of intent — not automatically the right answer, since some of its constraints
(blocks, 40-column TI text, no SDL events) do not apply here.

---

## Bugs

- [X] **`SayEnd` aborts the game when speech is off.** Confirmed:

      > 0 to Speech?
      > SayEnd
      stack underflow

  The `THEN` that closes `Speech? IF` is placed *before*
  `4 RND CELLS + @ EXECUTE`, so when `Speech?` is false neither phrase table is
  pushed and the `EXECUTE` runs on an empty stack. This is the original's bug
  (`tmp/turboforth/darkstar-turboforth.fs:468`) carried over verbatim.

  It is not a rare path: `+voice` sets `0 to Speech?` the moment any WAV fails
  to load, so a checkout without `voice/`, or one bad file, kills the game at
  the end of level 1 — inside the `Game` loop, so it takes the whole session
  down rather than degrading to silence.

  Done when: `0 to Speech?` followed by `SayEnd` is a silent no-op, and a run
  with `voice/` renamed away plays through a level end without aborting.

- [x] **`draw-instruct-page` reports the wrong error for page 0 — DONE
      2026-09-03**, now `page-text` with `true abort"`. Its `case`
      default arm is `abort" Invalid instruction page"`, but the selector is
      still on the stack there and `abort"` takes a *flag* — so it consumes the
      page number as its condition. Pages 5+ abort correctly only by accident
      (a non-zero page is a true flag); page 0 is false, nothing aborts, and
      `endcase`'s drop then underflows. Measured:

          0 pick-page   ->  stack underflow      \ not the message

      `true abort" ..."` fixes it: the flag is explicit and the selector is
      left for `endcase`. Verified — page 0 then reports the real message and
      valid pages are unaffected.
      Done when: an out-of-range page, including 0, reports the message.

- [x] **`draw-instructions` segfaults with no `ScreenBuffer` — DONE
      2026-09-03**: `(page-surface)` aborts with a message instead. It points
      `set-surface` at `ScreenBuffer`, which is `0 VALUE` until `on-start`
      allocates it — so `require dark-star/dark-star.fs` followed by
      `instructions` writes through a null pointer and dumps core (measured
      2026-08-29, exit 139).

      It does not bite the usual workflow because `basicforth dark-star.fs` at
      a terminal fires `on-start` through the session hook. `require` does not,
      and neither does a pipe — the same four-ways-in split that made the entry
      word need an idempotent `on-start`.
      Done when: `require` then `instructions`, in a bare pipe, either works or
      says what is missing. Guarding `draw-instructions` with the same
      `ScreenBuffer 0= if ... then` allocation makes it self-sufficient rather
      than order-dependent.

- [ ] **`Say` does not drop its sample when speech is off.**

      : Say ( sample -- )  Speech? if (say-ch) wav-play-on then ;

  With `Speech?` false the `if` is skipped and the sample stays on the stack,
  so the documented `( sample -- )` holds only when speech is on. Measured on a
  checkout with no `voice/`, calling each voice word once from a clean stack:

  | word | depth after |
  |------|-------------|
  | `SayEnd` | 0 |
  | `Completed` | +1 |
  | `GoGoGo` | +1 |
  | `Hurry` | +1 |
  | `Joystick` | 0 |
  | `Keyboard` | 0 |
  | `0 Say` | +1 |

  This is the same fault `SayEnd` had, one level down and still live: these run
  during play, not at level end. `Completed` fires on every ball/robot switch,
  `GoGoGo` at every level start, `Hurry` at the 100 mark — so on a machine
  without voices the stack grows for as long as the session lasts.

  `Joystick` and `Keyboard` come out clean only because each carries its own
  outer `Speech? IF`, written to work around this. Fixing `Say` makes those
  guards redundant rather than wrong.

      : Say ( sample -- )  Speech? if (say-ch) wav-play-on else drop then ;

  Done when: with `voice/` absent, calling every voice word in turn leaves
  `depth` at 0.

- [ ] **`ShowMessage`'s stack comment is wrong.** It says
      `( c-addr u -- n ) \ n= the input that dismissed it`, but `Dismiss?`
      consumes the `n` and `UNTIL` consumes the flag, so nothing is returned.
      No caller uses the value, so nothing is broken today — but see the pause
      and quit items below, which both want exactly that value.

      Done when: either the comment matches the code, or the value is really
      returned and a caller uses it.

---

## Controls and flow

The buttons are already wired, in both `ScanKeyboard` event arms:

| Action  | Keyboard      | Gamepad     |
|---------|---------------|-------------|
| Pause   | `p`           | `pad-start` |
| Release | `r`           | `pad-north` |
| Quit    | `esc` / `q`   | `pad-back`  |

What is left is what they *do*.

- [x] **Decide what Release costs — a life, decided 2026-09-02.** `Release?`
      sets `4 to TimeLeft`, ending the level as running out of time does: a
      lose phrase, a wipe, a life gone. The instruction screen now says so
      ("release life"). The lose phrase on release is still the out-of-time
      one; a release-specific line would be a nicety, not a fix.

      Done when: releasing a life is either acknowledged differently from a
      timeout, or the decision to leave it identical is written down here.

- [ ] **Decide what Quit does.** Today `Quit?` sets `1 to Lives 4 to TimeLeft`,
      so quitting plays a lose phrase, wipes, drops to zero lives and shows the
      Game Over message. It works, and it does leave the player at a normal
      ending rather than dumping them at the prompt — but it takes several
      seconds to honour a request to stop.

      Done when: quitting either leaves promptly or the delay is deliberate.

- [ ] **Let Quit dismiss the pause screen.** `Dismiss?` already accepts Fire or
      Quit, so `esc` closes the pause overlay — and then the game resumes,
      because `ShowMessage` throws away which one it was. Quitting from the
      pause screen is the obvious thing to try and currently does nothing.

      Done when: `esc` from the pause screen ends the game. Depends on the
      `ShowMessage` return-value item above.

- [x] **A single entry word — DONE 2026-09-02.** Starting the game had been
      `on-start` then `1 Game`, two words and a magic number. The original had
      one: `DarkStar`.

      **Word done 2026-08-29, README half outstanding.** `: dark-star on-start
      1 game ;` exists and was verified from a fresh `require`. `on-start` was
      made idempotent so the entry word can initialise unconditionally — three
      of the four ways in never fire the lifecycle hook, and the two that do
      would otherwise allocate a second screen buffer. `bin/dark-star` and
      `package.info`'s `Run:` both name it.

      The README now names it, with install and run sections; the old README,
      which described the reference file, moved to `tmp/turboforth/` with it.
      Done when: one word starts the game from a fresh `require`, and `README`
      says its name.

---

## Presentation

- [ ] **Banner vs status area — one flag, two placements.** `Banner` is
      currently a bottom-of-screen renderer (it draws at `y 22`, inside the
      info panel), centred horizontally. The idea is a placement flag so the
      same text can appear across the middle of the playfield instead.

      Worth settling while designing rather than after: a mid-screen banner
      covers the board, which is right for Game Over and wrong for a hint. So
      the flag may really be a property of the *message*, not a mode the caller
      sets — pause and game-over want the middle, a control hint wants the
      status line.

      Layout facts, so the aesthetics can be judged on paper first: the screen
      is 256×192 at `4 to sdl-scale`, the font is 8×8, so it is 32×24
      characters. The playfield is 16×9 tiles of 16px = rows 0–17. `InfoPanel`
      owns rows 18–23.

      Done when: a message can be placed in either position, and both look
      deliberate at `sdl-scale 4`.

- [ ] **Put the controls in the status area during play.** The status area
      currently shows Time, Score, Extra Lives and Level. Pause, release and
      quit are undiscoverable — nothing on screen names them.

      The constraint is space: `InfoPanel` already fills rows 18–20 across all
      32 columns, so a hint line needs either row 21 or a re-layout. Check what
      fits before deciding what to say.

      Done when: a first-time player can find pause, release and quit without
      being told.

- [ ] **Make the Game Over message its own screen.** It is currently
      `s" Game Over Sucker!" ShowMessage` over the final board, then
      `sdl-close`. The text is the original's and worth keeping.

      Done when: it reads as an ending rather than a caption.

- [ ] **Build the win state.** `Wow!` is reachable — `Game` exits its loop when
      `Level` reaches 25 with lives remaining, so the original's comment
      ("you'll never see this executed!") is a joke, not a fact. It is one line
      of text today.

      Finishing 25 levels deserves more than a caption: the score, the lives
      left, and something that plays. Worth checking whether the voice corpus
      already has a line for it — `01-you-win.wav` exists and is currently only
      one of four level-end phrases.

      Done when: completing level 25 shows an ending built for the occasion.

---

## Content

- [x] **The story and instruction screens — DONE 2026-09-03**, four pages, each
      scrolling in as the last scrolls out. The original opened with four
      screens of text read from disk blocks 2–5, each sliding in from the left
      (`SlideScreen`) and dismissed by a keypress (`AnyKey`), followed by a
      fifth screen (block 6) asking joystick or keyboard (`GetControlMode`).
      `DarkStar` chained all of it before `Game`.

      **IN PROGRESS.** Page 1 renders and slides in, with a blinking prompt;
      pages 2-4 are being written. `(frame-map)` builds a bricks-top-and-bottom
      tile map reusing the board's own tile drawing, and the page is composed
      off-screen with `set-surface` pointed at a buffer, then blitted — no
      `grab`, so no reading back the write-only window texture.

      **The text is no longer transcribed by eye.** `darkstar.dsk` — the
      fbForth port's disk image from AtariAge — holds fbForth's source in
      1024-byte plain-text blocks, so the screens came out verbatim. See
      `docs/history.md`, which also records the provenance chain: the
      instructions are the Jupiter Ace Archive Team's, 2010, and that release
      is marked Public Domain.

      Still to do: pages 3 and 4 have no text yet (`'Page3`/`'Page4` are still
      `0`, so they render as blank grey pages), and the real transition is a
      single continuous scroll — the outgoing page leaves left while the next
      arrives from the right, both on screen at once. A double-width buffer
      blitted at a decreasing x does that in one call, since `blit`'s source
      stride is the width passed to it.

      Two parts of that sequence should *not* be ported: `GetControlMode` asked
      because the TI could not tell what was plugged in, and `on-start` already
      answers it by probing (`pad? if Joystick else Keyboard then`). And
      `SlideScreen`'s left-slide was built out of the TI's hardware `SCROLL`;
      here it would be `grab`/`blit`, which `Wipe` already does — reuse that
      rather than re-deriving it.

      Done when: the story screens play before the game, dismissible, and the
      transcribed text is committed as a file rather than buried in a
      definition.

- [ ] **Calm the voice down.** Switching between ball and robot calls
      `Completed`, which speaks every time — flip back and forth quickly and
      the phrases queue up behind each other, because a channel is a sequential
      queue and each `wav-play-on` joins the line.

      `GoGoGo` already solves this exact problem one line away:

          : GoGoGo ( --)  Talking? 0= IF 12-voice say THEN ;

      So the fix is the same guard on `Completed`. Preferring "drop it" over
      "interrupt" is the right call here — a half-spoken phrase cut off mid-word
      sounds like a fault, whereas silence just sounds like the game had nothing
      to say.

      Done when: switching repeatedly during play never queues a second phrase,
      and the guard is on `Completed` rather than duplicated at its call site.

---

## Tidying

Small things noticed in passing. None of them is wrong today; each is a place
where two facts have to agree by hand, and one of them has already drifted
once.

- [x] **`height-tiles 16 * 16 -` appears three times — DONE 2026-09-03**,
      `text-band-h` and `text-band-y` from `tile-px`. — once in
      `draw-instructions`, twice in `slide-instructions`. It is the height of
      the text band, and the buffer and the blit disagreed about it once
      already (144 vs 128), which would have silently clipped any page taller
      than the blit. A constant fixes it in one place, and
      `screen-height-tiles 4 - 16 *` even explains the 4: two brick rows top
      and bottom.
      Done when: one name, used everywhere.

- [ ] **`(frame-map)` and `(frame-map-clear)` are the same loop.** They differ
      only in the tile written, and they agree by hand — the clear shipped once
      writing nothing at all, pushing 192 values onto the stack instead. A
      single tile parameter does not express "brick on four rows, empty
      elsewhere", so the shared part is a `( tile -- )` fill that `(frame-map)`
      then overlays.
      Done when: the store happens in one place, and `depth` is unchanged
      across both.

- [ ] **`instructions` closes a window it did not open.** `open-window` opens
      it, `sdl-close` at the end tears it down. Harmless while the screens run
      before `Game`, wrong the moment they are reachable from a pause key —
      it would take the game's window with it. Whoever opens should close.
      Done when: the intro can be shown mid-game without ending it.

- [ ] **The slide redraws tiles it then covers.** `slide-instructions` draws
      all twelve tile rows, then fills rows 2-9 with grey before blitting. The
      middle 128 tiles are drawn and immediately painted over, every frame.
      Costs nothing visible at 30 fps; it is just work with no effect.
      Done when: only the brick rows are drawn, or the fill is dropped because
      the blit covers everything.

---

## Before going public

- [ ] **A README that sells the game.** Today's README says what it is in two
      sentences and how to run it. Before the repo goes public it wants a
      screenshot of play, the rules in a paragraph (collect every cell, the
      pieces slide until they hit something, the second robot is the blocker,
      the clock and three lives), and the controls — the same table page 4 of
      the intro shows, keyboard and gamepad.
      Done when: someone who has never seen the game can tell from the README
      what it looks like, how it plays, and which keys to press.

---

## Parity sweep

A pass over `tmp/turboforth/darkstar-turboforth.fs` for anything the port
dropped without
deciding to. Words in the original with no counterpart here:

| Original word    | Status                                                   |
|------------------|----------------------------------------------------------|
| `DarkStar`       | missing — the front end; see Content above                |
| `SlideScreen`    | missing — story screens                                   |
| `AnyKey`         | missing — story screens                                   |
| `GetControlMode` | deliberately dropped — `on-start` probes instead          |
| `BrickRows`      | missing — decorative brick border on the title screens    |
| `Debounce`       | not needed — SDL delivers keydown events, not key state   |
| `Delay`          | not needed — `sdl-fps` paces the frame                    |
| `Tick`           | check — `Bonus` has a commented-out `\ Tick` where the    |
|                  | original made a sound per bonus step                      |
| UDG / `DrawIt`   | replaced — `art.fs` and `set-pos`/`Pos2Pixel`             |

Done when: every row above is either implemented or has a written reason, and
this table is deleted.

---

## Notes

- **Nothing in the BasicForth suites covers this game.** It lives outside the
  repo, so a rename in `sound.fs` or `pad.fs` has broken it twice with every
  suite green. Smoke-test after pulling BasicForth:

      cd ~/Dev/BasicForth-3 && . ./setup.sh
      cd ~/Dev/dark-star
      printf 'require dark-star.fs\non-start\n1 Game\n' | \
        SDL_VIDEODRIVER=dummy SDL_AUDIODRIVER=dummy basicforth

- **`grab` needs a live frame**, or it silently captures nothing — which is why
  `Wipe` grabs between `frame-begin` and `frame-end`. Any new screen effect
  that captures the display needs the same.

- **The open borders are not a bug.** No escape-capable cell is reachable;
  proven by breadth-first search over the level data.

- **The game loop ignores SIGTERM.** `timeout` needs `-k` to end a headless
  run. Harmless while playing, annoying for any automated run.
