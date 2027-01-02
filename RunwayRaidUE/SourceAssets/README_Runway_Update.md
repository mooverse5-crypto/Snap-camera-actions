# Runway Raid – lobby/runway update

## Added
- Supplied `Monster Sanctuary.mp3` imported as a Unity audio asset.
- `EchoingLobbyMusic`: 3D spatial lobby playback with a light echo and hallway reverb. It starts at the beginning of a round and restarts at the next round boundary.
- World-space HUD with a **FREEZE TIME • META** button.
- Pressing the button instantly moves the local player to the runway and displays the Meta checkout-not-connected message.
- A verified Meta purchase callback can call `OnMetaPurchaseVerified()` to freeze the round clock. Cancellation can call `OnMetaPurchaseCancelled()`.

## Important integration notes
- This is a Unity prototype, not a completed Meta Quest billing integration. No real purchase is made and no payment is collected.
- Connect Meta's current In-App Purchases flow and invoke `OnMetaPurchaseVerified()` only after the platform confirms the entitlement. Do not trust a client-side button press as proof of payment.
- The supplied project does not include a network/session clock. Freeze Time currently pauses this local round clock only; a multiplayer release needs a server-authoritative shared timer and a verified entitlement policy.
- The HUD uses Unity UI. For Quest controller interaction, configure an XR-compatible UI input module and ray/poke interaction in the XR rig.
- Use the Unity Editor menu **Runway Raid → Build Whole Game** to rebuild the generated scene and add these systems.
