# Decisions Log - Seven Gates VR

## 2026-12-28 - Inputs

| Input | Value |
|---|---|
| Project location | D:\SEVENGATES |
| Operating system | Windows 11 |
| Unreal Engine version | **5.8** (changed 2026-12-28 from 5.5.4, see below) |
| Code editor | VS Code (editing only); Visual Studio 2022 confirmed OK as compiler |
| Target refresh rate | 72 Hz |
| Locomotion v1 | Teleport + snap turn |
| Meta developer account | Yes |

## 2026-12-28 - Engine version changed 5.5.4 -> 5.8
User asked for the version that the skills target and that Quest 3 / Meta will accept.
- Meta officially supports UE 5.8: Meta XR Interaction SDK v207 release notes list "Unreal Engine 5.8" as the supported version and "adds official support for Unreal Engine 5.8" (developers.meta.com/vr/downloads/package/meta-xr-interaction-sdk-unreal).
- Meta says UE 5.0+ works either via its Oculus-VR fork or Epic's build plus the Meta XR plugin (developers.meta.com/vr/documentation/unreal/unreal-quick-start-install-unreal-engine, updated 2026-11-17).
- UE 5.9 is out, but I found no Meta statement that it supports 5.9, so it is not chosen.
- Skill targets: ue-cpp-foundations = 5.8 (match); unreal-cpp-gameplay = 5.9 (one version off); Epic MCP plugin docs are for 5.9, 5.8 availability unconfirmed.
- No single version matches all three skills and Meta. 5.8 is the best fit.
- Meta's plugin is named MetaXR (renamed from OculusVR). .uproject now uses MetaXR; verify once the engine opens.

## 2026-12-28 - Tools
See [Build-Quest3.md](Build-Quest3.md) for versions. UE 5.5.4 is not installed.

## 2026-12-28 - Plugins (in SevenGatesVR.uproject, NOT yet verified against an installed engine)
- OpenXR: enabled.
- MetaXR (Meta XR plugin): enabled. Name taken from Meta's blog; verify it opens in 5.8.
- OculusVR: explicitly disabled (deprecated).
- Meta Haptics SDK and Meta Interaction SDK: not installed (per brief).
- Meta XR Project Setup Tool for Quest 3: NOT run yet (needs the engine).

## MCP servers
None installed. If one is added: read its source, record version and reason here, commit to git first.

## Skills and MCP (2026-12-28)
Sources read from git clones before install.

| Item | Source commit | Targets | Status |
|---|---|---|---|
| ue-cpp-foundations v2.0.0 | quodsoler/unreal-engine-skills f3742d7 | UE 5.8 | **INSTALLED** to .claude/skills (npx skills add ... --skill ue-cpp-foundations --agent claude-code; Gen Safe, Socket 0 alerts, Snyk Low). Recorded in skills-lock.json. |
| unreal-cpp-gameplay | gamedev-skills/awesome-gamedev-agent-skills 07bce98 | UE 5.9 | **INSTALLED 2026-12-28** at user request, knowing it targets 5.9 and the project is 5.8 (verify APIs against 5.8). Scan: Gen Safe, Socket 0 alerts, Snyk Low. |
| unreal-engine-skills-for-claude-code (Epic) | EpicGames/unreal-engine-skills-for-claude-code-plugin 0e27bde | Needs ModelContextProtocol + AllToolsets editor plugins (docs are 5.9, marked Experimental) | HELD: not confirmed in 5.8. Also the one allowed MCP server. Awaiting user decision. |

Git was committed before any of this ran (ca9bb3d, 0859747).

## Android toolchain (2026-12-28)
Installed NDK r25b and OpenJDK 17 per the UE 5.5 docs, before the version change. Meta says NDK 25.1.8937393 and target API 34 hold for UE 5.5 and later. Epic's 5.8 docs say Turnkey installs the SDK/NDK/JDK verified for the engine and expects a clean machine (no earlier Android Studio/SDK/env vars). Turnkey may override these manual installs. Not deleting the existing Android Studio/SDK without user approval. See Build-Quest3.md.

## Step 9 result
Not run (no engine).

## Open questions
1. **Install UE 5.8** (needs your Epic account). Meta fork (needs GitHub linked to Epic + Meta developer account) or Epic build via launcher plus Meta XR plugin?
2. Epic MCP plugin: wait until UE 5.8 is installed, then check for ModelContextProtocol + AllToolsets.
3. Android: Turnkey wants a clean machine. Keep existing Android Studio/SDK and try Turnkey -BestAvailable, or reset?
4. Meta Quest Developer Hub needs a manual install.
5. JAVA_HOME fix (see Build-Quest3.md).
6. Confirm MetaXR plugin name in 5.8.

## 2026-12-28 - Decision: UE 5.8 + Meta XR plugin v210 (user confirmed)
- User started installing UE 5.9.0, then chose 5.8 after learning Meta XR plugin v210 (2026-12-10) lists "UE version 5.8.0" as its requirement. Source: developers.meta.com/vr/downloads/package/unreal-engine-5-integration.
- Install path: Epic Games Launcher build of UE 5.8 + Meta XR plugin v210 (Meta's fork not needed for v1).
- UE 5.9 is not used for this project. It can stay installed side by side.
- Known limits on this path (Meta v210 notes): runtime changes to Fixed Foveated Rendering unsupported on 5.7+; Dynamic Resolution, Mobile Subpass Bloom, Mobile VR TAA need Meta's fork.
- Installed at user request: unreal-cpp-gameplay (5.9-targeted). Still held, per user: Epic MCP plugin until the 5.8 editor shows whether it exists.
