using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public sealed class PaintingDataHolder
{
    public Sprite paintingImage;
    public string paintingName;
    [FormerlySerializedAs("extraPaintingInfo")]
    [TextArea(3, 10)] public string audioCaptions;
    [Tooltip("Used in scenes without a Painting Audio Catalog.")]
    public AudioClip paintingClip;
    [HideInInspector] public Color paintingTextureColor = Color.white;
}

[System.Serializable]
public sealed class PaintingData : MonoBehaviour
{
    public PaintingDataHolder paintingData;

    public void InitializePaintingData()
    {
        var section = GetComponentInParent<Section>();
        ApplyAppearance(section != null ? section.missingPaintingScreenColor : Color.red);
    }

    internal void ApplyAppearance(Color emptyColor)
    {
        if (!TryGetComponent<Renderer>(out var screenRenderer)) return;
        var sprite = paintingData?.paintingImage;
        var material = screenRenderer.material;
        material.mainTexture = sprite != null ? sprite.texture : null;
        material.color = sprite != null ? paintingData.paintingTextureColor : emptyColor;
    }
}
