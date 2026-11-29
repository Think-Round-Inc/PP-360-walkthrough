using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class ZoomCanvas : MonoBehaviour
{
    public Canvas zoomCanvas;
    [SerializeField] private Image paintingZoomableCanvas;
    [SerializeField] private UnityEvent onCanvasOpened;
    [SerializeField] private UnityEvent onCanvasClosed;

    public event Action<PaintingDataHolder> PaintingSelected;
    public event Action PaintingDismissed;
    private bool hasSelection;

    private void Start() => zoomCanvas.gameObject.SetActive(false);

    public void DisplayPaintingToZoomableCanvas(GameObject screen)
    {
        if (screen == null || !screen.TryGetComponent(out PaintingData data) || data.paintingData == null)
            return;

        paintingZoomableCanvas.sprite = data.paintingData.paintingImage;
        hasSelection = true;
        PaintingSelected?.Invoke(data.paintingData);
    }

    private void LateUpdate()
    {
        // Some scene buttons hide the canvas directly.
        if (hasSelection && !zoomCanvas.isActiveAndEnabled)
            DismissSelection();
    }

    private void DismissSelection()
    {
        if (!hasSelection) return;
        hasSelection = false;
        PaintingDismissed?.Invoke();
    }

    private void OnDisable() => DismissSelection();

    public void OpenCanvas()
    {
        zoomCanvas.gameObject.SetActive(true);
        onCanvasOpened?.Invoke();
    }

    public void ClearPaintingCanvas()
    {
        DismissSelection();
        if (paintingZoomableCanvas != null)
            paintingZoomableCanvas.sprite = null;
    }

    public void SwitchCanvasVisibility()
    {
        if (zoomCanvas.gameObject.activeSelf) CloseCanvas();
        else OpenCanvas();
    }

    public void CloseCanvas()
    {
        DismissSelection();
        zoomCanvas.gameObject.SetActive(false);
        onCanvasClosed?.Invoke();
    }
}
