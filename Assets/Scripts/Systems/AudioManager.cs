using UnityEngine;

public sealed class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private ZoomCanvas paintingView;
    [SerializeField] private PaintingAudioCatalog paintingAudio;
    [SerializeField] private TTS narration;
    [SerializeField] private PanelNavigation tourNavigation;
    [SerializeField] private Save settings;

    private AudioClip pendingClip;
    private bool IsTourActive => tourNavigation != null &&
        (tourNavigation.SpiralTourActive || tourNavigation.SelfGuidedTourActive);

    private void Awake()
    {
        if (paintingView == null) paintingView = FindFirstObjectByType<ZoomCanvas>(FindObjectsInactive.Include);
        if (narration == null) narration = FindFirstObjectByType<TTS>();
        if (tourNavigation == null) tourNavigation = FindFirstObjectByType<PanelNavigation>();
    }

    private void OnEnable()
    {
        if (tourNavigation != null) tourNavigation.TourModeChanged += ResetPaintingAudio;
        if (paintingView == null) return;
        paintingView.PaintingSelected += SelectPainting;
        paintingView.PaintingDismissed += DismissPainting;
    }

    private void OnDisable()
    {
        if (tourNavigation != null) tourNavigation.TourModeChanged -= ResetPaintingAudio;
        if (paintingView != null)
        {
            paintingView.PaintingSelected -= SelectPainting;
            paintingView.PaintingDismissed -= DismissPainting;
        }
        ResetPaintingAudio();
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
        AudioClip clip = paintingAudio != null
            ? paintingAudio.FindClip(painting.paintingImage)
            : painting.paintingClip;
        // Keep the clip assigned after it finishes so another painting in the group cannot replay it.
        bool keepTrack = IsTourActive && clip != null && audioSource != null && clip == audioSource.clip;

        pendingClip = keepTrack ? null : clip;
        if (!keepTrack) StopTrack();

        // Mark the painting as open for TTS without speaking over a shared recording.
        bool playTitle = !keepTrack || !audioSource.isPlaying;
        if (narration != null) narration.BeginPainting(playTitle ? painting.paintingName : null);
    }

    private void LateUpdate()
    {
        if (pendingClip == null || audioSource == null || !paintingView.zoomCanvas.isActiveAndEnabled) return;
        if (narration != null && narration.PaintingTitleIsSpeaking) return;

        audioSource.clip = pendingClip;
        audioSource.loop = false;
        pendingClip = null;
        audioSource.Play();
    }

    private void DismissPainting()
    {
        EndPaintingTitle();
        if (!IsTourActive) StopTrack();
    }

    private void ResetPaintingAudio()
    {
        EndPaintingTitle();
        StopTrack();
    }

    private void EndPaintingTitle()
    {
        pendingClip = null;
        if (narration != null) narration.EndPainting();
    }

    private void StopTrack()
    {
        if (audioSource == null) return;
        audioSource.Stop();
        audioSource.clip = null;
    }
}
