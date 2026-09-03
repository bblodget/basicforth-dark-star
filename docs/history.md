# Dark Star — history

**Source: Mark Wills' page, <http://turboforth.net/fun/darkstar.html>**, which
lists the intro as TurboForth blocks 2-6 in 64-column dumps below the game
code.

## Lineage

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

What the archive listing shows: the 2010 Ace release has circulated freely,
with the site's permission, for fifteen years, and its credit screen names the
chain. Precedent, not a grant.

## Credits

Porting is this game's whole history — five platforms, each crediting its
predecessors.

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

---

## Endings

The two ending screens are this port's own, written in 2026 as further
dispatches from Mission Control, which also speaks a short opening line as
the first story page arrives. The TurboForth source printed "Game Over
Sucker!" or "You completed the game!" and stopped; those two lines are kept as
the titles. Mission Control speaks them in a second
voice; `src/voice/README.md` records how both voices were made.

---

## Controls

**Screen 4 is rewritten for this port's keys.**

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

## Sources

- Mark Wills' TurboForth version, page and source:
  <http://turboforth.net/fun/darkstar.html>; on video:
  <https://www.youtube.com/watch?v=zTMkOcfeNWA>
- The Jupiter Ace version: <https://www.jupiter-ace.co.uk/sw_dstar.html>,
  and the archive's permissions page:
  <https://www.jupiter-ace.co.uk/index_permissions.html>; on video, with the
  credit screen: <https://www.youtube.com/watch?v=pQUt7r5OMC8>
- The C it was compiled from, in z88dk — the generic game,
  <https://github.com/z88dk/z88dk/blob/master/examples/dstar.c>; its level
  table, <https://github.com/z88dk/z88dk/blob/master/examples/dstar.h>; and
  the Jupiter Ace build,
  <https://github.com/z88dk/z88dk/blob/master/examples/ace/dstar.c>
- Andrew Von Dollen's original, with source, on ticalc.org:
  <https://www.ticalc.org/archives/files/fileinfo/19/1989.html>
- The fbForth port, on the AtariAge fbForth thread:
  <https://forums.atariage.com/topic/210660-fbforth%E2%80%94ti-forth-with-file-based-block-io-post-1-updated-06052024/page/53/#comment-3534167>
