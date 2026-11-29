using Mwm.Tick;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class MoveAnimator : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    public enum MoveType
    {
        MoveTowards = 0,
        Slerp = 1,
    }

    public bool IsActive => gameObject.activeInHierarchy;

    [Header("Targets (auto-filled from children in editor)")]
    [SerializeField] private List<Transform> targets = new List<Transform>();

    [Header("Movement")]
    public Transform moveTransform;
    [Tooltip("If true, movement will happen when Tick is called")]
    public bool canMove = false;
    [Tooltip("Units per second")]
    public float speed = 3f;
    [Tooltip("Distance at which the target is considered reached")]
    public float arrivalThreshold = 0.05f;
    [Tooltip("If true, automatically advance to the next target when this one is reached")]
    public bool autoAdvance = true;
    [Tooltip("If true, wrap target index when reaching end; otherwise stop at last")]
    public bool loop = true;
    public MoveType moveType = MoveType.MoveTowards;

    [Header("Runtime")]
    [Tooltip("Index of the active target in the list (clamped)")]
    public int targetIndex = 0;

    private void Reset()
    {
        // try to auto-fill on Reset in editor
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        RefreshTargetsFromChildren();
    }

    private void OnEnable()
    {
        registeredScheduler = tickDriver ? tickDriver.Scheduler : null;
        if (registeredScheduler != null) registeredScheduler.Register(this);
        else GameTick.Register(this, priority: TickPriority.Critical);
    }

    private void OnDisable()
    {
        if (registeredScheduler != null) registeredScheduler.Unregister(this);
        else GameTick.Unregister(this);
        registeredScheduler = null;
    }

    /// <summary>
    /// Populate targets list from direct children transforms (editor-time helper).
    /// This runs in OnValidate so the editor will update automatically when children change.
    /// </summary>
    private void OnValidate()
    {
        SetTargetIndex(targetIndex);
        // only run in editor
#if UNITY_EDITOR
        // Refresh children targets if the list is empty or if any child count differs
        RefreshTargetsFromChildren();
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    /// <summary>
    /// Clears and fills the targets list with this transform's direct children (in local order).
    /// </summary>
    public void RefreshTargetsFromChildren()
    {
        // Keep existing list order but if there are no targets, fill them from children
        // We always re-sync to avoid stale references when children are changed in editor
        targets = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            targets.Add(transform.GetChild(i));
        }

        // clamp targetIndex to valid range
        if (targets.Count == 0)
        {
            targetIndex = 0;
        }
        else
        {
            targetIndex = Mathf.Clamp(targetIndex, 0, targets.Count - 1);
        }
    }

    /// <summary>
    /// Move this GameObject toward the current target when canMove is true.
    /// Called from the shared scheduler.
    /// </summary>
    public void Tick(float deltaTime)
    {
        if (!canMove) return;
        if (targets == null || targets.Count == 0) return;
        if (targetIndex < 0 || targetIndex >= targets.Count) return;

        Transform t = targets[targetIndex];
        if (t == null) return;

        Vector3 current = moveTransform.position;
        Vector3 targetPos = t.position;
        var next = moveType switch
        {
            MoveType.MoveTowards => Vector3.MoveTowards(current, targetPos, speed * deltaTime),
            MoveType.Slerp => Vector3.Slerp(current, targetPos, speed * deltaTime),
            _ => Vector3.MoveTowards(current, targetPos, speed * deltaTime),
        };
        moveTransform.position = next;

        // Check arrival
        if (autoAdvance)
        {
            float sqrDist = (moveTransform.position - targetPos).sqrMagnitude;
            if (sqrDist <= arrivalThreshold * arrivalThreshold)
            {
                AdvanceToNextTarget();
            }
        }

    }

    /// <summary>
    /// Advance index respecting loop flag.
    /// </summary>
    public void AdvanceToNextTarget()
    {
        if (targets == null || targets.Count == 0) return;

        int next = targetIndex + 1;
        if (next >= targets.Count)
        {
            if (loop)
            {
                next = 0;
            }
            else
            {
                // Clamp to last and stop moving
                next = targets.Count - 1;
            }
        }

        targetIndex = next;
    }

    /// <summary>
    /// Set target index (safe set).
    /// </summary>
    public void SetTargetIndex(int index)
    {
        if (targets == null || targets.Count == 0)
        {
            targetIndex = 0;
            return;
        }

        targetIndex = Mathf.Clamp(index, 0, targets.Count - 1);
    }

    /// <summary>
    /// Snap this GameObject to the current target position immediately.
    /// </summary>
    [ContextMenu("Snap To Current Target")]
    public void SnapToCurrentTarget()
    {
        if (targets == null || targets.Count == 0) return;
        if (targetIndex < 0 || targetIndex >= targets.Count) return;
        var t = targets[targetIndex];
        if (t == null) return;
        moveTransform.position = t.position;
    }

#if UNITY_EDITOR
    /// <summary>
    /// Draw gizmos for targets and indices when this object is selected.
    /// </summary>
    private void OnDrawGizmos()
    {
        if (targets == null) return;

        // draw lines + spheres + labels
        for (int i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            if (t == null) continue;

            // choose color: current target highlighted
            if (i == targetIndex)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(t.position, 0.5f);
            }
            else
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(t.position, 0.5f);
            }

            // draw line from this object to first and between targets
            if (i == 0)
            {
                //Gizmos.color = Color.cyan;
                //Gizmos.DrawLine(transform.position, t.position);
            }
            else
            {
                var prev = targets[i - 1];
                if (prev != null)
                {
                    Gizmos.color = Color.blue;
                    Gizmos.DrawLine(prev.position, t.position);
                }
            }

            // draw index label
            UnityEditor.Handles.Label(t.position + Vector3.up * 0.15f, $"[{i}] {t.name}");

        }
    }
#endif

    // Optional: expose targets publicly (read-only) and helper methods
    public IReadOnlyList<Transform> Targets => targets;

}
