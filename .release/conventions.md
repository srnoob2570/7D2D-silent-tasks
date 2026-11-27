# Release conventions

## Why

- `versionFile` is `SilentTasks/ModInfo.xml` because that is the version the game reads and shows.
- `githubReleases` is enabled: every tag also gets a GitHub release.
- No publish target: the mod is distributed as a ZIP asset built from `SilentTasks/`; there is no package registry.

## Gotchas

- Keep `ModInfo.xml`, the DLL and `blocked-sounds.txt` at the root of `SilentTasks/`; the game only loads DLLs from that level.
- The first release has no previous tag, so its changelog omits the full-changelog compare link.
- `gh release create --notes-from-tag` uses the annotated tag body; keep the changelog section in the tag.
- Tag creation uses `--cleanup=verbatim`; git's default cleanup strips Markdown headings (lines starting with `#`) from the tag body.
- The release asset is `dist/SilentTasks-vX.Y.Z.zip`; it contains the `SilentTasks/` folder at its root and is not committed.
- The release wizard zips the DLL that is already in `SilentTasks/`; run `scripts/build.sh` before starting a release.

## Preferences

- Releases run through `scripts/release-wizard.sh`.
- Documentation and release notes are in Spanish.
- Ask before pushing; the local release commit, tag, and branch are created first.
