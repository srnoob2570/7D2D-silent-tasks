# Commit conventions

## Why

- `CHANGELOG.md` is updated per commit under `## [Unreleased]`; there is no release tooling yet.
- The mod is client-only and patched at runtime; server XML is deliberately not part of the project.

## Gotchas

- `ModInfo.xml`, `SilencioTareas.dll` and `blocked-sounds.txt` must stay at the root of `SilencioTareas/`; the game only loads DLLs from that level.
- The default list exists twice: `blocked-sounds.txt` and the `Defaults` constant in `src/SoundFilter.cs`. Keep both in sync.
- `scripts/install.sh` refuses to replace a real directory; it only manages a symlink.
- Crafting clicks go through `Audio.Manager.PlayInsidePlayerHead`, not `Play`; patches cover both paths.

## Preferences

- Documentation is in Spanish.
- Commit messages use Conventional Commits in English.
- Ask before pushing; the repository has no remote configured.
