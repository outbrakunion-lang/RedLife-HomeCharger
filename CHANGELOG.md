# Changelog

## 0.3.0

- Fixed the charger at the location saved by the player in version 0.2.0.
- Removed the spawn, pickup, carry and placement controls.
- Removed the Rigidbody added for portable placement.
- No longer reads or writes the placement config.

## 0.2.0

- Removed stool cloning.
- Added pickup, carry and placement with Ctrl+Alt+H.
- Added a Rigidbody to the cloned native charger so it can settle on a surface.
- Moved the native `stand` reference to the charger's own Collider.
- Migrated the previous saved placement and retained the plugin GUID.
- Avoided the Ctrl+F10 shortcut used by another installed mod.

## 0.1.0

- Copies the native BatteryCharger and the separate CHARGER_STOOL after explicit Ctrl+F10 floor selection.
- Redirects the cloned charger's stand Collider reference to the cloned stool.
- Stores placement only in BepInEx configuration and restores it when the world loads.
- Refuses to move the charger while a battery is clipped.
- Does not modify game saves or battery charge values.
