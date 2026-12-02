# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.5.0] - 2026-12-02

### Added

- Neural superchargers added by other mods (such as Biotech for Gravship's floor neural supercharger) can now be assigned an owner too.

### Changed

- The mod now asks to be loaded after the RimWorld Core in the mod list.

### Fixed

- With mods that replace the assign owner window (such as Dubs Mint Menus), a neural supercharger's list of colonists to assign is now sorted alphabetically, the same as for beds.
- Colonists no longer stand frozen in place while the log fills with errors when a neural supercharger from another mod (such as Biotech for Gravship's floor neural supercharger) is set to auto-use.

## [0.4.1] - 2026-10-17

### Fixed

- Pawns of modded humanlike races (such as Humanoid Alien Races races) can now own a neural supercharger, and having one in the colony no longer breaks the assign owner window.

## [0.4.0] - 2026-10-17

### Added

- Support for RimWorld 1.7.

### Fixed

- A neural supercharger that is removed outright (for example with the dev mode destroy tool, or by another mod) no longer leaves its owner assigned to a supercharger that no longer exists.
- Loading a save in which a pawn is listed as the owner of two neural superchargers now leaves them owning only one, instead of both still listing them.

## [0.3.0] - 2025-07-15

### Added

- Rimworld 1.6 support.

## [0.2.0] - 2024-07-10

### Changed

- Overhauled the ownership mechanism to work more like the bed in vanilla.
- When the supercharger is being charged, move the ownership label aside slightly so they don't overlap.

### Fixed

- Properly handle pawn death and neural superchargers being deconstructed/destroyed.

## [0.1.0] - 2024-07-09

### Added

- First implementation of the mod.

[Unreleased]: https://github.com/ilyvion/neural-supercharger-ownership/compare/v0.5.0...HEAD
[0.5.0]: https://github.com/ilyvion/neural-supercharger-ownership/compare/v0.4.1..v0.5.0
[0.4.1]: https://github.com/ilyvion/neural-supercharger-ownership/compare/v0.4.0..v0.4.1
[0.4.0]: https://github.com/ilyvion/neural-supercharger-ownership/compare/v0.3.0..v0.4.0
[0.3.0]: https://github.com/ilyvion/neural-supercharger-ownership/releases/tag/v0.2.0...v0.3.0
[0.2.0]: https://github.com/ilyvion/neural-supercharger-ownership/releases/tag/v0.1.0...v0.2.0
[0.1.0]: https://github.com/ilyvion/neural-supercharger-ownership/releases/tag/v0.1.0
