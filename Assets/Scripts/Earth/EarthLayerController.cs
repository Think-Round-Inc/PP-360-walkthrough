using UnityEngine;
using UnityEngine.UI;

public class EarthLayerController : MonoBehaviour
{
    [SerializeField] Toggle[] toggles = new Toggle[4];
    [SerializeField] Image[] images;
    [SerializeField] CanvasRenderer layerPanelParent;
    [SerializeField] EarthViewPanel layersPanel;

    public void UpdateSprites()
    {
        int toggleState = 0;

        for (int bit = 0; bit < Mathf.Min(4, toggles.Length); bit++)
        {
            if (toggles[bit] != null && toggles[bit].isOn) toggleState |= 1 << bit;
        }

        for (int i = 0; i < images.Length; i++)
            if (images[i] != null) images[i].gameObject.SetActive(i == toggleState);
    }

    public void CheckIfPanelIsLayers(EarthViewPanel panel)
    {
        if (layerPanelParent != null)
            layerPanelParent.gameObject.SetActive(panel != null && panel == layersPanel);
    }

    public void SingleLayerSelect(int togglePressed)
    {
        for (int i = 0; i < toggles.Length; i++)
        {
            if (toggles[i] != null) toggles[i].isOn = i == togglePressed;
        }
        UpdateSprites();
    }

    public void LayerDeselect()
    {
        for (int i = 0; i < toggles.Length; i++)
        {
            if (toggles[i] == null) continue;
            toggles[i].isOn = false;
            if (toggles[i].targetGraphic != null) toggles[i].targetGraphic.enabled = false;
        }
        UpdateSprites();
    }
}
