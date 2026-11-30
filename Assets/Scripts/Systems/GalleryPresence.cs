using UnityEngine;

[DisallowMultipleComponent]
public sealed class GalleryPresence : MonoBehaviour
{
    [SerializeField] private PanelNavigation tourNavigation;
    [SerializeField] private GameObject viewerAvatar;
    [SerializeField] private Material[] glowMaterials;
    [SerializeField, Tooltip("Public wss:// endpoint ending in /gallery. An empty value permits only local WebGL testing.")]
    private string endpoint;

#if UNITY_WEBGL && !UNITY_EDITOR
    private const float PoseInterval = 0.1f;
    private const float RetryInterval = 5f;
    private const float ConnectTimeout = 10f;
    private const float TeleportDistanceSquared = 25f;
    private int groundMask;

    private void Awake() => groundMask = LayerMask.GetMask("Ground");

    private readonly System.Collections.Generic.Dictionary<int, RemoteVisitor> visitors = new();
    private readonly System.Collections.Generic.List<int> departed = new();
    private float nextAttempt;
    private float nextPose;
    private float connectionDeadline;
    private bool joinedTour;
    private bool connectionUnavailable;

    [System.Serializable]
    private sealed class Snapshot
    {
        public int self;
        public Pose[] visitors;
    }

    [System.Serializable]
    private sealed class Pose
    {
        public int id;
        public int color;
        public float x;
        public float y;
        public float z;
    }

    private sealed class RemoteVisitor
    {
        public Transform avatar;
        public Vector3 targetPosition;
        public bool seen;
        public float heightBelowPivot;
    }

    private void LateUpdate()
    {
        bool inTour = tourNavigation != null && (tourNavigation.SelfGuidedTourActive || tourNavigation.SpiralTourActive);
        if (!inTour || viewerAvatar == null)
        {
            if (joinedTour) LeaveGallery();
            return;
        }

        joinedTour = true;
        if (connectionUnavailable) return;

        float now = Time.unscaledTime;
        int state = GalleryConnectionState();
        if (state == 1 && now > connectionDeadline)
        {
            GalleryDisconnect();
            state = 0;
        }

        if (state != 2)
        {
            ClearVisitors();
            if (state == 0 && now >= nextAttempt)
            {
                nextAttempt = now + RetryInterval;
                connectionDeadline = now + ConnectTimeout;
                connectionUnavailable = GalleryConnect(endpoint ?? string.Empty) < 0;
            }
            return;
        }

        if (now >= nextPose)
        {
            Vector3 position = transform.position;
            GallerySendPosition(position.x, position.y, position.z);
            nextPose = now + PoseInterval;
        }

        var json = GalleryReadSnapshot();
        if (!string.IsNullOrEmpty(json))
        {
            Snapshot snapshot;
            try { snapshot = JsonUtility.FromJson<Snapshot>(json); }
            catch (System.ArgumentException) { snapshot = null; }
            if (snapshot?.visitors != null) ApplySnapshot(snapshot);
        }

        float blend = 1f - Mathf.Exp(-Time.unscaledDeltaTime / PoseInterval);
        foreach (var visitor in visitors.Values)
        {
            visitor.avatar.position = Vector3.Lerp(visitor.avatar.position, visitor.targetPosition, blend);
        }
    }

    private void ApplySnapshot(Snapshot snapshot)
    {
        foreach (var visitor in visitors.Values) visitor.seen = false;

        foreach (var pose in snapshot.visitors)
        {
            if (pose == null || pose.id <= 0 || pose.id == snapshot.self) continue;
            var position = new Vector3(pose.x, pose.y, pose.z) + viewerAvatar.transform.localPosition;
            bool isNew = !visitors.TryGetValue(pose.id, out var visitor);
            if (isNew)
            {
                var avatar = Instantiate(viewerAvatar, position, viewerAvatar.transform.localRotation);
                avatar.name = $"Gallery Visitor {pose.id}";
                ApplyColor(avatar, pose.color);
                visitor = new RemoteVisitor { avatar = avatar.transform };
                foreach (var renderer in avatar.GetComponentsInChildren<Renderer>())
                    visitor.heightBelowPivot = Mathf.Max(visitor.heightBelowPivot, position.y - renderer.bounds.min.y);
                visitors.Add(pose.id, visitor);
            }
            position = KeepAboveFloor(position, visitor.heightBelowPivot);
            if (isNew || (visitor.targetPosition - position).sqrMagnitude > TeleportDistanceSquared)
            {
                visitor.avatar.position = position;
            }

            visitor.targetPosition = position;
            visitor.seen = true;
        }

        departed.Clear();
        foreach (var entry in visitors)
            if (!entry.Value.seen) departed.Add(entry.Key);
        foreach (int id in departed)
        {
            Destroy(visitors[id].avatar.gameObject);
            visitors.Remove(id);
        }
    }

    private Vector3 KeepAboveFloor(Vector3 position, float heightBelowPivot)
    {
        if (Physics.Raycast(position + Vector3.up, Vector3.down, out var floor, heightBelowPivot + 1f,
                groundMask, QueryTriggerInteraction.Ignore))
        {
            position.y = Mathf.Max(position.y, floor.point.y + heightBelowPivot + 0.02f);
        }
        return position;
    }

    private void ApplyColor(GameObject avatar, int color)
    {
        if (glowMaterials == null || color < 0 || color >= glowMaterials.Length || glowMaterials[color] == null) return;
        foreach (var renderer in avatar.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;
            for (int slot = 0; slot < materials.Length; slot++) materials[slot] = glowMaterials[color];
            renderer.sharedMaterials = materials;
        }
    }

    private void ClearVisitors()
    {
        foreach (var visitor in visitors.Values) Destroy(visitor.avatar.gameObject);
        visitors.Clear();
    }

    private void OnDisable() => LeaveGallery();

    private void LeaveGallery()
    {
        GalleryDisconnect();
        ClearVisitors();
        joinedTour = false;
        connectionUnavailable = false;
        nextAttempt = 0f;
        nextPose = 0f;
    }

    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern int GalleryConnect(string endpoint);
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern int GalleryConnectionState();
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void GallerySendPosition(float x, float y, float z);
    // Unity WebGL copies and frees the UTF-8 string allocated by the bridge.
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern string GalleryReadSnapshot();
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void GalleryDisconnect();
#endif
}
