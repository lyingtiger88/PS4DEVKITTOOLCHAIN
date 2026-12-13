# Application versioning

PS4 DevKit Studio uses Semantic Versioning with prerelease labels:

`MAJOR.MINOR.PATCH[-PRERELEASE]`

The application version is defined centrally in `src/Studio.App/Studio.App.csproj`:

- `Version`: NuGet/MSBuild package version.
- `AssemblyVersion`: .NET assembly identity version.
- `FileVersion`: Windows file version.
- `InformationalVersion`: version shown in the application UI.

Keep these values aligned when changing the application release. The assembly and file versions use the numeric `MAJOR.MINOR.PATCH.0` form; the informational version includes the prerelease label.

## Version increment rules

- **MAJOR**: incompatible changes to project, configuration, or extension contracts after 1.0.
- **MINOR**: a new backward-compatible feature or meaningful development milestone.
- **PATCH**: backward-compatible bug fixes and small corrections.
- **alpha.N**: early development builds; APIs and workflows may change.
- **beta.N**: feature-complete candidate undergoing broader validation.
- **rc.N**: release candidate; only release-blocking fixes should remain.

Before 1.0, keep MAJOR at `0`; MINOR identifies the development milestone and PATCH tracks fixes within that milestone. Increment the prerelease counter for successive alpha builds of the same numeric version.

## Initial development version

`0.1.0-alpha.1`

This identifies the first usable alpha milestone: the desktop shell, platform catalog, toolchain discovery and version probing, plus persistent custom tool search paths. It does **not** imply production readiness or verified console SDK/device support.

The version displayed by the application is read from the assembly's `AssemblyInformationalVersion` attribute, avoiding a separately hardcoded UI version.
