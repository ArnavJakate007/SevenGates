# Build and Deploy: Quest 3

## Tool versions (checked 2026-12-28)

| Tool | Status / version |
|---|---|
| Unreal Engine 5.8 | **NOT INSTALLED** (Epic launcher not present either) |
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
| Meta Quest Developer Hub | not found; no winget here and no scriptable download link. Install by hand from developers.meta.com |

## Android toolchain
Version changed to UE 5.8 on 2026-12-28. The table below came from Epic's UE 5.5 docs and Meta's page (NDK 25.1.8937393, min API 32, target API 34, valid for UE 5.5 and later). Epic's 5.8 docs say Turnkey installs the SDK/NDK/JDK versions verified for the engine. Treat the table as provisional and re-check Platforms > SDK Management > Android once the engine is installed.

| Component | Required | On this machine |
|---|---|---|
| Android Studio | Koala 2024.1.2 | newer release (2025.2, bundled JDK 21); Turnkey may want its own |
| Android SDK platform | 34 (min install 26) | android-34 present |
| Build-tools | 34.0.0 | present |
| NDK | r25b (25.1.8937393) | **installed 2026-12-28** from dl.google.com (sha1 B2E9B5AB2E1434A65FFD85780891878CF5C6FD92), alongside 27.x and 28.x |
| JDK | OpenJDK 17.0.6 | **OpenJDK 17.0.21.1 (Microsoft build) installed at D:\tools\jdk-17** (C:\Program Files\Java needs admin) |
| SDK command-line tools | needed by Turnkey | missing; Android Studio SDK Manager installs them |

JAVA_HOME still points to the missing C:\Program Files\Java\jdk-17. No environment variables were changed.
Fix: set JAVA_HOME=D:\tools\jdk-17, or set it in UE Project Settings > Platforms > Android SDK. Re-check with Platforms > Android in the editor once UE is installed.

## Developer mode, sideloading
TODO: enable developer mode in the Meta Horizon phone app (Meta developer account: yes), connect Quest 3 by USB, accept the debugging prompt, check `adb devices`.

## Signing
Keystores live outside this folder. Never commit them.

## Deploy steps
TODO

## Build log (warnings and errors)
No builds run yet.
