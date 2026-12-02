[![RimWorld 1.5](https://img.shields.io/badge/RimWorld-1.5-brightgreen.svg)](http://rimworldgame.com/) [![RimWorld 1.6](https://img.shields.io/badge/RimWorld-1.6-brightgreen.svg)](http://rimworldgame.com/) [![RimWorld 1.7](https://img.shields.io/badge/RimWorld-1.7-brightgreen.svg)](http://rimworldgame.com/) [![Build](https://github.com/ilyvion/neural-supercharger-ownership/actions/workflows/build.yml/badge.svg)](https://github.com/ilyvion/neural-supercharger-ownership/actions/workflows/build.yml)

This is a simple mod that does a single thing — allows you to assign ownership to Neural Superchargers just like you would a bed.

Once a supercharger has an owner, only that pawn will use it, and the owner's name is shown on it like on an owned bed. If they are not assigned to anyone, they function as in vanilla, i.e. anyone can use them for the purpose configured.

Pawns of modded humanlike races (such as Humanoid Alien Races races) can own superchargers too. Neural superchargers added by other mods (such as Biotech for Gravship's floor neural supercharger) can be owned as well.

Requires the Ideology DLC and [Harmony](https://steamcommunity.com/workshop/filedetails/?id=2009463077).

## Building from source

Neural Supercharger Ownership is part of a family of mods that share build tooling. To build it, check out this sibling repository alongside this one (i.e. `../rimworld-utils` relative to this repo):

- [`rimworld-utils`](https://github.com/ilyvion/rimworld-utils) — shared MSBuild props/targets and build scripts.

The test projects are only built in the Debug configuration, and additionally need [`SmashPhil-DevTools`](https://github.com/ilyvion/SmashPhil-DevTools) checked out at `../Third-Party/DevTools`.

Then build with the .NET SDK (targets `net481` for RimWorld 1.5 and 1.6, `net10.0` for RimWorld 1.7):

```sh
dotnet build --configuration Release --property RimWorldVersion=1.7 NeuralSuperchargerOwnership.sln
```

Or use `.vscode/build.sh`, which builds and copies the mod's files into your RimWorld `Mods` folder (see `.vscode/build_config.sh` for the target path).

## License

Licensed under either of

-   Apache License, Version 2.0, ([LICENSE.Apache-2.0](LICENSE.Apache-2.0) or http://www.apache.org/licenses/LICENSE-2.0)
-   MIT license ([LICENSE.MIT](LICENSE.MIT) or http://opensource.org/licenses/MIT)

at your option.

`SPDX-License-Identifier: Apache-2.0 OR MIT`

### Contribution

Unless you explicitly state otherwise, any contribution intentionally submitted
for inclusion in the work by you, as defined in the Apache-2.0 license, shall be
dual licensed as above, without any additional terms or conditions.
