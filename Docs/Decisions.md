# Decisions Log - Seven Gates VR

## 2026-12-28 - Inputs

| Input | Value |
|---|---|
| Project location | D:\SEVENGATES |
| Operating system | Windows 11 |
| Unreal Engine version | 5.5.4 (supplied by user after first stop) |
| Code editor | VS Code (editing only); Visual Studio 2022 confirmed OK as compiler |
| Target refresh rate | 72 Hz |
| Locomotion v1 | Teleport + snap turn |
| Meta developer account | Yes |

## 2026-12-28 - Tools
See [Build-Quest3.md](Build-Quest3.md) for versions. UE 5.5.4 is not installed.

## 2026-12-28 - Plugins (in SevenGatesVR.uproject, NOT yet verified against an installed engine)
- OpenXR: enabled.
- OculusXR (Meta XR plugin): enabled. The plugin name for UE 5.5 is from memory; verify it opens.
- OculusVR: explicitly disabled (deprecated).
- Meta Haptics SDK and Meta Interaction SDK: not installed (per brief).
- Meta XR Project Setup Tool for Quest 3: NOT run yet (needs the engine).

## MCP servers
None installed. If one is added: read its source, record version and reason here, commit to git first.

## Skills and MCP (2026-12-28) - HELD, version mismatch with UE 5.5.4
The brief says to confirm each matches the UE version. Sources were read from git clones; none installed:

| Item | Source commit | Targets | Verdict |
|---|---|---|---|
| unreal-engine-skills-for-claude-code (Epic) | EpicGames/unreal-engine-skills-for-claude-code-plugin 0e27bde | Needs editor plugins ModelContextProtocol + AllToolsets, drives the editor over MCP | Probably absent in 5.5.4. This is also the one allowed MCP server. Not installed. |
| unreal-cpp-gameplay | gamedev-skills/awesome-gamedev-agent-skills 07bce98 | UE 5.9 | Mismatch. Not installed. |
| ue-cpp-foundations v2.0.0 | quodsoler/unreal-engine-skills f3742d7 | UE 5.8 | Mismatch (deprecation notes cover 5.6-5.8). Not installed. |

Waiting on user: install anyway (core C++ guidance mostly applies, but APIs may differ) or skip.

## Android toolchain (2026-12-28)
Installed NDK r25b and OpenJDK 17 per Epic docs for UE 5.5. See Build-Quest3.md.

## Step 9 result
Not run (no engine).

## Open questions
1. **Install UE 5.5.4** (Meta Oculus-VR fork needs GitHub linked to Epic, or stock Epic build via launcher).
2. **Skills/MCP version mismatch**: all three target UE 5.8-5.9. Install anyway or skip?
3. **Meta Quest Developer Hub** needs a manual install.
4. **JAVA_HOME** fix (see Build-Quest3.md).
5. **Android Studio** is newer than Epic's Koala; let Turnkey decide after the engine is installed.
6. **Plugin name check:** confirm OculusXR is right for 5.5.4.
