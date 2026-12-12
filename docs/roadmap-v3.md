# Multi-Platform Studio — roadmap v3

Date: 2026-12-12
Status: approved direction; implementation not yet started.

This roadmap extends the existing PS4 Unreal/OpenOrbis feasibility roadmap. It does not replace or mark complete any existing hardware-validation gate.

## Product goal

A desktop-first graphical workbench for building, testing and managing projects across Windows, Linux/Steam Deck and supported console development targets. GUI is the primary workflow. CLI commands remain an optional backend for automation and advanced diagnostics.

## Phase 0 — Architecture and access research

- [x] Inspect current repository and preserve the PS4 feasibility lab.
- [x] Define a layered architecture and GUI interaction rules.
- [x] Define evidence-based platform maturity states.
- [x] Record official console access requirements and Steam Deck workflow.
- [ ] Review and accept architecture documents with project owner.
- [ ] Pin Avalonia and .NET versions for the first implementation.

Exit criteria: architecture and support matrix reviewed; no proprietary SDK content is committed.

## Phase 1 — Desktop shell

- Create a .NET solution with Core, Application, Infrastructure, Avalonia Desktop and Tests.
- Build a cross-platform Windows/Linux shell.
- Implement Dashboard, Projects, Platform Manager, Settings and Documentation screens.
- Implement English and Persian localization, including RTL layout.
- Ensure every radio button, checkbox, status icon and disabled action has an explanation.
- Keep CLI/terminal output in an optional Diagnostics panel.

Exit criteria: app launches on Windows and Linux; screens work with mock data; accessibility and localization smoke tests pass.

## Phase 2 — Platform registry and readiness

- Define a typed platform registry and capability model.
- Show Experimental, Development Ready and Release Ready states.
- Detect host tools and user-provided SDK locations without copying proprietary SDKs.
- Generate preflight reports that explain missing prerequisites in plain language.
- Store evidence by target and toolchain version.

Exit criteria: platform cards never overstate readiness and explain exactly why an action is unavailable.

## Phase 3 — First usable targets

### Windows host / target
- Detect compiler, CMake, Ninja, .NET and Unreal installation/source.
- Run a small native sample build.
- Record artifacts and build manifest.

### Linux / Steam Deck
- Build a Linux sample.
- Add optional SteamOS Devkit Client discovery/deployment integration.
- Add Proton compatibility test guidance and result capture.
- Separate native Linux build status from Steam Deck device test status.

Exit criteria: repeatable build and a documented device test path.

## Phase 4 — PS4 adapter

Continue the existing roadmap without resetting its evidence:
1. Reproduce pinned OpenOrbis and graphics baseline.
2. Build the toolchain and graphics stack reproducibly.
3. Cross-build the capability probe.
4. Package and run on real PS4 hardware.
5. Complete the graphics/runtime test matrix.
6. Only then assess Unreal platform-layer and RHI feasibility.

Exit criteria: existing PS4 gates pass with real hardware evidence. No status is upgraded from PC-only tests.

## Phase 5 — Additional console research adapters

- PS5: maintain a research-only adapter until approved Sony developer access or a verified, lawful development route exists.
- Nintendo Switch: require registered developer account and granted Switch access before SDK integration.
- Nintendo Switch 2: monitor access availability; current portal notice says new access requests are not being accepted.
- Xbox One / Series: require licensed GDKX for console-specific build and deployment.
- Keep each target isolated so unavailable vendor access cannot block other platforms.

Exit criteria: each console adapter has an approved access path, documented SDK contract, reproducible test plan and explicit support-state evidence.

## Phase 6 — Build orchestration and packaging

- Implement target selection and multi-target build plans.
- Use radio buttons for mutually exclusive build profiles: Development, Test and Release.
- Use independent checkboxes for clean build, symbols, package, collect diagnostics and deploy after build.
- Display a human-readable explanation and prerequisite summary for every option.
- Build each target independently and preserve separate output folders.
- Add cancellation, retry, structured logs and reproducibility manifests.

Exit criteria: a single GUI action can run a multi-target plan while reporting each target's independent result.

## Phase 7 — Unreal Engine integration

- Support source-built Unreal Engine only where required by the platform.
- Detect engine version and platform extension availability.
- Request or locate platform files only through authorized vendor/Epic channels.
- Do not redistribute console SDKs, engine source or restricted platform extensions.
- Add Unreal target adapters only when the corresponding access gates are met.

Exit criteria: a small owned Unreal sample builds and runs on each target with the required permissions and hardware evidence.

## Global quality gates

- Every successful build records source revision, host OS, tool versions, selected target/profile, command result and artifact hashes.
- Every failure presents a plain-language explanation plus optional raw logs.
- No secrets, private signing keys, firmware dumps or proprietary SDK files enter Git.
- No destructive checkbox runs without confirmation.
- No target is labelled Development Ready or Release Ready without its evidence gate.
- Existing PS4 results and pinned dependency versions remain reproducible.

## Immediate next actions

1. Review the architecture and platform matrix on branch `feature/multiplatform-studio-foundation`.
2. Confirm the UI technology baseline (Avalonia/.NET) and minimum host OS versions.
3. Scaffold the desktop solution without touching the existing CMake/Python PS4 tools.
4. Implement the platform registry and mock-data Dashboard first.
5. Wire one safe, read-only host validation action into the GUI.
