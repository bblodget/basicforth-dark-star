# Dark Star — history

**Source: Mark Wills' page, <http://turboforth.net/fun/darkstar.html>**, which
lists the intro as TurboForth blocks 2-6 in 64-column dumps below the game
code.

## Lineage

    Mathieu Guilmineau            STAR, HP-48, Saturn assembly: the game and
                                    its 20 levels, published with commented
                                    source in Loïc Fieux's book "HP 48 :
                                    Faites vos jeux en assembleur" (Dunod,
                                    1995), which credits him and says STAR
                                    takes its rules from The Tinies
      -> "HpDUSS"                   DsTaR, HP-48 library 1500, dated
                                    08/10/1995: STAR's code and level data
                                    wrapped in a library with an ABOUT that
                                    thanks Guilmineau; on hpcalc.org
    Joe Wingbermuehle             DStar, TI-83, Z80 asm: the last 5 levels;
                                    v1.6 of 24 May 1997 on ticalc.org, ten
                                    levels, binary, "the same game as the
                                    TI-92 Fargo version"; v2.6 (2000) has
                                    source, whose title string reads
                                    "by Joe W"
      -> Andrew Von Dollen          DStar v1.0, TI-86 calculator, 10 Oct 1997,
                                    Z80 asm, source on ticalc.org; his readme
                                    credits "Joe W." for both calculator
                                    versions
      -> D Morris                   C conversion, "DStar Z88", in z88dk
      -> Stefano Bodrato            z88dk build for the Jupiter Ace
      -> Jupiter Ace Archive Team   title screen + key list, 2010
      -> Mark Wills                 TurboForth, TI-99/4A; the story screens
      -> this port                  BasicForth

"Original TI game" on the Ace credit screen means a TI *calculator*; Dark Star
reached the TI-99/4A only with Mark Wills' port.

**The level data is Von Dollen's 1997 table** — his `dstar.asm`, z88dk's
`dstar.h` and the TurboForth file are byte for byte the same, all beginning
level 1 with ball 17, box 30, `%01010101` ×4, `%01000101`. His readme credits
the levels themselves to the HP-48 and TI-83 versions.

**The first 20 levels are STAR's, decoded from the library itself.**
`DSTAR.LIB` holds 20 records of 79 nibbles: a 7-nibble header, a 16×9 wall
bitmap and a 16×9 cell bitmap — the object the book calls `TABL`, a
`GROB 1 791`, and prints as four strings to type in; the printed nibbles
match the library's. The library's code object matches the book's G/GX
`STAR` listing the same way. Seventeen are identical to Von
Dollen's levels 1–20, in the same order; three differ by one tile each (level
2 has an extra cell, levels 9 and 12 each lack one wall that the 1997 table
has). Level 12's walls spell the initials CDK; the wall the 1997 table adds
sits in the middle of the D and fills it in, so that change looks like a
transcription slip. This port's table restores those three tiles, so its
first 20 levels are the 1995 originals and its last five are Von Dollen's
copy of the TI-83 ones. The library's help text is in French — a "gobeur"
that stops only at a wall, a square under the same movement rules, the rules
Von Dollen's readme repeats — and ends "MERCI A MATHIEU GUILMINEAU". Who
"HpDUSS" is, the library does not say.

**Before the HP-48: The Tinies.** The book introduces STAR as a game in the
manner of The Tinies, the 1991 Macintosh puzzle game by Atreid Concept
(published by Loriciels), whose pieces likewise move only until they meet
something. That is the earliest ancestor named by anyone in the chain.

**The story text and the character art are Mark Wills' own work.** The Ace
release's `info.txt` describes bubbles and a box — no hyperdrive, radiation or
robots — and its title screen is credits plus a key list, so "Tile &
instructions by JAAT" refers to that screen. Of the graphics, his page says:
*"I didn't have access to the source code of the Ace version, but I copied the
look and feel of the graphics, adding a timer element and 3 lives."* The UDGs
are his drawings of the Ace designs; `art.fs` credits him correctly.

This port's story pages are his blocks 2–4 as listed on his page, with two
typos corrected. Page 4, the key table, is rewritten for this port's keys and
gamepad, and the joystick-or-keyboard screen is not ported: the game probes.
The opening hail from Mission Control and the two ending screens are this
port's own, written in 2026; the TurboForth source printed "Game Over Sucker!"
or "You completed the game!" and stopped, and those two lines are kept as the
endings' titles. `src/voice/README.md` records how both voices were made.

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

This port's own work is under the GNU General Public License, version 2 only
(`LICENSE`), the same as BasicForth. That covers the BasicForth code, the
endings, Mission Control's lines and the screenshots. It does not cover the
level table, the story text or the character art, which are inherited and
carry no stated licence.

## Credits

Porting is this game's whole history, one platform after another. The book
credits Guilmineau and names The Tinies; the HP-48 library thanks
Guilmineau; from Von Dollen's 1997 port on, each version credits the ones
before it. The TI-83 version names no predecessor.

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
- STAR's source: Loïc Fieux, *HP 48 : Faites vos jeux en assembleur*,
  Dunod, 1995, ISBN 2 10 002358 6; chapters 29 (S/SX) and 33 (G/GX). Scanned
  at <https://literature.hpcalc.org/items/1578>
- The same game and credit in print a second time: "Un jeu en assembleur
  sur HP-48 !", *Génération Électronique* No. 21, September 1995, pp. 16–17,
  with `TABL` printed in full:
  <https://retronik.silicium.org/DOCUMENTS/revues/generation-electronique/1995/GE21_09-1995.pdf>
- The Tinies: <https://en.wikipedia.org/wiki/The_Brainies>
- The HP-48 library, DsTaR by "HpDUSS", 1995:
  <https://www.hpcalc.org/details/912>. An independent search that found
  nothing earlier than the library, and notes the initials "CDK" drawn into
  three of its levels: <https://www.moria.us/games/dstar/play>
- The TI-83 version, DStar by Joe Wingbermuehle; v1.6 (1997):
  <https://www.ticalc.org/archives/files/fileinfo/51/5128.html>; v2.6 (2000),
  with source: <https://www.ticalc.org/archives/files/fileinfo/108/10888.html>,
  and in his own GitHub collection of TI-83 programs, no licence file:
  <https://github.com/joewing/ti83/tree/master/dstar>
