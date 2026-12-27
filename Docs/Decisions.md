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

## Skills
None installed yet. Planned (to be installed after reading each SKILL.md):
1. unreal-engine-skills-for-claude-code@claude-plugins-official
2. unreal-cpp-gameplay (gamedev-skills/awesome-gamedev-agent-skills)
3. ue-cpp-foundations only (quodsoler pack)

## Step 9 result
Not run (no engine).

## Open questions
1. **Install UE 5.5.4.** Epic launcher is not installed. The recommended path is Meta's Oculus-VR fork, which needs your GitHub account linked to Epic. Or use the stock Epic build. Which one?
2. **Android SDK/NDK/JDK** must be aligned to what UE 5.5.4 requires (see Build-Quest3.md).
3. **Meta Quest Developer Hub** is not installed.
4. **Plugin name check:** confirm `OculusXR` is the right Meta XR plugin name in 5.5.4.
5. **Skills install:** `/plugin install` and `npx skills add` need an interactive session or your OK. Confirm.
