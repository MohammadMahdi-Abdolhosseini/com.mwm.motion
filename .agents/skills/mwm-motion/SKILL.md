---
name: mwm-motion
description: Use when adding fixed-tick waypoint movement, target following, or pupil tracking in Unity.
---

# MWM Motion

## How to use

Install the declared MWM Tick dependency. Motion components use `GameTick` by default. Assign a `FixedTickDriver` when an entire scene needs its own scheduler. Components unregister when they disable.

## Implementation

- Use `MoveAnimator` for an ordered route. Call `RefreshTargetsFromChildren` after replacing the waypoint hierarchy. Use `SetTargetIndex` and `SnapToCurrentTarget` when resetting a reused actor.
- Use `TargetFollower.SetTarget` when switching focus and call `FitRectToTarget` explicitly when a UI indicator also needs resizing. Verify target activation separately if the follower controls it.
- Use `PupilAnimator.SetLookTarget` to follow a moving focus and `ResetPupilsToStart` to reset a reused character.

## Best practices

Finalize targets and parent spaces before enabling motion. Keep route choice and focus selection in the game. Preserve serialized fields and prefab overrides when adopting components with preserved GUIDs. Remove duplicate scripts and metas together.

## Verify

Test route reset, a target switch during motion, disable and re-enable, and scene unload with the chosen scheduler.

For exact dependencies and supported versions, check the installed package's README and package.json and match them to the project's manifest and lockfile.
