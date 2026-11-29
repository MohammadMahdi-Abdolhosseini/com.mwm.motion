# MWM Motion

Unity 6000.0 or newer. Install the package from disk by selecting its package.json.

Install com.mwm.tick 0.3.0. Components use the automatic GameTick driver at every fixed step. Assign a FixedTickDriver in the optional Tick Driver field to use a scene-local scheduler. Existing assignments continue to work. Components unregister when disabled. TargetFollower uses Unity time for its cubic resize.

## Existing games

The extracted scripts retain Deckfleet script GUIDs where available. Remove the corresponding legacy source files and their metas in the same migration that installs the package. Keep serialized fields and prefab overrides when moving existing components. Back up the game and check references before saving migrated assets.

## Verification

Compiled Editor and Windows player source configurations against Unity 6000.0.25f1 and 6000.4.11f1 assemblies. Runtime and game migration checks are pending.
