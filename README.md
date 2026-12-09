# KORG PA MIDI Studio

A clean-start Windows desktop application project for a personal Hybrid MIDI DAW + KORG Style Creator.

## Technology
- C# / .NET 8
- WPF desktop UI
- GitHub Actions Windows build
- Inno Setup EXE installer

## Current foundation (v0.1.0)
- Dark DAW-style main window and arrangement layout
- Style Mode: 8 tracks mapped to KORG track numbers 9–16
- MIDI Song Mode: 16 tracks mapped to KORG track numbers 1–16
- DAW Extended Mode: 64 internal tracks
- Per-track Mute, Solo and Record Arm controls
- New/Open/Save project using `.kpms` JSON project files
- GitHub Actions workflow to build a self-contained Windows x64 app and EXE installer

## Important status
This is the initial application foundation, not the completed DAW. Playback/recording, USB MIDI, editable Piano Roll, real STY parsing/writing, CV engine, audio recording and hardware compatibility are not implemented yet. The UI explicitly labels the playback/recording engine as not connected.

## Build through GitHub
1. Create a new GitHub repository named `KORG-PA-MIDI-STUDIO`.
2. Upload the contents of this folder to the repository root (including `.github`).
3. Open **Actions** and enable workflows if GitHub asks.
4. Run **Build KORG PA MIDI Studio** using **Run workflow**, or push a commit to `main`.
5. Download the generated installer from the workflow run's **Artifacts** section.

To publish a versioned GitHub Release, create and push a tag such as `v0.1.0`.

## Roadmap
1. Complete timeline editing and MIDI part operations.
2. Implement Piano Roll, velocity, CC, event list and undo/redo.
3. Implement MIDI device enumeration, USB MIDI input/output and playback.
4. Implement KORG Style Elements and independent CV data model.
5. Research and implement validated native KORG STY reader/writer.
6. Implement project migration, mixer/routing and compatibility profiles.
7. Add modular audio recording engine.
