# Build and Deploy: Quest 3

## Tool versions (checked 2026-12-28)

| Tool | Status / version |
|---|---|
| Unreal Engine 5.5.4 | **NOT INSTALLED** (Epic launcher not present either) |
| Git | 2.52.0.windows.1 |
| Git LFS | 3.7.1 |
| Node.js | v22.20.0 |
| Python | not installed (not needed unless an approved MCP server requires it) |
| Visual Studio 2022 | Community 17.14.36623.8, with the VC x86/x64 tools component |
| Visual Studio 2026 (18) | also installed; not used for UE 5.5 |
| Android SDK | `%LOCALAPPDATA%\Android\Sdk`; platforms android-31/34/35/36; build-tools 34.0.0, 35.0.0, 36.1.0 |
| Android NDK installed | 27.0.12077973, 28.2.13676358 |
| JDK | JAVA_HOME = C:\Program Files\Java\jdk-17 (path does not exist); `java` on PATH is C:\jdk-27 |
| adb | not on PATH (platform-tools folder exists in the SDK) |
| Meta Quest Developer Hub | not found |

## Required SDK/NDK versions for UE 5.5.4
TODO: not guessed. Read them from the installed engine (`Engine/Extras/Android` and
`Engine/Platforms/Android/Config/Android_SDK.json`) or from Epic's UE 5.5 Android setup docs,
then install exactly those. The installed NDKs (27.x, 28.x) are probably not the versions UE 5.5 expects,
and JAVA_HOME points to a missing folder.

## Developer mode, sideloading
TODO: enable developer mode in the Meta Horizon phone app (Meta developer account: yes), connect Quest 3 by USB, accept the debugging prompt, check `adb devices`.

## Signing
Keystores live outside this folder. Never commit them.

## Deploy steps
TODO

## Build log (warnings and errors)
No builds run yet.
