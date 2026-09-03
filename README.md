# Dark Star

A puzzle game for [BasicForth](https://github.com/bblodget/BasicForth): collect
every power cell on each of 25 decks, against a clock. Your robot slides until
it hits something, so a second robot gets parked as a blocker to reach cells
that are otherwise out of reach. Keyboard or gamepad; speech if the sound
device opens.

A port of Mark Wills' TurboForth version for the TI-99/4A. The lineage behind
that, and where the text and art come from, is in `docs/history.md`.

## Install

    ./install-package.sh

Links `src/` into `~/.basicforth/lib/dark-star`, the docs page into
`~/.basicforth/docs/Packages/`, and the launcher into `~/.local/bin/dark-star`.

## Run

From a shell:

    dark-star

At the BasicForth prompt:

    require dark-star/dark-star.fs
    dark-star

`help dark-star::instructions` at the prompt once installed.

## Layout

    src/          the game; dark-star.fs is the entry, art.fs is generated
    bin/          the launcher script
    docs/         the help page, the intro text and its provenance, TODO
    scripts/      udg2row.py, which generates art.fs from the TurboForth source
    tmp/          upstream sources kept for reference — ignored by git; see
                  tmp/README.md for what each is and where it came from

## Status

Playable and feature-complete, with the original's intro screens; a polish
pass is in progress (`docs/TODO.md`). Not yet published — see `docs/history.md`.
