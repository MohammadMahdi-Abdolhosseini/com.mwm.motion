using Mwm.Tick;
using UnityEngine;

public class TargetFollower : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    public bool IsActive => isActiveAndEnabled;

    public Transform target;
    public float speed = 5f;
    public bool controlTargetActivation = true;
    public bool fitRectToTarget = false;
    public Vector3 offset = Vector3.zero;
    private RectTransform rectTransform;
    private uint resizeVersion;

    public void Tick(float deltaTime)
    {
        if (target == null) return;

        // Simple linear follow
        transform.position = Vector3.Lerp(transform.position, target.position + offset, speed * deltaTime);
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        registeredScheduler = tickDriver ? tickDriver.Scheduler : null;
        if (registeredScheduler != null) registeredScheduler.Register(this);
        else GameTick.Register(this, priority: TickPriority.Critical);
        if (target == null) return;
        if (controlTargetActivation) target.gameObject.SetActive(true);
    }

    private async void Start()
    {
        await Awaitable.EndOfFrameAsync();
        if (!this || !isActiveAndEnabled || !target) return;
        transform.position = target.position;
        if (fitRectToTarget) FitRectToTarget();
    }

    private void OnDisable()
    {
        resizeVersion++;
        if (registeredScheduler != null) registeredScheduler.Unregister(this);
        else GameTick.Unregister(this);
        registeredScheduler = null;
        if (target == null) return;
        if (controlTargetActivation) target.gameObject.SetActive(false);
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public async void FitRectToTarget()
    {
        if (!isActiveAndEnabled || !rectTransform || !target || !target.TryGetComponent<RectTransform>(out var targetRect))
            return;
        uint version = ++resizeVersion;
        Vector2 size = targetRect.rect.size;
        const float duration = 0.3f;
        Vector2 initialSize = rectTransform.sizeDelta;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float remaining = 1f - elapsed / duration;
            rectTransform.sizeDelta = Vector2.LerpUnclamped(initialSize, size, 1f - remaining * remaining * remaining);
            await Awaitable.NextFrameAsync();
            if (!this || version != resizeVersion || !rectTransform) return;
        }
        rectTransform.sizeDelta = size;
    }
}
