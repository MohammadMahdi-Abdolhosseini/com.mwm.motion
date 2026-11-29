# com.mwm.motion

## Use in a game

Install Tick 0.3.0 as declared. Add `MoveAnimator`, `PupilAnimator`, or `TargetFollower`, then assign the target transforms and configure movement. Assign a `FixedTickDriver` when the scene owns scheduling. Check existing MonoScript GUIDs and prefab overrides before replacing legacy files with matching global type names. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Functional gaps and adoption work

`TargetFollower.SetTarget` only assigns the field. While enabled, switching targets leaves the old target's activation alone and skips activation and resize for the new target. Callers that swap targets need to manage that lifecycle or extend the component.

## Verify changes

Exercise a target swap, component disable/re-enable, and a RectTransform resize. Compare serialized targets and movement against the original prefab.
