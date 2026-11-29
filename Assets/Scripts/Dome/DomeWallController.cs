using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DomeWallController : MonoBehaviour
{
    [SerializeField] private Sprite missingImageSprite;
    [SerializeField] private Image currentDomeImage;
    [SerializeField] private TMP_Text currentDomeTitleText;
    [SerializeField] private TMP_Text currentDomeInfoText;
    [SerializeField] private CanvasRenderer bulletIcon;

    private DomeWall selectedDomeWall;

    private void Start()
    {
        bulletIcon.gameObject.SetActive(false);
    }

    public void UpdateDomeWallViewingPanel(GameObject hotSpotObject)
    {
        currentDomeInfoText.text = "";
        currentDomeImage.sprite = null;
        currentDomeTitleText.text = "";

        selectedDomeWall = null;
        bulletIcon.gameObject.SetActive(false);
        if (hotSpotObject == null || !hotSpotObject.TryGetComponent(out selectedDomeWall)) return;
        var state = selectedDomeWall.Mode;
        bulletIcon.gameObject.SetActive(state == DomeWallState.Religion);
        ShowWall(selectedDomeWall, state);
    }

    private void ShowWall(DomeWall wall, DomeWallState state)
    {
        Sprite sprite = wall.GetCurrentSprite();
        currentDomeImage.sprite = sprite != null ? sprite : missingImageSprite;

        string title = wall.GetCurrentTitle();
        currentDomeTitleText.text = title == "" ? "Data coming soon!" : title;

        string info = wall.GetCurrentInfo();
        if (info != "")
        {
            currentDomeInfoText.text = info;
            return;
        }

        switch (state)
        {
            case DomeWallState.Art:
                currentDomeInfoText.text = "Data\n\nbeing\n\nadded!\n\nPlease\n\ncome back\n\nlater!";
                break;
            case DomeWallState.Religion:
                currentDomeInfoText.text = "Data\n\nbeing\n\nadded!\n\nPlease\n\ncome\n\nback\n\nlater!";
                break;
        }
    }

    public void NextImage()
    {
        if (selectedDomeWall == null) { return; }

        selectedDomeWall.SwitchWallSprite();
        UpdateDomeWallViewingPanel(selectedDomeWall.gameObject);
    }

    public void PreviousImage()
    {
        if (selectedDomeWall == null) { return; }

        selectedDomeWall.PreviousImage();
        UpdateDomeWallViewingPanel(selectedDomeWall.gameObject);
    }
}
