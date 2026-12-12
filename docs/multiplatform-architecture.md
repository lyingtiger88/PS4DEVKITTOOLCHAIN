# Multi-Platform Development Studio — architecture

Status: proposed architecture, not implemented.
Date: 2026-12-12

## Product direction

Evolve this repository from a PS4 Unreal/OpenOrbis feasibility lab into a desktop-first, multi-platform development workbench. The application must make the graphical workflow the default. A command-line interface may remain available for automation, CI, diagnostics, and advanced users, but it must not be required for ordinary project setup or builds.

The first deliverable is a Windows/Linux desktop application. macOS can be added after the desktop workflow is stable.

## GUI technology decision

Use **Avalonia UI with C#/.NET and MVVM** for the desktop shell.

Reasons:
- One desktop UI codebase for Windows and Linux, with macOS available later.
- XAML-based declarative views and data binding.
- Familiar .NET tooling and straightforward integration with existing Python/CMake/Make tools.
- UI can be localized, including Persian right-to-left layouts.
- Keep Avalonia in the presentation layer; it must not own platform-specific build logic.

The exact Avalonia/.NET versions must be pinned in the implementation PR after a compatibility check against the supported host OS versions. Do not silently upgrade major framework versions.

## Layered architecture

1. **Presentation (Avalonia):** Dashboard, Project Manager, Platform Manager, Build Profiles, Build Center, Test Center, SDK Manager, Settings and Help.
2. **Application services:** use cases such as Create Project, Validate Environment, Configure Target, Build, Package, Deploy, Collect Logs and Generate Report.
3. **Domain/core:** project model, platform identifiers, target capabilities, build profiles, artifact metadata, evidence records and support-state rules. This layer must not reference Avalonia.
4. **Platform adapters:** one adapter per target family. Each adapter declares supported actions, required tools, SDK/license requirements, packaging/deployment capability and evidence gates.
5. **Tool runners:** controlled execution of CMake, Ninja/Make, Clang/LLD, Python tools, Unreal Build Tool and vendor tools. Capture stdout/stderr, exit code, duration and logs. Never construct shell commands from unchecked UI text.
6. **Persistence:** versioned project configuration and local machine toolchain registry. Secrets, proprietary SDK files, keys and firmware must never be copied into this public repository.

## Platform adapter contract

Each adapter should expose:
- Platform ID and display metadata.
- Supported build profiles: source audit, host build, cross-build, development deployment, release packaging.
- Prerequisite checks and human-readable explanations.
- Required SDK/tool versions and license/access state.
- Supported architectures, graphics APIs, shader formats and packaging formats, only when verified.
- Build, package, deploy, test and log collection capabilities.
- Evidence required to advance support status.

A missing vendor SDK must disable only the relevant action and explain why. It must not prevent use of unrelated targets.

## Support maturity states

Use three product-facing states:
- **Experimental:** source research or host-side compilation only; target runtime is not proven.
- **Development Ready:** target-specific development build and runtime test have passed on compatible hardware or an officially supported test environment.
- **Release Ready:** authorized SDK, licensing, signing, packaging and platform-holder release requirements are satisfied.

Store evidence per platform and per toolchain version. Never infer a higher state from a successful compile alone.

## GUI interaction rules

Every meaningful control must explain itself:
- Radio buttons: use only for mutually exclusive choices (for example Development / Test / Release profile). Selecting one option updates a nearby explanation panel describing its effects and prerequisites.
- Checkboxes: use for independent optional actions (for example clean build, generate symbols, package after build, collect diagnostics). Each checkbox has a short description and a tooltip; dangerous/destructive actions require a confirmation step.
- Platform cards: show maturity state, detected SDK status, missing prerequisites and the next actionable step.
- Build button: show a preflight summary before starting; never hide missing prerequisites in console output.
- Progress: show named stages, elapsed time, current operation, cancel behavior and expandable logs.
- Errors: translate raw tool failures into a concise explanation, likely cause, and a suggested corrective action; preserve the raw log for advanced inspection.
- Advanced command output: available under Diagnostics, not the primary workflow.
- Accessibility: keyboard navigation, visible focus, scalable text, high contrast and screen-reader labels.
- Localization: English and Persian resource files; test right-to-left layout, mixed Latin paths, code, version numbers and log panes.

## Initial screen map

- Dashboard: project recents, target readiness, toolchain health and recent builds.
- Projects: create/open/import project, select engine and source root.
- Targets: platform cards and target capability details.
- Build Setup: target selection, profile radio group, optional-action checkboxes, configuration summary.
- Build Center: stages, progress, logs, artifacts and reproducibility manifest.
- Test Center: host test, emulator/simulator where supported, hardware connection and evidence capture.
- SDK & Tools: detect, register, validate and document tool installations. Do not redistribute proprietary SDKs.
- Documentation: explain every control, requirement and support state in plain language.

## Initial technical boundaries

- Keep the current OpenOrbis feasibility work intact as the first platform adapter/proof of concept.
- Do not claim that a platform is supported because a generic compiler can emit an object file.
- Do not put Sony, Microsoft, Nintendo or Epic proprietary files in this repository.
- Do not attempt to bypass platform security, signing, access controls or licensing.
- Steam Deck is treated as a PC/Linux target with device deployment and compatibility testing, not as a closed-console SDK target.
- Unreal Engine integration is a separate capability layer. The Studio can orchestrate a build only when the required engine source, platform extension and vendor access are legitimately available.

## First implementation milestones

1. Create a solution with Core, Application, Infrastructure, Avalonia.Desktop and Tests projects.
2. Implement platform registry and support-state model with no vendor SDK dependencies.
3. Implement a read-only Dashboard and Platform Manager using static, evidence-backed metadata.
4. Implement environment detection and readable preflight reports.
5. Wrap the existing host validation and source-audit commands as safe tool-runner jobs.
6. Add Build Center with structured stages and captured logs.
7. Add project configuration and target selection.
8. Add PS4 adapter actions only as each existing feasibility gate becomes executable.
9. Add Steam Deck/Linux workflow using documented SteamOS Devkit Client integration where appropriate.
10. Add other console adapters only after their legal SDK/access and technical paths are established.

## Definition of first GUI milestone

A user can launch the desktop app on Windows or Linux, open the repository workspace, see truthful platform readiness, run the existing host validation from a button, read the explanation before running it, and inspect a clear report without opening a terminal.
