# Changelog

## Unreleased —2025-11-10

### Added
- `Stuff/Localization.cs` (stub) — minimal no-op implementation added so existing `Localization` API calls continue to compile after localization removal. The stub returns the input key unchanged.

### Changed
- `Callouts/IllegalProstitution.cs` — suspect spawn moved to the side of the road when the callout is accepted. The spawn position is offset by a perpendicular vector (default offset:2.5 meters) so the spawned ped appears on the sidewalk/roadside instead of in the middle of the street.
- `Utilities/LocalizationWrapper.cs` — localization helpers converted to no-op wrappers: `T`, `TF`, `SpeakerSubtitle`, `Dialog` now return the original strings (or formatted string). `LoadDefaultLocalization()` is a no-op. This disables runtime localization while preserving the API surface.

### Fixed
- Workspace builds successfully after removing the previous localization implementation and replacing it with the compatibility stubs/wrappers.
- Resolved compilation errors caused by removal of `Stuff/Localization.cs` by reintroducing a small stub that preserves `Translate` and `Load` methods.

### Removed / Notes
- Original JSON localization files located at `plugins/LSPDFR/JMCalloutsRemastered/localization.json` and `plugins/LSPDFR/JMCalloutsRemastered/localization_additional.json` are empty placeholders in this workspace. Automated removal attempts by the tool did not delete them; they can be safely removed manually from the repository if desired.
- Full JSON-based localization support has been disabled. All display strings now use the source strings directly.

### Configuration / Latest settings
- `Settings.Language` (string) remains present in the INI and `Settings` class but does not affect runtime translations (localization is disabled). Default: `English`.
- `Settings.EnableDebugLogging` (bool) unchanged; when enabled, additional logs will show localization load attempts and other debug info.
- Keybindings and mission flags in `Settings.cs` remain available and unchanged (examples: `EndCall`, `Dialog`, `CallBackUpUnitKey`, `MissionMessages`, `HelpMessages`, etc.).

If you want:
- the localization JSON files removed from the repo, or
- full removal of the `LocalizationWrapper` API and refactor of call sites to use plain strings,
I can implement that next.
