using UnityEngine;

public sealed class TextureSetter : MonoBehaviour
{
    [System.Serializable]
    private struct Assignment
    {
        public GameObject target;
        public Texture2D texture;
    }

    [SerializeField] private Assignment[] assignments = System.Array.Empty<Assignment>();
    [SerializeField] private Color textureMaterialColor = Color.white;

    private void Start() => Apply();

    public void SetPathColors() => Apply();

    private void Apply()
    {
        foreach (var assignment in assignments)
        {
            if (assignment.target == null || !assignment.target.TryGetComponent(out Renderer renderer)) continue;
            if (assignment.texture == null) continue;
            var material = renderer.material;
            material.color = textureMaterialColor;
            material.mainTexture = assignment.texture;
        }
    }
}
