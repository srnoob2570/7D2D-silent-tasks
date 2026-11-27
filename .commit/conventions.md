# Commit conventions

## Why

- `CHANGELOG.md` sections are generated at release time by `scripts/release-wizard.sh`; ordinary commits do not edit it.
- Release conventions live in `.release/` and are followed by the wizard.
- The mod is client-only and patched at runtime; server XML is deliberately not part of the project.

## Gotchas

- `ModInfo.xml`, `SilencioTareas.dll` and `blocked-sounds.txt` must stay at the root of `SilencioTareas/`; the game only loads DLLs from that level.
- The default list exists twice: `blocked-sounds.txt` and the `Defaults` constant in `src/SoundFilter.cs`. Keep both in sync.
- `scripts/install.sh` refuses to replace a real directory; it only manages a symlink.
- Crafting clicks go through `Audio.Manager.PlayInsidePlayerHead`, not `Play`; patches cover both paths.
- The release ZIP is `dist/SilencioTareas-vX.Y.Z.zip`; it is not committed and contains the `SilencioTareas/` folder at its root.

## Preferences

- Documentation is in Spanish.
- Commit messages use Conventional Commits in English.
- Releases run through `scripts/release-wizard.sh`.
- Ask before pushing; the repository has no remote configured yet.
