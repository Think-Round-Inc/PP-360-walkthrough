#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

[DefaultExecutionOrder(-50)]
public sealed class PaintingDataSetter : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField, Tooltip("Apply catalog edits to screens automatically in the Editor.")]
    private bool setAllDataWhenAValueChanges;
#endif
    [SerializeField] PaintingDataHolder[] paintingData;
    [SerializeField] GameObject[] screens;
    [SerializeField] Color paintingTextureColor;
    [SerializeField] Sprite missingPaintingTexture;

    private void Start() => ApplyCatalog();

    [ContextMenu(nameof(SetPaintingData))]
    public void SetPaintingData() => ApplyCatalog();

    private void ApplyCatalog()
    {
        if (screens == null || paintingData == null) return;
        for (int i = 0; i < screens.Length; i++)
        {
            if (screens[i] == null || !screens[i].TryGetComponent(out PaintingData screen)) continue;
            var entry = i < paintingData.Length ? paintingData[i] : null;
            bool hasImage = entry?.paintingImage != null;
            bool hasPainting = hasImage && !string.IsNullOrWhiteSpace(entry.paintingName);
            var target = screen.paintingData ?? (screen.paintingData = new PaintingDataHolder());
            target.paintingImage = hasPainting ? entry.paintingImage :
                hasImage ? (missingPaintingTexture != null ? missingPaintingTexture : entry.paintingImage) : null;
            target.paintingTextureColor = paintingTextureColor;
            target.paintingName = hasPainting ? entry.paintingName : string.Empty;
            target.paintingClip = hasPainting ? entry.paintingClip : null;
            target.audioCaptions = hasPainting ? entry.audioCaptions : string.Empty;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(screen);
                PrefabUtility.RecordPrefabInstancePropertyModifications(screen);
            }
#endif
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        EditorApplication.delayCall -= ApplyInspectorChanges;
        if (setAllDataWhenAValueChanges) EditorApplication.delayCall += ApplyInspectorChanges;
    }

    private void ApplyInspectorChanges()
    {
        if (this != null && !Application.isPlaying && setAllDataWhenAValueChanges) ApplyCatalog();
    }
#endif
}
