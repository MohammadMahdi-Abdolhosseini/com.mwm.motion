---
name: mwm-motion
description: Use when using com.mwm.motion for tick-driven Unity waypoint movement, transform following, or pupil tracking.
---

# MWM motion

## Implementations

Install the declared Tick dependency. Assign targets on `MoveAnimator`, `PupilAnimator` or `TargetFollower` and use the default `GameTick` driver or an explicit scene `FixedTickDriver`.

## Best practices

When moving legacy scripts out of an existing game, check MonoScript GUIDs and prefab overrides. Verify active target swaps because `TargetFollower.SetTarget` currently updates the reference only.

## Verify the integration

Exercise enable/disable, a target swap and RectTransform resizing in a representative prefab.

## Use cases

Move a platform along waypoints. Track a moving target with a follower or animate a character’s pupils.

For complete setup and dependency details, read README.md and package.json from the installed package or its matching Git tag. Check the project manifest and lockfile for the revision actually in use.
