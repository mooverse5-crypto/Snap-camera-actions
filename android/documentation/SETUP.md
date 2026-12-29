# Setup before building

No Firebase project is required. Accounts are real and stored on-device in a single data box
(SharedPreferences named "sa_box"). The box can hold up to 8 billion accounts; when the
limit is reached the app returns a 203 error and removes/refuses the new account.

Optional (for Google Drive export only):
1. console.cloud.google.com: enable Google Drive API; add yourself as a test user on the consent screen.
2. Google Play Services must be present on the device for the Drive export button.

Bluesky needs no setup: use an app password.

Keep the repository private: app/debug.keystore signs your app. Use a new release key before publishing.

Accounts, posts, friends, chats and photos all stay on the device.
Requires Android 6.0+ (Google libraries dropped older versions).
