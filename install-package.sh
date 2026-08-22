#!/bin/sh
set -eu
here=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)

mkdir -p "$HOME/.basicforth/lib" "$HOME/.basicforth/docs/Packages" "$HOME/.local/bin"

ln -sfn "$here/src"                           "$HOME/.basicforth/lib/dark-star"
ln -sfn "$here/docs/Packages/instructions.md" "$HOME/.basicforth/docs/Packages/dark-star::instructions.md"
ln -sfn "$here/bin/dark-star"                 "$HOME/.local/bin/dark-star"

case ":$PATH:" in
  *":$HOME/.local/bin:"*) ;;
  *) echo "note: $HOME/.local/bin is not on your PATH — log out and back in, or add it" ;;
esac
