using Mwm.Tick;
using UnityEngine;

public class TargetFollower : MonoBehaviour, ITickable
{
    [SerializeField] private FixedTickDriver tickDriver;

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
        if (tickDriver) tickDriver.Scheduler.Register(this);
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
        if (tickDriver) tickDriver.Scheduler.Unregister(this);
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
