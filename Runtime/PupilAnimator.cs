using Mwm.Tick;
using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PupilAnimator : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    [Serializable]
    public class Pupil
    {
        public Transform pupilTransform;          // the transform to move (localPosition is used)
        [Tooltip("Local starting position (captured on OnValidate/Start).")]
        public Vector2 startLocalPos;             // captured automatically (but editable)
        [Tooltip("Maximum offset allowed from startLocalPos on X (local units)")]
        public float rangeX = 0.05f;
        [Tooltip("Maximum offset allowed from startLocalPos on Y (local units)")]
        public float rangeY = 0.05f;
        [Tooltip("How strongly this pupil follows the target (higher = more movement)")]
        [Range(0f, 5f)]
        public float sensitivity = 1f;
        [Tooltip("Smoothing factor (larger = slower). 0 = snap.")]
        public float smoothTime = 0.06f;

        // runtime
        [NonSerialized] public Vector2 velocity;   // for smooth damping if you prefer
        [NonSerialized] public Vector2 currentLocal; // current local used for lerp
    }

    [Header("Pupils")]
    public List<Pupil> pupils = new List<Pupil>();

    [Header("Look Target")]
    [Tooltip("World-space Transform that pupils will look at. If null pupils return to start.")]
    public Transform lookTarget;

    [Header("Projection")]
    [Tooltip("Reference transform whose local plane is used to interpret 3D target into local XY. If null, uses pupils' parent transform.")]
    public Transform projectionReference;

    [Header("General settings")]
    [Tooltip("If true, pupils return to start position when no target is assigned")]
    public bool returnToCenterWhenNoTarget = true;

    [Tooltip("Global multiplier applied to computed offset (handy for tuning)")]
    public float globalSensitivity = 1f;

    [Tooltip("When true and look target is farther than threshold, all pupils use the same computed offset")]
    public bool syncOnFarTarget = false;
    [Tooltip("World distance threshold to enable sync-on-far-target")]
    public float syncDistanceThreshold = 5f;

    public bool IsActive => gameObject.activeInHierarchy;

    private void Awake()
    {
        // ensure we have starting positions set
        CaptureStartLocalPositionsIfNeeded();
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

    private void OnValidate()
    {
        // capture start positions when editing (so designers can add pupils in editor)
        CaptureStartLocalPositionsIfNeeded();
    }

    private void CaptureStartLocalPositionsIfNeeded()
    {
        // Default projection reference to this transform's parent if not set
        if (projectionReference == null && transform.parent != null) projectionReference = transform.parent;

        foreach (var p in pupils)
        {
            if (p == null) continue;
            if (p.pupilTransform == null) continue;

            // if zero, capture from transform; keep existing if the designer set a custom startLocalPos
            // We don't want to overwrite a non-default startLocalPos if designer set it manually.
            if (p.startLocalPos == Vector2.zero)
            {
                p.startLocalPos = (Vector2)p.pupilTransform.localPosition;
            }

            // initialize runtime currentLocal to actual local position (so no jumping on start)
            p.currentLocal = new Vector2(p.pupilTransform.localPosition.x, p.pupilTransform.localPosition.y);
            p.velocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Set look target at runtime.
    /// </summary>
    public void SetLookTarget(Transform t)
    {
        lookTarget = t;
    }

    /// <summary>
    /// Reset pupils to their configured start positions immediately.
    /// </summary>
    public void ResetPupilsToStart()
    {
        foreach (var p in pupils)
        {
            if (p == null || p.pupilTransform == null) continue;
            p.currentLocal = p.startLocalPos;
            p.pupilTransform.localPosition = new Vector3(p.currentLocal.x, p.currentLocal.y, p.pupilTransform.localPosition.z);
            p.velocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Core tick - called by the shared scheduler.
    /// </summary>
    public void Tick(float deltaTime)
    {
        if (pupils == null || pupils.Count == 0) return;

        var reference = projectionReference != null ? projectionReference : (transform.parent != null ? transform.parent : transform);

        bool hasTarget = lookTarget != null;
        Vector3 targetWorld = hasTarget ? lookTarget.position : Vector3.zero;

        // compute pupil center in world for optional sync checks
        Vector3 pupilsCenterWorld = Vector3.zero;
        int centerCount = 0;
        foreach (var p in pupils)
        {
            if (p == null || p.pupilTransform == null) continue;
            pupilsCenterWorld += p.pupilTransform.position;
            centerCount++;
        }
        if (centerCount > 0) pupilsCenterWorld /= centerCount;

        // compute shared offset if syncing and target is far
        bool useSharedOffset = false;
        Vector2 sharedOffset = Vector2.zero;
        if (hasTarget && syncOnFarTarget)
        {
            float dist = Vector3.Distance(pupilsCenterWorld, targetWorld);
            if (dist > syncDistanceThreshold)
            {
                useSharedOffset = true;

                // compute shared offset in reference local space
                Vector3 targetLocal3 = reference.InverseTransformPoint(targetWorld);
                Vector3 centerLocal3 = reference.InverseTransformPoint(pupilsCenterWorld);
                Vector2 deltaLocal = new Vector2(targetLocal3.x - centerLocal3.x, targetLocal3.y - centerLocal3.y);

                sharedOffset = deltaLocal * globalSensitivity;
                // note: individual pupil ranges will still clamp this per-pupil below
            }
        }

        // update each pupil (single-source-of-truth pattern)
        for (int i = 0; i < pupils.Count; i++)
        {
            var p = pupils[i];
            if (p == null || p.pupilTransform == null) continue;

            Vector2 cur = p.currentLocal;
            Vector2 desiredLocal = p.startLocalPos;

            if (hasTarget)
            {
                if (useSharedOffset)
                {
                    // apply shared offset but clamp per-pupil by its range
                    float ox = Mathf.Clamp(sharedOffset.x, -Mathf.Abs(p.rangeX), Mathf.Abs(p.rangeX));
                    float oy = Mathf.Clamp(sharedOffset.y, -Mathf.Abs(p.rangeY), Mathf.Abs(p.rangeY));
                    desiredLocal = p.startLocalPos + new Vector2(ox * p.sensitivity, oy * p.sensitivity);
                }
                else
                {
                    // per-pupil offset (original behavior)
                    Vector3 targetLocal3 = reference.InverseTransformPoint(targetWorld);
                    Vector3 pupilLocal3 = reference.InverseTransformPoint(p.pupilTransform.position);
                    Vector2 deltaLocal = new Vector2(targetLocal3.x - pupilLocal3.x, targetLocal3.y - pupilLocal3.y);

                    Vector2 offset = deltaLocal * p.sensitivity * globalSensitivity;
                    offset.x = Mathf.Clamp(offset.x, -Mathf.Abs(p.rangeX), Mathf.Abs(p.rangeX));
                    offset.y = Mathf.Clamp(offset.y, -Mathf.Abs(p.rangeY), Mathf.Abs(p.rangeY));
                    desiredLocal = p.startLocalPos + offset;
                }
            }
            else if (!returnToCenterWhenNoTarget)
            {
                desiredLocal = cur;
            }

            // smoothing (same as before)
            if (p.smoothTime <= 0f)
            {
                cur = desiredLocal;
            }
            else
            {
                float t = 1f - Mathf.Exp(-deltaTime / Mathf.Max(1e-6f, p.smoothTime));
                cur = Vector2.Lerp(cur, desiredLocal, t);
            }

            p.currentLocal = cur;
            var lp = p.pupilTransform.localPosition;
            p.pupilTransform.localPosition = new Vector3(cur.x, cur.y, lp.z);
        }
    }

    #region Gizmos (editor-friendly)

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (pupils == null) return;

        var reference = projectionReference != null ? projectionReference : (transform.parent != null ? transform.parent : transform);
        Color colRange = new Color(0.2f, 0.8f, 1f, 0.15f);
        Color colLine = new Color(0.2f, 0.8f, 1f, 0.9f);

        foreach (var p in pupils)
        {
            if (p == null || p.pupilTransform == null) continue;

            // draw box representing movement range in world space using reference transform
            Vector3 centerWorld = p.pupilTransform.parent != null ? p.pupilTransform.parent.TransformPoint(p.startLocalPos) : p.pupilTransform.TransformPoint(p.startLocalPos);

            // corners in local of parent
            Vector3 bl = new Vector3(p.startLocalPos.x - p.rangeX, p.startLocalPos.y - p.rangeY, 0f);
            Vector3 br = new Vector3(p.startLocalPos.x + p.rangeX, p.startLocalPos.y - p.rangeY, 0f);
            Vector3 tl = new Vector3(p.startLocalPos.x - p.rangeX, p.startLocalPos.y + p.rangeY, 0f);
            Vector3 tr = new Vector3(p.startLocalPos.x + p.rangeX, p.startLocalPos.y + p.rangeY, 0f);

            // transform corners to world
            Transform parentT = p.pupilTransform.parent != null ? p.pupilTransform.parent : p.pupilTransform;
            Vector3 wBL = parentT.TransformPoint(bl);
            Vector3 wBR = parentT.TransformPoint(br);
            Vector3 wTL = parentT.TransformPoint(tl);
            Vector3 wTR = parentT.TransformPoint(tr);

            // fill rectangle (cheap)
            UnityEditor.Handles.DrawSolidRectangleWithOutline(new Vector3[] { wBL, wBR, wTR, wTL }, colRange, colLine);

            // draw small cross at start pos
            Vector3 startWorld = parentT.TransformPoint(p.startLocalPos);
            UnityEditor.Handles.color = Color.yellow;
            UnityEditor.Handles.DrawSolidDisc(startWorld, Camera.current ? Camera.current.transform.forward : Vector3.back, 0.005f);
        }

        // draw line to target
        if (lookTarget != null)
        {
            UnityEditor.Handles.color = Color.magenta;
            Vector3 center = Vector3.zero;
            int count = 0;
            foreach (var p in pupils)
            {
                if (p != null && p.pupilTransform != null)
                {
                    center += p.pupilTransform.position;
                    count++;
                }
            }
            if (count > 0) center /= count;

            UnityEditor.Handles.DrawLine(center, lookTarget.position);
        }
    }
#endif

    #endregion
}
