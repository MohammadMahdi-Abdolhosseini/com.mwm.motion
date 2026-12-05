# MWM Motion

Unity 6000.0 or newer. Install the package from disk by selecting its package.json.

Install com.mwm.tick 0.3.0. Components use the automatic GameTick driver at every fixed step. Assign a FixedTickDriver in the optional Tick Driver field to use a scene-local scheduler. Existing assignments continue to work. Components unregister when disabled. TargetFollower uses Unity time for its cubic resize.

## Migration notes

The package preserves script GUIDs where available. When replacing existing components, remove duplicate source files and their metas in the same migration. Keep serialized fields and prefab overrides when moving components. Back up the project and check references before saving migrated assets.

## Verification

Compiled Editor and Windows player source configurations against Unity 6000.0.25f1 and 6000.4.11f1 assemblies. Runtime and game migration checks are pending.

## Adoption guide

When resetting reused motion views, rebind the route or target before enabling them. Use `RefreshTargetsFromChildren` to rescan waypoint children and `FitRectToTarget` when a following UI element also needs resizing.

See the [package skill](.agents/skills/mwm-motion/SKILL.md) for implementation, migration, and verification guidance.
