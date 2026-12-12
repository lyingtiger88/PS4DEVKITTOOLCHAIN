# Platform support and access matrix

Status: research snapshot, 2026-12-12. This is a planning document, not a claim that the listed targets build or run today.

## Status definitions

- **Experimental:** research, source audit, host-side tests or an unverified community toolchain.
- **Development Ready:** target-specific build and runtime behavior verified on compatible target hardware or a supported development environment.
- **Release Ready:** authorized platform SDK, required agreements, signing, packaging and platform-holder release requirements are met.

A platform must not advance status without recorded evidence: tool versions, source revisions, host OS, target model/firmware, build logs, test results and known limitations.

## Target matrix

| Target | Planned route | Access / legal gate | Initial status in this project |
|---|---|---|---|
| PlayStation 4 | OpenOrbis homebrew feasibility; official Sony route remains separate | OpenOrbis is not Sony's official SDK. Official Unreal console integration requires approved PlayStation developer access and Epic console permissions. | Experimental |
| PlayStation 5 | Research community tooling separately; official Unreal route through Sony/ Epic | Official PS5 development and Unreal platform files are access-controlled. Community tooling does not imply a supported commercial pipeline. | Experimental / research only |
| Xbox One | Public GDK for PC learning is not equivalent to Xbox console extensions | Console builds require licensed GDKX access through Microsoft's managed developer program. | Research only |
| Xbox Series X|S | GDKX adapter when licensed access is available | Xbox console extensions and confidential documentation are restricted to licensed partners. | Research only |
| Nintendo Switch | Official Nintendo developer portal and Switch access application | Registration, NDA/terms and separate Switch access process. | Research only |
| Nintendo Switch 2 | Official Nintendo developer portal | Nintendo's portal currently states that Switch 2 development-environment access requests are not being accepted; re-check before planning an implementation. | Blocked by access availability; research only |
| Steam Deck | Linux/PC build, Proton compatibility and SteamOS Devkit Client deployment/testing | No console-only SDK gate for a normal PC/Linux build; Steamworks distribution and branding remain subject to Valve terms. | First non-console target candidate |
| Windows PC | Native Windows build | Standard toolchain and engine licensing requirements. | First host/target candidate |

## Verified research notes

### Unreal Engine console access

Epic's current console-development guidance lists PS4, PS5, Xbox One, Xbox Series X|S, Nintendo Switch and Switch 2 as supported console families, but console resources are NDA-gated. Developers must first be accepted by the relevant platform holder, then request Epic console access. Console platform extension files are not included in the standard launcher editor; source-built Unreal Engine is required for console deployment. See:
- https://dev.epicgames.com/community/learning/knowledge-base/B9xk/getting-started-with-console-development-for-unreal-engine-and-epic-online-services
- https://dev.epicgames.com/documentation/en-us/unreal-engine/consoles-development-in-unreal-engine

### PlayStation

Epic's PS5 documentation requires approved PlayStation developer status and Epic permissions for private console documentation. The OpenOrbis work in this repository is a homebrew feasibility effort, not a Sony SDK or PlayStation Store publishing path:
- https://dev.epicgames.com/documentation/en-us/unreal-engine/development-for-playstation-5-in-unreal-engine

### Nintendo

Nintendo's portal requires developer registration, NDA/terms and a separate application for Switch access. The Switch 2 page currently says it is not accepting requests for access to the development environment. Re-check the portal because availability can change:
- https://developer.nintendo.com/register
- https://developer.nintendo.com/the-process
- https://developer.nintendo.com/home/developing-for-switch2

### Xbox

Microsoft's public GDK is useful for Windows game development and learning, but Xbox console targets require the licensed GDK with Xbox Extensions (GDKX). Do not label a public PC GDK build as an Xbox console build:
- https://github.com/microsoft/GDK
- https://learn.microsoft.com/en-us/gaming/game-publishing/onboarding/onboarding-join-id-at-xbox

### Steam Deck

Steam Deck is a PC running SteamOS. Valve documents the SteamOS Devkit Client for deploying builds from a development PC and debugging on the device. Proton compatibility testing is a separate path from native Linux builds:
- https://partner.steamgames.com/doc/steamhardware/loadgames
- https://store.steampowered.com/steamos/support

## Implementation order

1. Windows host application and Windows host build metadata.
2. Linux host application and Linux/Steam Deck target workflow.
3. Existing PS4 OpenOrbis feasibility adapter.
4. PS5 research adapter with explicit access and evidence gates.
5. Nintendo Switch adapter only after portal access is granted.
6. Nintendo Switch 2 adapter when access requests reopen and approved access is obtained.
7. Xbox adapters only when GDKX access is available.
8. Add more targets only when there is a concrete toolchain, test route and maintenance owner.

## Important distinction

The Studio is a workflow orchestrator, not a replacement for proprietary SDKs, platform security, vendor certification or engine platform extensions. It may show a target in the selector while clearly marking its build/deploy actions unavailable pending prerequisites.
