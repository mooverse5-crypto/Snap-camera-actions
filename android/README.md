# Snap Action Android 0.3
Port of the iOS 5-7 app. Not affiliated with Snapchat.

Accounts are real and live in a single on-device data box (capacity 8 billion).
When the limit is hit the app returns a 203 error and removes/refuses the account.
No Firebase project or API key is required.

## Build an APK
GitHub: push this folder (including hidden .github), then Actions > Build APK > download the artifact.
Android Studio: open the folder, then Build > Build APK.
Install the debug APK with `adb install app-debug.apk` or open it on the phone and allow unknown sources.
