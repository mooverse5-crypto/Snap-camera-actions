# Snap Action (iOS 5 to 7, armv7)
Disappearing-photo app with local posts, inbox and friends. Photo replies are simulated.

## Bluesky
Accounts > Sign in to Bluesky, using your handle and an app password. The app password is not stored; access and refresh tokens are kept in the device Keychain. Sign-in imports up to 50 recent posts (no replies or reposts). OAuth and non-Bluesky-hosted PDS instances are not supported.

## Build
Push this folder (including `.github`) to GitHub, then run **Actions > Build IPA**. The workflow uses Ubuntu with the open-source Theos toolchain to cross-compile and package an unsigned IPA as an Actions artifact. The IPA must be signed before installation on a device.

## mooVERSE IPA
Run **Actions > Build mooVERSE IPAs** to build `mooVERSE_Xcode.zip` from a release (default tag: `DANGER`). It uploads unsigned and signed IPAs to that release. Configure the `IOS_SIGNING_CERTIFICATE_BASE64`, `IOS_SIGNING_CERTIFICATE_PASSWORD`, and `IOS_PROVISIONING_PROFILE_BASE64` repository secrets first; the profile must match the app's `com.example.mooverse` bundle ID.

## Runway Raid APK
`RunwayRaidGodot/` is the Android-ready Godot 4 conversion of the Runway Raid prototype. It keeps the supplied doll model and runway artwork, with touch controls, timed show/raid/mess rounds, raider AI, and model scoring. Run **Actions > Build Runway Raid APK** to export and download the `RunwayRaid-android-apk` artifact; no Unity license or signing secret is needed for the debug APK.

Run the gameplay smoke test locally with `godot --headless --audio-driver Dummy --path RunwayRaidGodot --script res://tests/gameplay_smoke.gd`.
