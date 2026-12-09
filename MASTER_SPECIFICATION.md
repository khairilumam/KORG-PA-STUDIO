# KORG PA MIDI Studio — Master Specification

## Product
Windows 10/11 x64 standalone application. Primary keyboard target: KORG PA700, with compatibility profiles for PA Series models and OS versions.

## Modes and track architecture
- Style Mode: exactly 8 tracks mapped to KORG track numbers 9–16: Drum, Percussion, Bass, Acc1–Acc5.
- MIDI Song Mode: 16 tracks mapped to KORG track numbers 1–16.
- DAW Extended Mode: up to 64 internal MIDI tracks. These must not be represented as 64 simultaneous KORG keyboard tracks.

## Main workflow
Original Cubase-inspired arrangement interface: track inspector/list, bar/beat ruler, arrangement clips, playhead, transport, lower zone, Piano Roll, velocity, MIDI CC, event list and mixer.

## Style Creator
Style Elements: Intro 1–3, Variation 1–4, Fill 1–4, Break, Ending 1–3. Each element owns independent CV data (CV1–CV6 where supported), per track. Include NTT/NTR/RTR, wrap-around and chord table/recognition where validated for the target model/OS.

## File support
Native KORG STY read/write must be based on validated format handling. Never rename MIDI files to `.STY` or claim compatibility without real validation. Preserve unmodified source data where possible and report unsupported structures.

## MIDI and project
USB MIDI input/output, device selection, channel routing, MIDI clock, transport, recording, project save/load, undo/redo, import/export MIDI, track controls and routing.

## Audio (later stage)
Modular audio recording, waveform editing, WAV import/export and mixer, isolated from MIDI engine.

## Release quality
Every feature must be implemented and tested before being marked complete. Report PASS / FAIL / NOT TESTED. Hardware tests require a physical KORG keyboard. GitHub Actions builds a self-contained Windows x64 app and Inno Setup EXE installer.
