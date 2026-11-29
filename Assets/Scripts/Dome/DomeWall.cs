using TMPro;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public sealed class DomeArtwork
{
    public Sprite image;
    public string title;
    [TextArea(2, 20)] public string description;
    [TextArea(2, 10)] public string summary;
    [Tooltip("Guided tour section, such as Africa or Judaism.")] public string tourSection;
}

[System.Serializable]
public sealed class DomeWallSpriteGroup
{
    public DomeArtwork[] artwork = System.Array.Empty<DomeArtwork>();
}

public sealed class DomeWall : MonoBehaviour
{
    [SerializeField] private DomeWallSpriteGroup artGroup;
    [SerializeField] private DomeWallSpriteGroup religionGroup;

    [SerializeField] private TMP_Text infoText;

    [SerializeField] private UnityEvent onDomeWallSwitched;

    private Sprite currentSprite;
    private string currentTitle;
    private string currentInfo;
    private Renderer wallRenderer;
    private int currentIndex = -1;

    private DomeWallChanger changer;
    internal DomeWallState Mode => changer != null ? changer.Mode : DomeWallState.Art;
    internal void SetChanger(DomeWallChanger owner) => changer = owner;

    private void Awake()
    {
        wallRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        ResetIndex();
        SwitchWallSprite();
    }

    public string GetCurrentTitle() => currentTitle;
    public string GetCurrentInfo() => currentInfo;
    public Sprite GetCurrentSprite() => currentSprite;
    public void ResetIndex() => currentIndex = -1;
    public void SwitchWallSprite() => SwitchWallSprite(1);
    public void PreviousImage() => SwitchWallSprite(-1);
    
    private void SwitchWallSprite(int direction)
    {
        DomeWallState state = Mode;
        if (state == DomeWallState.Off)
        {
            ClearWallImage();
            return;
        }

        if (SwitchFromGroup(GetSpriteGroup(state), direction)) { onDomeWallSwitched?.Invoke(); }
    }

    private bool SwitchFromGroup(DomeWallSpriteGroup group, int direction)
    {
        if (wallRenderer == null || group == null || group.artwork == null || group.artwork.Length == 0)
        {
            return false;
        }

        int count = group.artwork.Length;

        if (currentIndex < 0 || currentIndex >= count)
        {
            currentIndex = direction > 0 ? 0 : count - 1;
        }
        else
        {
            currentIndex = (currentIndex + direction + count) % count;
        }

        var item = group.artwork[currentIndex];
        currentSprite = item?.image;
        currentTitle = item?.title ?? string.Empty;
        currentInfo = item?.description ?? string.Empty;
        if (infoText != null) infoText.text = item?.summary ?? string.Empty;

        wallRenderer.material.mainTexture = currentSprite != null ? currentSprite.texture : null;

        return true;
    }

    internal void ClearWallImage()
    {
        currentSprite = null;
        currentTitle = string.Empty;
        currentInfo = string.Empty;

        if (infoText != null) { infoText.text = string.Empty; }
        if (wallRenderer != null) { wallRenderer.material.mainTexture = Texture2D.blackTexture; }
    }

    public DomeWallSpriteGroup GetSpriteGroup(DomeWallState state)
    {
        switch (state)
        {
            case DomeWallState.Religion: return religionGroup;
            case DomeWallState.Art: return artGroup;
            default: return null;
        }
    }
}
