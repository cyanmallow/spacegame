using System;
using UnityEngine;
using UnityEngine.UIElements;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] UIDocument uiDocument;     // high Sort Order
    [SerializeField] float defaultDuration = 1f;
    [SerializeField] bool startBlack = false;

    VisualElement overlay;
    int fadeId; // which fade is the newest

    void Awake() => Instance = this;

    void OnEnable()
    {
        overlay = new VisualElement { name = "FadeOverlay" };
        overlay.style.position = Position.Absolute;
        overlay.style.left = 0; overlay.style.right = 0;
        overlay.style.top = 0; overlay.style.bottom = 0;
        overlay.style.backgroundColor = Color.black;
        overlay.style.opacity = startBlack ? 1f : 0f;
        overlay.pickingMode = startBlack ? PickingMode.Position : PickingMode.Ignore;
        uiDocument.rootVisualElement.Add(overlay);
    }

    async void Start()
    {
        if (startBlack) await FadeFromBlack();
    }

    public Awaitable FadeToBlack(float duration = -1f) => Fade(1f, duration);
    public Awaitable FadeFromBlack(float duration = -1f) => Fade(0f, duration);

    public async Awaitable FadeThrough(Action whileBlack, float duration = -1f, float holdTime = 0.3f)
    {
        await FadeToBlack(duration);
        whileBlack?.Invoke();

        float end = Time.realtimeSinceStartup + holdTime;
        while (Time.realtimeSinceStartup < end)
            await Awaitable.NextFrameAsync(destroyCancellationToken);

        await FadeFromBlack(duration);
    }

    async Awaitable Fade(float target, float duration)
    {
        int myId = ++fadeId;
        if (duration < 0f) duration = defaultDuration;

        overlay.pickingMode = PickingMode.Position; // block clicks
        float start = overlay.style.opacity.value;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            overlay.style.opacity = Mathf.Lerp(start, target, t / duration);
            await Awaitable.NextFrameAsync(destroyCancellationToken);
            if (myId != fadeId) return; // a newer fade took over
        }

        overlay.style.opacity = target;
        if (target == 0f) overlay.pickingMode = PickingMode.Ignore;
    }
}