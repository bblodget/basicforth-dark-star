# Rendered speech

The 14 WAVs here are Dark Star's entire vocabulary, rendered ahead of time and
played at run time by `dark-star.fs`. They are committed rather than built,
for two reasons: piper is non-deterministic, so re-rendering the same text
gives different audio, and a copy of the game should not need a
text-to-speech engine installed in order to speak.

Regenerate them from the phrases in `../render-voice.fs`:

    basicforth ../render-voice.fs
    go

`voice-render` takes its engine from `VOICE_ENGINE_CMD`, which BasicForth's
`setup.sh` exports, so the voice comes from the environment rather than from
anything written down in the source. `play-all` plays the set back for a
listen afterwards.

## Which voice, and where its terms are

Rendered 2026-08-15 with **piper**, voice **`en_US-libritts-high`**.

- **engine** — `piper-tts`, which declares GPL-3.0-or-later in its package
  metadata (`pip show piper-tts`).
  <https://github.com/OHF-voice/piper1-gpl>
- **voice model** — the card gives the training data and what the model was
  trained *from*. This one records *"Trained from scratch on
  train-clean-360"*, so it inherits no earlier checkpoint.
  <https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/libritts/high/MODEL_CARD>
- **training data** — LibriTTS, CC BY 4.0.
  <https://www.openslr.org/60/>

This voice was chosen because its dataset and its lineage are both free of use
restrictions. That combination is worth checking rather than assuming: many
piper voices are fine-tuned from a research-only model, which a permissive
dataset line on its own will not reveal, and `download_voices` fetches a model
without its card. If you re-render with a different voice, read both lines of
that voice's card first.
