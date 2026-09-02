# Intro screens — the original text, and where it comes from

**Source: Mark Wills' page, <http://turboforth.net/fun/darkstar.html>**, which
lists the intro as TurboForth blocks 2-6 in 64-column dumps below the game
code. Saved as `tmp/turboforth/darkstar.html`; the blocks are extracted to
`tmp/turboforth/intro-blocks.txt`. The text is not in
`src/darkstar-turboforth.fs` because the page's copy-paste box holds only the
game.

Two facts about the text that the blocks establish:

- **`communication`** is complete — block 3, line 8, 33 characters. The TI's
  32-column screen drops the final `n` when *displaying* it, so screenshots
  show `communicatio`. The port should carry the whole word.
- **`they hyper`** is in the source. The author's typo, not a transcription
  error.

## Lineage

Confirmed against the files in `tmp/` (see `tmp/README.md` for URLs):

    "Joe W."                      HP-48 (first 20 levels) and TI-83 (last 5)
      -> Andrew Von Dollen          DStar v1.0, TI-86 calculator, 10 Oct 1997,
                                    Z80 asm, source on ticalc.org
      -> D Morris                   C conversion, "DStar Z88", in z88dk
      -> Stefano Bodrato            z88dk build for the Jupiter Ace
      -> Jupiter Ace Archive Team   title screen + key list, 2010
      -> Mark Wills                 TurboForth, TI-99/4A; the story screens
      -> this port                  BasicForth

"Original TI game" on the Ace credit screen means a TI *calculator*; Dark Star
reached the TI-99/4A only with Mark Wills' port.

**The level data is Von Dollen's 1997 table, byte for byte** — his `dstar.asm`,
z88dk's `dstar.h` and the TurboForth file all begin level 1 with ball 17, box
30, `%01010101` ×4, `%01000101`. His readme credits the levels themselves to
Joe W.'s HP-48 and TI-83 versions.

**The story text and the character art are Mark Wills' own work.** The Ace
release's `info.txt` describes bubbles and a box — no hyperdrive, radiation or
robots — and its title screen is credits plus a key list, so "Tile &
instructions by JAAT" refers to that screen. Of the graphics, his page says:
*"I didn't have access to the source code of the Ace version, but I copied the
look and feel of the graphics, adding a timer element and 3 lives."* The UDGs
are his drawings of the Ace designs; `art.fs` credits him correctly.

So the three things this port takes from him — the story, the art, and the
code it was read from — are all his, not inherited. He is the person to ask.

## Licences

None is stated anywhere in the chain except z88dk's, which is the Clarified
Artistic License repo-wide and covers D Morris's C.

The Jupiter Ace archive lists its release as `Distribution Permission Allowed
| Group 1`, with `PD` in the **Cost** column. Group 1 is *"Allowed — from this
site only"*: the archive's permissions page says these are *"strictly for this
site and non-transferable (i.e. those games are not Public Domain)"*, and that
anyone hosting elsewhere must ask the copyright holders themselves.
<https://www.jupiter-ace.co.uk/index_permissions.html>. `PD` there means free
of charge.

Group 2 is the archive's label for *"Unknown — … We have contacted the
author(s) and have received no reply."* It describes the archive's knowledge
of a title it hosts and is not something for our README to claim.

What the archive listing shows: the 2010 Ace release has circulated freely,
with the site's permission, for fifteen years, and its credit screen names the
chain. Precedent, not a grant.

## Credits

Porting is this game's whole history — five platforms, each crediting its
predecessors. Credits in this port should list the chain, not just the link it
came from.

---

The original is 32 columns. Line breaks below are the original's, kept so the
wrapping artefacts stay visible; the port should re-wrap for its own width.

---

## 1. Welcome

              Welcome to DarkStar!

    Your ship's hyperdrive has blown
    out and the only way to restore
    power is to collect the hyper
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
    activity good radio communication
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

**The port corrects three things in the text**, and the original above is
kept verbatim as the record of what it corrected: `they hyper` -> `the hyper`,
`Your ships` -> `Your ship's`, and `communication` in full (the port re-wraps,
so the TI's 32-column cut has no reason to survive).

**Screen 4 is rewritten for this port's keys.** The TI's E/S/D/X diamond is
not in `ScanKeyboard`; this is what page 4 shows:

                Robot Control

    Keyboard:
    Arrow keys or W A S D to move
    Enter or Space      select robot
    P                   pause
    R                   release life
    Esc or Q            quit

    Gamepad:
    d-pad               to move
    pad-south           select robot
    pad-start           pause
    pad-north           release life
    pad-back            quit

**Screen 5 is obsolete.** The original asked K or J because the TI could not
tell. This port already decides for itself — `pad? if Joystick else Keyboard
then` — and says which it chose out loud. A screen asking a question the
program has already answered would be worse than none.

That leaves **four** screens, not five: three of story, one of controls.
