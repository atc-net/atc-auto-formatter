# Changelog

## [0.2.2](https://github.com/atc-net/atc-auto-formatter/compare/v0.2.1...v0.2.2) (2026-12-18)


### Upgrades

* **deps:** update Atc.XamlToolkit.XamlStyler to 5.0.0 ([07d6a11](https://github.com/atc-net/atc-auto-formatter/commit/07d6a1160d9009b61e1e53ce66996301e2421804))

## [0.2.1](https://github.com/atc-net/atc-auto-formatter/compare/v0.2.0...v0.2.1) (2026-12-09)


### Upgrades

* **deps:** stop shipping SourceLink's System.IO.Hashing with the tool ([f9d2c9a](https://github.com/atc-net/atc-auto-formatter/commit/f9d2c9a992f36d06833cfcad40ac1b2634967bf2))
* **deps:** update Atc and SourceLink, and move Microsoft.Extensions to 10.0.16 ([351acba](https://github.com/atc-net/atc-auto-formatter/commit/351acbacfe34ddd1c8546acfb4bfdb31aba5e290))
* **deps:** update Atc.Console.Spectre to the newest version ([68a9b18](https://github.com/atc-net/atc-auto-formatter/commit/68a9b18373c2cabba5e127a11e23dd47d9ff87a0))


### Bug fixes

* **cli:** exit with code 1 for every failure, as ConsoleExitStatusCodes says ([3570bdf](https://github.com/atc-net/atc-auto-formatter/commit/3570bdfab77626b8464caf6fea513c8a935d7742))
* **cli:** name the option in validation errors ([e77fa1e](https://github.com/atc-net/atc-auto-formatter/commit/e77fa1e28b2571f863501b279433e2df7c46c239))
* **cli:** print the version for -v and --version ([352457e](https://github.com/atc-net/atc-auto-formatter/commit/352457e70168c601d51b27724f0dad0c8267de21))
* **cli:** refuse options a command does not have ([7b81b3f](https://github.com/atc-net/atc-auto-formatter/commit/7b81b3ff7c3f9ed6a15152f4c80822b5e2dcc3c0))

## [0.2.0](https://github.com/atc-net/atc-auto-formatter/compare/v0.1.0...v0.2.0) (2026-12-09)


### New features

* add core formatting library ([93bcbc9](https://github.com/atc-net/atc-auto-formatter/commit/93bcbc938477bc617c4ca6fa126f28cf7706f5b8))
* **cli:** add auto-formatter CLI tool ([5600999](https://github.com/atc-net/atc-auto-formatter/commit/5600999f6f99eff7fdadd6af7d9d2c5c7721a183))
* **cli:** show the ATC startup banner and check NuGet for a newer version ([2780b64](https://github.com/atc-net/atc-auto-formatter/commit/2780b647646e3ff1d3e520d020719a3f584e690e))
* format XAML with the Atc.XamlToolkit.XamlStyler file API and add check, xaml-settings and JSON output ([a1a5bdd](https://github.com/atc-net/atc-auto-formatter/commit/a1a5bdd4f485f931d6109bc53e1ea6db8ed1d52c))
* init project ([63a12fc](https://github.com/atc-net/atc-auto-formatter/commit/63a12fca838171bbf9f19961e309ac08ca501898))
* **xaml-styling:** implement XamlStylingFormatter with ForceUtf8Bom support ([a296949](https://github.com/atc-net/atc-auto-formatter/commit/a296949f15b329bc5dd6736523a3c6749970b6e3))
