#!/usr/bin/env python3
"""Generate the small, royalty-free procedural crowd beds and reactions."""

import math
import random
import struct
import wave
from pathlib import Path


RATE = 22050
OUT = Path(__file__).resolve().parents[1] / "Assets"
VOWELS = {
    "a": ((760, 120, 1.0), (1250, 180, 0.65), (2600, 360, 0.22)),
    "e": ((480, 100, 0.7), (1900, 250, 1.0), (2700, 300, 0.35)),
    "o": ((500, 120, 1.0), (900, 150, 0.55), (1450, 250, 0.22)),
    "u": ((350, 100, 1.0), (800, 150, 0.45), (1500, 260, 0.18)),
}


def add_voice(buffer, start, duration, low_pitch, high_pitch, gain, vowel, rng, wrap=False):
    count = round(duration * RATE)
    start = round(start * RATE)
    attack = min(.12, duration * .22)
    release = min(.24, duration * .35)
    average_pitch = (low_pitch + high_pitch) * .5
    formants = VOWELS[vowel]
    harmonics = []
    for harmonic in range(1, min(15, int(3600 / max(average_pitch, 1))) + 1):
        frequency = harmonic * average_pitch
        weight = sum(
            amplitude * math.exp(-.5 * ((frequency - center) / width) ** 2)
            for center, width, amplitude in formants
        ) / harmonic
        if weight > .002:
            harmonics.append((harmonic, weight, rng.random() * math.tau))

    phase_offset = rng.random() * math.tau
    vibrato_phase = rng.random() * math.tau
    for i in range(count):
        t = i / RATE
        envelope = min(1, t / max(attack, .001), (duration - t) / max(release, .001))
        envelope = max(0, envelope) ** .7
        envelope *= .92 + .08 * math.sin(math.tau * 5.1 * t + vibrato_phase)
        pitch = low_pitch + (high_pitch - low_pitch) * t / max(duration, .001)
        cycles = low_pitch * t + .5 * (high_pitch - low_pitch) * t * t / max(duration, .001)
        voice = sum(
            weight * math.sin(math.tau * cycles * harmonic + phase + phase_offset)
            for harmonic, weight, phase in harmonics
        )
        index = (start + i) % len(buffer) if wrap else start + i
        if index >= len(buffer):
            break
        buffer[index] += gain * envelope * voice


def add_claps(buffer, rng, amount, start_limit, level):
    for _ in range(amount):
        start = round(rng.uniform(0, start_limit) * RATE)
        length = rng.randint(180, 850)
        amplitude = rng.uniform(.15, .65) * level
        lowpass = 0.0
        for i in range(length):
            index = start + i
            if index >= len(buffer):
                break
            noise = rng.uniform(-1, 1)
            lowpass += (noise - lowpass) * .25
            buffer[index] += amplitude * lowpass * math.exp(-i / (length * .18))


def loop_crossfade(buffer):
    fade = min(round(.22 * RATE), len(buffer) // 8)
    head = buffer[:fade]
    tail = buffer[-fade:]
    overlap = []
    for i in range(fade):
        t = i / max(1, fade - 1)
        overlap.append(tail[i] * (1 - t) + head[i] * t)
    return buffer[fade:-fade] + overlap


def write_wave(name, buffer, target_peak):
    peak = max(abs(sample) for sample in buffer) or 1
    scale = target_peak / peak
    samples = bytearray()
    for sample in buffer:
        value = max(-1, min(1, sample * scale))
        samples.extend(struct.pack("<h", round(value * 32767)))

    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / name), "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(RATE)
        output.writeframes(samples)


def ambient():
    rng = random.Random(4104)
    duration = 12.0
    buffer = [0.0] * round(duration * RATE)
    for _ in range(190):
        voice_length = rng.uniform(.35, 1.45)
        pitch = rng.uniform(85, 230)
        add_voice(buffer, rng.uniform(0, duration), voice_length, pitch,
                  pitch * rng.uniform(.9, 1.1), rng.uniform(.012, .035),
                  rng.choice(tuple(VOWELS)), rng, wrap=True)

    # A soft, filtered room tone keeps the long pauses from sounding digitally silent.
    noise = 0.0
    for i in range(len(buffer)):
        noise += (rng.uniform(-1, 1) - noise) * .035
        buffer[i] += noise * .012
    add_claps(buffer, rng, 10, duration, .035)
    buffer = loop_crossfade(buffer)
    write_wave("tournament-crowd.wav", buffer, .65)


def reaction(name, duration, voice_count, pitch_range, level, claps, seed, vowel_set):
    rng = random.Random(seed)
    buffer = [0.0] * round(duration * RATE)
    for _ in range(voice_count):
        length = rng.uniform(.45, min(1.9, duration * .78))
        start = rng.uniform(0, max(0, duration - length))
        low = rng.uniform(*pitch_range)
        high = low * rng.uniform(.68, 1.4)
        # Let most shouts crest after the first instant, like a delayed grandstand response.
        gain = level * rng.uniform(.55, 1.0)
        add_voice(buffer, start, length, low, high, gain,
                  rng.choice(vowel_set), rng)
    if claps:
        add_claps(buffer, rng, claps, duration * .94, level * .55)
    write_wave(name, buffer, .88)


def main():
    ambient()
    reaction("crowd-strike.wav", 1.7, 30, (115, 225), .11, 14, 802,
             ("o", "a", "u"))
    reaction("crowd-win.wav", 3.4, 92, (125, 280), .16, 110, 112,
             ("a", "e", "o"))
    reaction("crowd-loss.wav", 2.6, 56, (85, 185), .14, 0, 247,
             ("o", "u"))
    reaction("crowd-draw.wav", 2.8, 67, (100, 235), .15, 75, 364,
             ("a", "o", "u"))


if __name__ == "__main__":
    main()
