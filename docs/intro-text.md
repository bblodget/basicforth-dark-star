# Intro screens — transcribed from the original

From screenshots of the TurboForth Dark Star video, 2026-08-29. The text is
**not** in `src/darkstar-turboforth.fs` — the site's copy-paste box holds only
the game, so these screens lived in another block.

The original is 32 columns. Line breaks below are the original's, kept so the
wrapping artefacts stay visible; the port should re-wrap for its own width.

---

## 1. Welcome

              Welcome to DarkStar!

    Your ships hyperdrive has blown
    out and the only way to restore
    power is to collect they hyper
    drive power cells which have
    been scattered randomly across
    the 25 levels of your ship.

    Unfortunately, the radiation
    emitted by the cells is far too
    high for humans. You cannot do
    it yourself. You must direct
    two robots in order to collect
    the cells. The first robot can
    collect the cells. The second

## 2. (continues)

    robot cannot collect any cells,
    it can only move around the deck
    and thus can only be used as a
    'blocker' unit to make cells
    accessible to the first robot.

    There's a further added problem!
    Due to the high levels of radio-
    activity good radio communicatio
    to the robots is not possible,
    restricting the control you have
    over the two robots. Movement in
    the four directions is possible,
    but it is not possible to stop
    their movement! They will only
    stop when they hit an object!

## 3. (continues)

    To complete your mission, you
    must collect all the power cells
    from all 25 decks of the ship.

    Oh yes, and the robots can only
    survive for a limited amount of
    time before succumbing to the
    effects of radiation, so be as
    fast as you can, you only have a
    limited supply of robots!

    Good luck!

    Sent via Mission Control,
    6/9/3641

## 4. Robot Control

                Robot Control

    In keyboard mode, use:

      E = Up
      S = Left
      D = Right
      X = Down

      Enter = Select robot

    In joystick mode, use Fire to
    select the robot.

    Hurry hurry hurry!

## 5. Select Control Method

          Select Control Method
    Press:

      K for Keyboard Control

      J for Joystick Control

---

## Decisions this forces

**Three transcription oddities, all in the original.** Preserve or fix:

- `collect they hyper drive power cells` — "they" for "the".
- `communicatio` — exactly 32 characters, so the `n` was lost to the screen
  width rather than wrapped. The next line starts `to the robots`.
- `Your ships hyperdrive` — no apostrophe.

The port re-wraps for its own width anyway, so the 32-column artefact has no
reason to survive. The other two are the author's, and keeping them is a
defensible faithfulness choice; that is a call, not an oversight.

**Screen 4 describes keys this port does not use.** `ScanKeyboard` takes
arrows *or* WASD, `Enter` or `Space` to select the robot, `P` to pause, `R` to
release, `Esc`/`Q` to quit. The TI's E/S/D/X diamond is not in it. Written for
this port:

      Arrow keys or W A S D to move
      Enter or Space        select robot
      P                     pause
      R                     release
      Esc or Q              quit

      On a gamepad: d-pad to move, A to select, Back to quit.

**Screen 5 is obsolete.** The original asked K or J because the TI could not
tell. This port already decides for itself — `pad? if Joystick else Keyboard
then` — and says which it chose out loud. A screen asking a question the
program has already answered would be worse than none.

That leaves **four** screens, not five: three of story, one of controls.
