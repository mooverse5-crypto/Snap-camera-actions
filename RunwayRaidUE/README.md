# Runway Raid — Unreal Engine 5 (Android, touchscreen)

This is the Unreal Engine conversion of the Unity `RunwayRaid_CyanFlowers.zip` source. It is a standard landscape mobile game: it does not enable OpenXR, VR, a headset, or controllers. The C++ game mode builds the runway, arena dressing, flowers, cast, round timer, raider behavior, and scoreboard at runtime. Touch movement and a tap-to-grab/throw action are provided alongside WASD/arrow keys and Space for editor testing.

The original GLB character, five signs, flag, soundtrack, source Unity gameplay and editor scripts, shader, package manifest, and feature notes are included under `SourceAssets/` and `Content/RunwayRaid/`. The Unreal runtime currently uses generated mannequin-style characters and geometry so the project can run without a pre-imported Unity scene. Import the original `SourceAssets/Models/Doll.glb` through Unreal's Interchange glTF importer to use the supplied character mesh in a follow-up art pass. The PNG and MP3 content assets are picked up by Unreal when the project is opened.

## Requirements

- Unreal Engine 5.5 with C++ support.
- Android Studio or the Android SDK/NDK components supported by Unreal 5.5. Run Unreal's **Platforms > Android > Install SDK** setup and verify Android is available in **Platforms > Android**.
- A desktop C++ toolchain supported by Unreal on your OS.

## Build and package an APK

1. Open `RunwayRaidUE.uproject` in Unreal Engine 5.5 and allow it to build the C++ module and import the assets.
2. Press **Play** to test the touchscreen layout in the editor. Use WASD/arrows to move and Space to grab/throw during the raid.
3. Configure the Android SDK from Unreal's platform setup if prompted.
4. Choose **Platforms > Android > Package Project > Android (ASTC)**. The project is configured for landscape orientation and 64-bit ARM.
5. Install the generated APK on a device and allow installation from the location you downloaded it from.

There is no Unreal Editor installation or Android toolchain in the GitHub Actions runner used for this repository, so this source project is ready for local packaging but no Unreal APK is included yet.

The `RunwayRaid.apk` currently attached to the repository's `DANGER` release is the earlier Godot touchscreen prototype. It is not built from this Unreal project.

## Source asset inventory

- `Content/RunwayRaid/Art/`: the five crowd signs and flag from the release.
- `Content/RunwayRaid/Audio/MonsterSanctuary.mp3`: supplied soundtrack.
- `SourceAssets/Models/Doll.glb`: original character source model.
- `SourceAssets/UnityScripts/`: gameplay and interaction source scripts retained for the conversion.
- `SourceAssets/UnityProject/`: original Unity package manifest and editor version for migration reference.
- `SourceAssets/README_*.md`: original flower and lobby feature notes.
