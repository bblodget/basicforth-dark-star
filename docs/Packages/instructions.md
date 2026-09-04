# Dark Star

A sliding-robot puzzle game: collect every power cell on each of 25 decks,
against a clock, with a collector that gathers cells and a blocker that stops
it. Both robots slide until they hit something.

    require dark-star/dark-star.fs
    dark-star

Keyboard: arrow keys or W A S D move, Enter or Space switch robot, P pause,
R new team, Esc quit. Gamepad: d-pad, pad-south, pad-start, pad-north,
pad-back, in the same order. A gamepad is picked up whenever it is plugged in.

## dark-star ( -- )
Starts the game from the story and control pages, then deck 1.

## game ( level -- )
Starts the game at the given deck, 1 to 25, skipping the story. `0 game` is
what `dark-star` runs: the story pages first, then deck 1.
