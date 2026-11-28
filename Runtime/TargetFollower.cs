using Mwm.Tick;
using System.Collections;
using UnityEngine;

public class TargetFollower : MonoBehaviour, ITickable
{
    [SerializeField] private FixedTickDriver tickDriver;

    public bool IsActive => gameObject.activeInHierarchy;

    public Transform target;
    public float speed = 5f;
    public bool controlTargetActivation = true;
    public bool fitRectToTarget = false;
    public Vector3 offset = Vector3.zero;
    private RectTransform rectTransform;
    private Coroutine resize;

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
        tickDriver?.Scheduler.Register(this);
        if (target == null) return;
        if (controlTargetActivation) target.gameObject.SetActive(true);
    }

    private IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();
        if (target == null) yield break;
        transform.position = target.position;
        if (fitRectToTarget) FitRectToTarget();
    }

    private void OnDisable()
    {
        if (resize != null) StopCoroutine(resize);
        resize = null;
        if (target == null) return;
        if (controlTargetActivation) target.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        tickDriver?.Scheduler.Unregister(this);
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public void FitRectToTarget()
    {
        if (!rectTransform || !target || !target.TryGetComponent<RectTransform>(out var targetRect))
            return;
        if (resize != null) StopCoroutine(resize);
        resize = StartCoroutine(Resize(targetRect.rect.size));
    }
    private IEnumerator Resize(Vector2 size)
    {
        const float duration = 0.3f;
        Vector2 initialSize = rectTransform.sizeDelta;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float remaining = 1f - elapsed / duration;
            rectTransform.sizeDelta = Vector2.LerpUnclamped(initialSize, size, 1f - remaining * remaining * remaining);
            yield return null;
        }
        rectTransform.sizeDelta = size;
        resize = null;
    }
}
