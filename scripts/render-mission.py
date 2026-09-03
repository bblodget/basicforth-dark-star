"""Render Mission Control's two dispatches with Kokoro-82M.

Needs the kokoro and soundfile packages. Writes 24 kHz 16-bit mono WAVs into
the directory given (default: the current one); see src/voice/README.md.
"""
import sys, numpy as np, soundfile as sf
from kokoro import KPipeline

VOICE, SPEED, SR = "am_adam", 0.95, 24000
LINES = {
    "17-mission-intro.wav": "Mission Control to Dark Star. Your hyperdrive is down. Twenty-five power cells are scattered across the ship. Recover them all. Good luck.",
    "15-mission-win.wav":  "Mission Control to Dark Star. All twenty-five power cells recovered. Hyperdrive restored. Course set for home. Well done.",
    "16-mission-lost.wav": "Mission Control to Dark Star. We have lost contact with your last robot. The mission is over.",
}
out = sys.argv[1] if len(sys.argv) > 1 else "."
p = KPipeline(lang_code="a", repo_id="hexgrad/Kokoro-82M")
v = p.load_voice(VOICE)
for name, text in LINES.items():
    audio = np.concatenate([a.numpy() if hasattr(a, "numpy") else a for _, _, a in p(text, voice=v, speed=SPEED)])
    sf.write(f"{out}/{name}", (audio * 32767).astype(np.int16), SR, subtype="PCM_16")
    print(name, f"{len(audio)/SR:.1f}s")
