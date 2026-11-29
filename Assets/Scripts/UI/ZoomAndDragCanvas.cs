using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class ZoomAndDragCanvas : MonoBehaviour
{
    public enum MouseButton { Left, Right, Middle }

    public MouseButton dragButton;
    public float zoomSpeed = 1f;
    public float minZoom = 1f;
    public float maxZoom = 3f;
    public float dragSpeed = 1f;

    private RectTransform canvasRectTransform;
    private Vector2 lastMousePosition;
    private RectTransform dragSpace;
    private Canvas canvas;
    private bool dragging;

    private void Start()
    {
        canvasRectTransform = GetComponent<RectTransform>();
        dragSpace = transform.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>()?.rootCanvas;
    }

    private void Update()
    {
        UpdateZoom();
        UpdateDrag();
    }

    private void UpdateZoom()
    {
        float zoomDelta = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        float newScale = Mathf.Clamp(canvasRectTransform.localScale.x + zoomDelta, minZoom, maxZoom);
        Vector3 scale = Vector3.one * newScale;
        if (canvasRectTransform.localScale != scale)
            canvasRectTransform.localScale = scale;
    }

    private void UpdateDrag()
    {
        if (!Input.GetMouseButton((int)dragButton) || dragSpace == null)
        {
            dragging = false;
            return;
        }
        var camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(dragSpace, Input.mousePosition, camera, out var point))
            return;
        if (dragging && !Input.GetMouseButtonDown((int)dragButton))
            canvasRectTransform.anchoredPosition += (point - lastMousePosition) * dragSpeed;
        lastMousePosition = point;
        dragging = true;
    }

    private void OnDisable() => dragging = false;
    private void OnValidate()
    {
        minZoom = Mathf.Max(0.01f, minZoom);
        maxZoom = Mathf.Max(minZoom, maxZoom);
    }
}
