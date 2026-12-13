# Dark Star — history

Where the game came from, what in this port is whose, and what is known about
the licences.

## Lineage

    The Tinies                    Macintosh, 1991, Atreid Concept / Loriciels:
                                    the model, named as such by the book [1]
    Mathieu Guilmineau            STAR, HP-48 G/GX, Saturn assembly: the game
                                    and its 20 levels, published with
                                    commented source in Loïc Fieux's book
                                    "HP 48 : Faites vos jeux en assembleur"
                                    (Dunod, 1995) [2] [3]
      -> "HpDUSS"                   DsTaR, HP-48 library 1500, dated
                                    08/10/1995: STAR's code and level data
                                    wrapped in a library with an ABOUT that
                                    thanks Guilmineau; on hpcalc.org [4]
    Joe Wingbermuehle             DStar, TI-83, Z80 asm, a separate line:
                                    v1.6 of 24 May 1997 on ticalc.org, ten
                                    levels, binary, "the same game as the
                                    TI-92 Fargo version"; v2.6 (2000) has
                                    source, whose title string reads
                                    "by Joe W" [6]
      -> Andrew Von Dollen          DStar v1.0, TI-86, 10 Oct 1997, Z80 asm,
                                    source on ticalc.org: the two lines
                                    joined — 20 levels from the HP-48, 5 from
                                    the TI-83; his readme credits "Joe W."
                                    for both calculator versions [7]
      -> D Morris                   C conversion, "DStar Z88", in z88dk [8]
      -> Stefano Bodrato            z88dk build for the Jupiter Ace [8]
      -> Jupiter Ace Archive Team   title screen + key list, 2010 [9]
      -> Mark Wills                 TurboForth, TI-99/4A: the story screens
                                    and the character art [10]
      -> this port                  BasicForth

"Original TI game" on the Ace credit screen [9] means a TI *calculator*; Dark
Star reached the TI-99/4A only with Mark Wills' port.

## What is whose

**The mechanics come from STAR, which was inspired by The Tinies.** Loïc
Fieux's 1995 book, which published STAR's source, introduces it as a game in
the manner of The Tinies, the 1991 Macintosh puzzle game whose pieces likewise
move only until they meet something, and credits STAR, like the book's three
other games, to Guilmineau as its original author [^2]; a magazine article the
same month says the same [^3]. The HP-48 library's help text is in French — a
"gobeur" that stops only at a wall, a square under the same movement rules —
and ends "MERCI A MATHIEU GUILMINEAU"; who "HpDUSS" is, the library does not
say [^4]. Von Dollen's readme describes the same mechanics in English [^7].

**The first 20 levels are STAR's, decoded from the library itself.**
`DSTAR.LIB` [^4] holds 20 records of 79 nibbles: a 7-nibble header, a 16×9
wall bitmap and a 16×9 cell bitmap — the object the book calls `TABL`, a
`GROB 1 791`, and prints as four strings to type in; the printed nibbles match
the library's, and the library's code object matches the book's G/GX `STAR`
listing the same way [^2]. Levels 8, 10 and 12 each have the initials CDK
drawn into them, in walls and cells [^5]; nothing in the chain explains them.
Perhaps CDK is a level designer's initials?

**The 25-level table came down the chain from Von Dollen's 1997 port.** His
`dstar.asm` [^7], z88dk's `dstar.h` [^8] and the TurboForth file [^10] are byte
for byte the same, all beginning level 1 with ball 17, box 30, `%01010101`
×4, `%01000101`. Seventeen of its first twenty levels are identical to the
HP-48 library's, in the same order; three differ by one tile each (level 2
lost a cell, levels 9 and 12 gained a wall). The cell level 2 lost lies on
the square the ball starts from. The wall added to level 12 sits in the
middle of the D of CDK and fills it in, so that change looks like a
transcription slip. This port's table restores those three tiles: its first
20 levels are the 1995 originals, its last five are Von Dollen's copy of the
TI-83 ones. A cell on a square a piece starts from is not counted, so level 2
asks for the ten that can be reached.

**Mark Wills' TurboForth port added the story text and redrew the character
art after the Ace designs.** The Ace release's `info.txt` describes bubbles
and a box — no hyperdrive, radiation or robots — and its title screen is
credits plus a key list, so "Tile & instructions by JAAT" refers to that
screen [^9]. Of the graphics, his page says: *"I didn't have access to the
source code of the Ace version, but I copied the look and feel of the
graphics, adding a timer element and 3 lives."* [^10] `art.fs` credits him.

**This port.** The story pages are his blocks 2–4 as listed on his page [^10],
with two typos corrected. Page 4, the key table, is rewritten for this port's
keys and gamepad, and the joystick-or-keyboard screen is not ported: the game
probes. The opening hail from Mission Control and the two ending screens are
this port's own, written in 2026; the TurboForth source printed "Game Over
Sucker!" or "You completed the game!" and stopped, and those two lines are
kept as the endings' titles. `src/voice/README.md` records how both voices
were made.

## Licences

None is stated anywhere in the chain except z88dk's, which is the Clarified
Artistic License repo-wide and covers D Morris's C [^8]. The Dunod book carries
the publisher's copyright and states no licence for its listings [^2].

The Jupiter Ace archive lists its release as `Distribution Permission Allowed
| Group 1`, with `PD` in the **Cost** column. Group 1 is *"Allowed — from this
site only"*: the archive's permissions page says these are *"strictly for this
site and non-transferable (i.e. those games are not Public Domain)"*, and that
anyone hosting elsewhere must ask the copyright holders themselves [^9]. `PD`
there means free of charge.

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

As numbered in the text; GitHub lists them at the foot of the page.

[^1]: The Tinies: <https://en.wikipedia.org/wiki/The_Brainies>
[^2]: STAR's source: Loïc Fieux, *HP 48 : Faites vos jeux en assembleur*,
    Dunod, 1995, ISBN 2 10 002358 6; chapters 29 (S/SX) and 33 (G/GX). Scanned
    at <https://literature.hpcalc.org/items/1578>
[^3]: "Un jeu en assembleur sur HP-48 !", *Génération Électronique* No. 21,
    September 1995, pp. 16–17, with `TABL` printed in full:
    <https://retronik.silicium.org/DOCUMENTS/revues/generation-electronique/1995/GE21_09-1995.pdf>
[^4]: The HP-48 library, DsTaR by "HpDUSS", 1995:
    <https://www.hpcalc.org/details/912>
[^5]: An independent search that found nothing earlier than the library, and
    notes the initials "CDK" drawn into three of its levels:
    <https://www.moria.us/games/dstar/play>
[^6]: The TI-83 version, DStar by Joe Wingbermuehle; v1.6 (1997):
    <https://www.ticalc.org/archives/files/fileinfo/51/5128.html>; v2.6 (2000),
    with source: <https://www.ticalc.org/archives/files/fileinfo/108/10888.html>,
    and in his own GitHub collection of TI-83 programs, no licence file:
    <https://github.com/joewing/ti83/tree/master/dstar>
[^7]: Andrew Von Dollen's TI-86 port, with source, on ticalc.org:
    <https://www.ticalc.org/archives/files/fileinfo/19/1989.html>
[^8]: The C it was converted to, in z88dk — the generic game,
    <https://github.com/z88dk/z88dk/blob/master/examples/dstar.c>; its level
    table, <https://github.com/z88dk/z88dk/blob/master/examples/dstar.h>; and
    the Jupiter Ace build,
    <https://github.com/z88dk/z88dk/blob/master/examples/ace/dstar.c>
[^9]: The Jupiter Ace version: <https://www.jupiter-ace.co.uk/sw_dstar.html>,
    and the archive's permissions page:
    <https://www.jupiter-ace.co.uk/index_permissions.html>; on video, with the
    credit screen: <https://www.youtube.com/watch?v=pQUt7r5OMC8>
[^10]: Mark Wills' TurboForth version, page and source:
    <http://turboforth.net/fun/darkstar.html>; on video:
    <https://www.youtube.com/watch?v=zTMkOcfeNWA>
[^11]: The fbForth port, another TI-99/4A version made from the TurboForth one,
    on the AtariAge fbForth thread:
    <https://forums.atariage.com/topic/210660-fbforth%E2%80%94ti-forth-with-file-based-block-io-post-1-updated-06052024/page/53/#comment-3534167>
