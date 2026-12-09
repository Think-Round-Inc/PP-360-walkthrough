using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Exhibit/Painting Audio Catalog")]
public sealed class PaintingAudioCatalog : ScriptableObject
{
    [Serializable]
    private sealed class Recording
    {
        public AudioClip clip;
        public Sprite[] paintings = Array.Empty<Sprite>();
    }

    [SerializeField] private Recording[] recordings = Array.Empty<Recording>();

    public AudioClip FindClip(Sprite painting)
    {
        if (painting == null) return null;

        foreach (var recording in recordings)
        {
            if (recording.clip != null && Array.IndexOf(recording.paintings, painting) >= 0)
                return recording.clip;
        }

        return null;
    }
}
