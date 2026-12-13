"""Synthesizes RoboFlox's effect sounds (original, generated from scratch).

Writes 16-bit mono WAV files to src/RoboFlox/Resources/Sounds.
Run:  python tools/make_sounds.py
"""
import math
import random
import struct
import wave
from pathlib import Path

RATE = 44100
OUT = Path(__file__).resolve().parent.parent / "src" / "RoboFlox" / "Resources" / "Sounds"


def tone(freq_start, freq_end, length, volume=0.5, decay=6.0, harmonics=(1.0, 0.25), attack=0.005):
    samples = []
    phase = 0.0
    n = int(length * RATE)
    for i in range(n):
        t = i / RATE
        freq = freq_start + (freq_end - freq_start) * (i / n)
        phase += 2 * math.pi * freq / RATE
        env = min(1.0, t / attack) * math.exp(-decay * t)
        value = sum(a * math.sin(phase * (k + 1)) for k, a in enumerate(harmonics))
        samples.append(value * env * volume)
    return samples


def silence(length):
    return [0.0] * int(length * RATE)


def mix(base, layer, offset):
    start = int(offset * RATE)
    end = start + len(layer)
    if end > len(base):
        base.extend([0.0] * (end - len(base)))
    for i, v in enumerate(layer):
        base[start + i] += v
    return base


def save(name, samples):
    peak = max(1e-9, max(abs(s) for s in samples))
    scale = min(1.0, 0.9 / peak)
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / name), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        # short fade-out so no file ends with a click
        fade = int(0.01 * RATE)
        for i in range(fade):
            samples[-1 - i] *= i / fade
        w.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s * scale)) * 32767)) for s in samples))
    print("wrote", name)


def note(n):
    """MIDI note number to Hz."""
    return 440.0 * 2 ** ((n - 69) / 12)


random.seed(7)

# click: a soft bubbly pop
save("pop.wav", tone(780, 1500, 0.08, volume=0.6, decay=40, harmonics=(1.0, 0.15)))

# join: bright rising arpeggio, like a little fanfare
join = silence(0.0)
for i, n in enumerate([72, 76, 79, 84, 88]):
    mix(join, tone(note(n), note(n), 0.7, volume=0.35, decay=5, harmonics=(1.0, 0.3, 0.1)), i * 0.09)
save("join.wav", join)

# rain: sparkly random high blips
rain = silence(0.0)
scale = [84, 86, 88, 91, 93, 96, 98, 100]
for i in range(18):
    n = random.choice(scale)
    mix(rain, tone(note(n), note(n) * 1.01, 0.25, volume=0.22, decay=14, harmonics=(1.0, 0.2)), i * 0.065 + random.random() * 0.03)
save("rain.wav", rain)

# combo: power-up sweep plus a ding
combo = tone(300, 1400, 0.35, volume=0.35, decay=3, harmonics=(1.0, 0.5, 0.3, 0.2))
mix(combo, tone(note(96), note(96), 0.5, volume=0.35, decay=6, harmonics=(1.0, 0.25)), 0.3)
save("combo.wav", combo)

# robo: friendly beep-boop
robo = tone(880, 900, 0.14, volume=0.4, decay=4, harmonics=(1.0, 0.0, 0.3))
robo += silence(0.04)
robo += tone(660, 520, 0.2, volume=0.4, decay=4, harmonics=(1.0, 0.0, 0.3))
save("robo.wav", robo)

# break reminder: calm two-note chime
chime = tone(note(79), note(79), 0.9, volume=0.35, decay=3, harmonics=(1.0, 0.2, 0.05))
mix(chime, tone(note(74), note(74), 1.0, volume=0.35, decay=3, harmonics=(1.0, 0.2, 0.05)), 0.35)
save("break.wav", chime)
