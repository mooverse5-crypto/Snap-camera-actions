# Snap Action (iOS 5 to 7, armv7)
Disappearing-photo app with local posts, inbox and friends. Photo replies are simulated.

## Bluesky
Accounts > Sign in to Bluesky, using your handle and an app password. The app password is not stored; access and refresh tokens are kept in the device Keychain. Sign-in imports up to 50 recent posts (no replies or reposts). OAuth and non-Bluesky-hosted PDS instances are not supported.

## Build
Push this folder (including `.github`) to GitHub, then run **Actions > Build IPA**. The workflow uses Ubuntu with the open-source Theos toolchain to cross-compile and package an unsigned IPA as an Actions artifact. The IPA must be signed before installation on a device.
