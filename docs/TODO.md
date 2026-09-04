# Dark Star — TODO

Finishing work on the BasicForth port. The game is feature-complete and
playable, with the original's intro screens; what is left is one real bug and a
pass over presentation.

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

- [x] **`Say` does not drop its sample when speech is off — DONE 2026-09-04.**
      `Say` now drops the sample on the `else` branch, so `( sample -- )` holds
      either way; the outer `Speech? IF` guards on `Joystick` and `Keyboard`,
      written to work around it, are gone. Checked: with speech off, every
      voice word in turn leaves `depth` at 0.

- [x] **`ShowMessage`'s stack comment is wrong — DONE 2026-09-04.** It now
      returns the input that dismissed it, as the comment always said, and the
      pause screen uses the value to tell Fire from Quit.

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

- [x] **Decide what Quit does — DONE 2026-09-04.** Esc leaves at once, as it
      does on the intro and ending screens: `Quitting?` ends the level loop and
      `Game` closes the window before any phrase, wipe or dispatch. Forfeiting
      is no longer what Esc means; a player who wants the dispatch can lose.

- [x] **Let Quit dismiss the pause screen — DONE 2026-09-04.** The Pause arm
      reads what dismissed the overlay; Quit sets `Quitting?` and the game
      leaves, Fire resumes as before.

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

- [x] **Banner vs status area — DROPPED 2026-09-04.** The case was Game Over
      and Pause across the middle of the board. Game Over has its own screen
      now, so the one message left is the pause line on row 22, which reads
      fine where it is; a placement flag for one message is not worth having.

- [x] **Put the controls in the status area during play — DONE 2026-09-04.**
      Row 23, the bottom line, reads `P pause   R new team   Esc quit`;
      keyboard only, since the keyboard always works and pad users have page 4.
      Along the way: "release life" became "new team" everywhere, to match
      Spare Teams, and Q is no longer a quit key — it sits beside W A S D, and
      quitting is instant now.

- [x] **Make the Game Over message its own screen — DONE 2026-09-03.** A
      dispatch from Mission Control scrolls in over the bricks after the wipe,
      spoken in a second voice, with the final score and decks cleared filled
      in. The original's "Game Over Sucker!" is its title.

- [x] **Build the win state — DONE 2026-09-03.** Same screen, the win
      dispatch: "You completed the game!", score, spare teams, and Mission
      Control's voice. Both endings are `ending`, fed a page, a number and a
      sample.

---

## Content

- [x] **The story and instruction screens — DONE 2026-09-03.** Four pages,
      each scrolling in as the last scrolls out, shown before level 1 by
      `0 game` (`dark-star` runs that); `n game` for n > 0 skips them. Fire
      pages forward; Quit on any page leaves the game, as it does in play. The
      original opened with four screens read from disk blocks 2–5, each sliding
      in from the left and dismissed by a keypress, then a fifth asking
      joystick or keyboard. The text comes verbatim from the fbForth port's
      disk image, not transcription; `docs/history.md` records the source and
      the provenance chain.

      Each page is composed off-screen with `set-surface` pointed at a
      double-width buffer and blitted at a decreasing x, so the outgoing and
      incoming pages scroll together in one call — `blit`'s source stride is
      the width passed to it.

      Not ported, deliberately: the joystick-or-keyboard question (the game
      probes instead, and `SayControls` announces the answer as the key table
      arrives, or at the start of a level when the intro is skipped), and the
      TI's hardware `SCROLL` slide (the buffer blit replaces it).

- [x] **Calm the voice down — DONE 2026-09-04.** `Completed` exits while
      `Talking?`, the guard `GoGoGo` already had, so a switch during a phrase
      says nothing rather than joining the channel's queue.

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

- [x] **`instructions` closes a window it did not open — DONE 2026-09-03.**
      `instructions` no longer opens or closes anything; `Game` owns the window
      and shows the pages inside it when asked for level 0. Whoever opens,
      closes.

- [x] **The intro draws tiles it then covers — DONE 2026-09-04.**
      `(draw-frame)` draws the four brick rows straight to the screen, so the
      pages no longer write a frame into the tile map, draw all twelve rows,
      and clear the map again afterwards.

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
