using UnityEngine;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private ZoomCanvas paintingView;
    [SerializeField] private TTS narration;

    private bool hasSelection;
    private bool waitingForTitle;

    [SerializeField] private Save settings;

    private void Awake()
    {
        if (paintingView == null) paintingView = FindFirstObjectByType<ZoomCanvas>(FindObjectsInactive.Include);
        if (narration == null) narration = FindFirstObjectByType<TTS>();
    }

    private void OnEnable()
    {
        if (paintingView == null) return;
        paintingView.PaintingSelected += SelectPainting;
        paintingView.PaintingDismissed += StopPainting;
    }

    private void OnDisable()
    {
        if (paintingView != null)
        {
            paintingView.PaintingSelected -= SelectPainting;
            paintingView.PaintingDismissed -= StopPainting;
        }
        StopPainting();
    }

    private void Start()
    {
        if (settings == null) settings = FindFirstObjectByType<Save>();
        if (settings == null) return;
        SetPaintingVolume(settings.MusicLevel);
        settings.MusicLevelChanged += SetPaintingVolume;
    }

    private void SetPaintingVolume(float level)
    {
        if (audioSource != null) audioSource.volume = level;
    }

    private void OnDestroy()
    {
        if (settings != null) settings.MusicLevelChanged -= SetPaintingVolume;
    }

    private void SelectPainting(PaintingDataHolder painting)
    {
        StopPainting();
        hasSelection = true;
        if (audioSource != null)
        {
            audioSource.clip = painting.paintingClip;
            audioSource.loop = false;
        }
        if (narration != null) narration.BeginPainting(painting.paintingName);
        waitingForTitle = true;
    }

    private void LateUpdate()
    {
        if (!waitingForTitle || !paintingView.zoomCanvas.isActiveAndEnabled) return;
        if (narration != null && narration.PaintingTitleIsSpeaking) return;

        waitingForTitle = false;
        if (audioSource != null && audioSource.clip != null)
            audioSource.Play();
    }

    private void StopPainting()
    {
        if (!hasSelection) return;
        hasSelection = false;
        waitingForTitle = false;
        if (narration != null) narration.EndPainting();
        if (audioSource != null) audioSource.Stop();
    }
}
