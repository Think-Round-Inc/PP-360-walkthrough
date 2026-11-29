using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class HotspotIcon : MonoBehaviour,
    IPointerExitHandler,
    IPointerEnterHandler,
    IPointerClickHandler
{
    public UnityEvent onPointerClicked;
    public UnityEvent onPointerEnter;
    public UnityEvent onPointerExit;

    [SerializeField] private PanelNavigation navigation;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (navigation != null && navigation.HotspotPanelOpen) return;
        onPointerClicked?.Invoke();
        if (navigation != null) navigation.ResolveHotspotPanels();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        onPointerEnter?.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onPointerExit?.Invoke();
    }
}
