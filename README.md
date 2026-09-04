# Dark Star

A sliding-robot puzzle game for [BasicForth](https://github.com/bblodget/BasicForth).
Twenty-five decks, a clock on each, and two robots that only stop when they
hit something.

![Deck 3: the collector, the blocker, and the cells still to gather](images/dark-star-level3.png)

## The game

Your ship's hyperdrive has blown out. The power cells that would restore it
are scattered across the 25 decks of the ship, and the radiation they give off
is far too high for a human, so you direct two robots from a distance. Radio
contact is poor: you can send a robot in any of the four directions, but you
cannot stop it. It slides until it hits something.

- **The collector** (the orange ball) gathers every cell it passes over. Only
  a wall or the other robot stops it.
- **The blocker** (the blue robot) gathers nothing, and stops at walls, the
  collector, and cells. Park it where the collector needs something to stop
  against.
- Collect every cell on the deck to move to the next one. Time left on the
  clock becomes bonus points.
- The robots survive only so long in the radiation. When the clock runs out
  you lose a team; you have three. If a team is stuck, press R to send a new
  one and start the deck again.

## Controls

| action        | keyboard                     | gamepad     |
|---------------|------------------------------|-------------|
| move          | arrow keys, or W A S D       | d-pad       |
| switch robot  | Enter or Space               | pad-south   |
| pause         | P                            | pad-start   |
| new team      | R                            | pad-north   |
| quit          | Esc                          | pad-back    |

A gamepad is picked up whenever it is plugged in. The game speaks if the sound
device opens, and plays silently if it does not.

## Try it

With BasicForth installed and SDL3 available, clone this repo and, from its
directory:

    basicforth src/dark-star.fs
    > dark-star

## Install

To have it on the path as a command:

    ./install-package.sh

That links `src/` into `~/.basicforth/lib/dark-star`, the help page into
`~/.basicforth/docs/Packages/`, and the launcher into `~/.local/bin/dark-star`.

## Run

From a shell:

    dark-star

At the BasicForth prompt:

    require dark-star/dark-star.fs
    dark-star

`0 game` shows the story and controls first; `3 game` starts at deck 3.
`help dark-star::instructions` at the prompt once installed.

## Layout

    src/          the game; dark-star.fs is the entry, art.fs is generated
    src/voice/    the rendered speech, and how each voice was made
    bin/          the launcher script
    docs/         the help page, the story text and its provenance, TODO
    scripts/      udg2row.py generates art.fs; render-mission.py renders
                  Mission Control's lines
    images/       screenshots

## Licence

This port's own work — the BasicForth code, the endings, Mission Control's
lines, the screenshots — is under the GNU General Public License, version 2
only ([LICENSE](LICENSE)), the same as BasicForth. The level table, the story
text and the character art come from the earlier versions and carry no stated
licence of their own; [docs/history.md](docs/history.md) says which is whose.

## History

A port of Mark Wills' [TurboForth version of Dark
Star](http://turboforth.net/fun/darkstar.html) for the TI-99/4A, which
descends from a 1995 calculator game by way of a C conversion and the Jupiter
Ace. The lineage, where the text and art come from, and what is known about
their licences, is in [docs/history.md](docs/history.md).

![Deck 12: the walls spell CDK, the 1995 designer's initials](images/dark-star-level12.png)

The first 20 decks are decoded from the 1995 HP-48 library itself. Deck 12's
walls spell "CDK"; the 1997 table, and everything built on it, carried one
extra wall that filled in the D. This port puts it back the way it was drawn.
