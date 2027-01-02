# Runway Raid – Cyan Blue Flower VFX Upgrade

## What changed

### More realistic cyan-blue flowers
- Multi-layer petals (deep blue outer → cyan mid → bright cyan/sky inner)
- Higher-resolution petal mesh with natural cupping and tip shape
- Soft cream/yellow glowing centers
- Per-flower random scale, tilt and rotation variation
- Improved materials with stronger cyan rim/shine

### Flowers all over the game
- Dense cyan flower fields along both sides of the runway
- Clusters near the big screen / back wall
- Lobby / front area coverage
- Elevated statement flowers near the barriers
- Smaller ground-cover flowers tight to the runway edge
- Vine on the apple easter egg also uses the improved flowers (more of them)

### Better motion & particles
- Reworked `Sway` component: multi-axis (yaw/pitch/roll), unique phase and speed per flower for natural movement
- New floating cyan petal particle system covering the whole runway volume (soft drifting, fading, rotating petals)

## How to build the final APK

This environment does not include the Unity Editor, so the APK must be built on your machine:

1. Open the project in **Unity 6** (version 6000.3.x recommended, matching ProjectVersion.txt).
2. Wait for package resolution / import of the glTF doll and audio.
3. Menu: **Runway Raid → Build Whole Game**
   (or just **Runway Raid → Build APK** which also rebuilds the scene).
4. For APK: switch platform to **Android** if needed, then use **Runway Raid → Build APK**.
5. The output is `RunwayRaid.apk` in the project root.

Original Unity build note (not used by the Unreal conversion): Android Build Support and OpenXR / Meta Quest packages were required by the old Unity project. This Unreal project is touchscreen-only and does not enable OpenXR.
