using UnityEngine;

public sealed class HoverLabel : MonoBehaviour
{
    [SerializeField, Tooltip("Navigation hints in the same order as the buttons’ hover events.")]
    private GameObject[] navigationInfoLabels;

    private void Start()
    {
        SetAllNavigationLabelsInactive();
    }

    public void SetNavigationInfoLabelActive(int index)
    {
        ShowLabel(index >= 0 && index < navigationInfoLabels.Length ? navigationInfoLabels[index] : null);
    }

    public void ShowLabel(GameObject label)
    {
        for (int i = 0; i < navigationInfoLabels.Length; i++)
        {
            if (navigationInfoLabels[i] != null)
            {
                navigationInfoLabels[i].SetActive(navigationInfoLabels[i] == label);
            }
        }
    }

    public void SetAllNavigationLabelsInactive() => ShowLabel(null);
}
