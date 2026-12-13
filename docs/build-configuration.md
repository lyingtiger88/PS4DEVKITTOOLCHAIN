# CMake Build Configuration

## Scope

The first build-system slice introduces a UI-independent configuration model and a deterministic CMake command-plan factory. It does not execute processes yet.

## Supported configuration choices

- Generators: Ninja and Visual Studio 2022.
- Build configurations: Debug, Release, RelWithDebInfo, and MinSizeRel.
- Optional explicit C++ compiler path.
- Explicit Ninja executable path when Ninja is selected.
- Explicit CMake executable path.

## Process safety

The plan stores executable paths, argument arrays, and working directories separately. A future process runner must use ProcessStartInfo.ArgumentList and must not concatenate user input into a shell command.

## Generator behavior

Ninja is a single-configuration generator, so CMAKE_BUILD_TYPE is set during configure. Visual Studio is a multi-configuration generator, so the selected configuration is passed to cmake --build using --config.

## Known limitation

Visual Studio compiler invocation requires the appropriate Visual Studio developer environment. A future build runner must initialize or inherit that environment before invoking CMake. Merely discovering cl.exe is not sufficient.

## Next implementation step

Add build execution with bounded process lifetime, cancellation, and streamed stdout/stderr. Then expose configuration and build output in the Avalonia UI.
