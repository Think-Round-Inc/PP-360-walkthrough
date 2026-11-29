using UnityEngine;

public sealed class ColorSetter : MonoBehaviour
{
    [System.Serializable]
    private struct Assignment
    {
        public GameObject target;
        public Color color;
    }

    [SerializeField] private Assignment[] assignments = System.Array.Empty<Assignment>();

    private void Start() => Apply();

    public void SetPathColors() => Apply();

    private void Apply()
    {
        foreach (var assignment in assignments)
        {
            if (assignment.target == null || !assignment.target.TryGetComponent(out Renderer renderer)) continue;
            renderer.material.color = assignment.color;
        }
    }
}
