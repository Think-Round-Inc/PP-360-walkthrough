using System.Collections.Generic;
using UnityEngine;

public sealed class SpiralTour : MonoBehaviour
{
    [Header("Dome Tour")]
    [SerializeField] private GameObject domeTourPanel;

    [SerializeField, Min(0f), Tooltip("Seconds spent at a dome waypoint before opening its panel.")]
    private float domePanelDelay = 0.5f;

    private Transform domeWaypoint;
    private float domePanelOpenTime;
    private bool domePanelOpened;

    [Header("Tour Movement")]

    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotSpeed = 3f;
    [SerializeField] private float pauseDuration = 2f;

    [Header("Camera Angle Offset (Degrees)")]
    [Tooltip("X = tilt up/down, Y = turn left/right, Z = roll.")]
    [SerializeField] private Vector3 cameraAngleOffset;

    private bool viewerControllerActive = true;
    private bool isPlaying = true;

    [Tooltip("Optional ordered stops. An empty list uses the exhibit's tagged waypoints.")]
    [SerializeField] private TourWaypoint[] customRoute = System.Array.Empty<TourWaypoint>();
    private readonly List<TourWaypoint> route = new List<TourWaypoint>();

    [Header("Spawn Point")]
    [SerializeField] private Transform christiansSpawnPoint;

    private const string targetTagPausePoint = "PausePoint";

    private int currentTargetIndex;
    private float currentTime;

    public void SetViewerControlsActive(bool value)
    {
        viewerControllerActive = value;
    }

    public void InitializeScript()
    {
        ClearDomeVisit();
        route.Clear();
        currentTargetIndex = 0;
        currentTime = 0f;
        isPlaying = true;
        SetSpawnLocation();

        if (customRoute.Length == 0) ExhibitRoute.Collect(route);
        else
        {
            foreach (var stop in customRoute)
                if (stop.position != null) route.Add(stop);
        }
        if (route.Count == 0) Debug.LogWarning("No tour locations were found.", this);
    }

    public void PreviousLocation() => MoveBy(-1);

    public void NextLocation() => MoveBy(1);

    private void MoveBy(int step)
    {
        int count = route.Count;
        if (count == 0) return;

        int currentIndex = Mathf.Min(currentTargetIndex, count - 1);
        GoToLocation((currentIndex + step + count) % count);
    }

    private void GoToLocation(int index)
    {
        currentTargetIndex = index;
        currentTime = 0f;

        GameObject target = route[index].position;
        if (target == null || target.transform != domeWaypoint)
            ClearDomeVisit();

        if (target == null) return;

        // Back/forward immediately jumps to the requested location.
        transform.position = target.transform.position;

        if (TryGetTargetRotation(out Quaternion rotation))
        {
            transform.rotation = rotation;
        }
        if (domeTourPanel != null && IsDomeLocation(target))
        {
            BeginDomeVisit(target.transform);
        }
    }

    private void SetSpawnLocation()
    {
        if (christiansSpawnPoint == null)
        {
            Debug.LogWarning("Assign the Christians Spawn Point on SpiralTour.", this);
            return;
        }

        transform.position = christiansSpawnPoint.position;
    }

    private void FixedUpdate()
    {
        if (viewerControllerActive || !isPlaying) return;

        MoveAndRotateTowardsTargets();
    }

    private bool TryGetTargetRotation(out Quaternion rotation)
    {
        rotation = transform.rotation;

        if (currentTargetIndex < 0 ||
            currentTargetIndex >= route.Count)
        {
            return false;
        }

        GameObject target = route[currentTargetIndex].lookTarget;
        if (target == null) return false;

        Vector3 direction = target.transform.position - transform.position;

        if (direction.sqrMagnitude < 0.0001f)
        {
            return false;
        }

        rotation =
            Quaternion.LookRotation(direction) *
            Quaternion.Euler(cameraAngleOffset);

        return true;
    }

    private void MoveAndRotateTowardsTargets()
    {
        if (currentTargetIndex >= route.Count)
        {
            isPlaying = false;
            return;
        }

        GameObject target = route[currentTargetIndex].position;

        if (target == null)
        {
            currentTargetIndex++;
            currentTime = 0f;
            return;
        }

        Vector3 targetPosition = target.transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        bool rotationReached = true;

        if (TryGetTargetRotation(out Quaternion targetRotation))
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotSpeed * Time.fixedDeltaTime
            );

            rotationReached =
                Quaternion.Angle(transform.rotation, targetRotation) < 0.1f;
        }

        bool positionReached =
            Vector3.Distance(transform.position, targetPosition) <= 0.1f;

        if (!positionReached || !rotationReached) return;
        if (domeTourPanel != null && IsDomeLocation(target))
        {
            BeginDomeVisit(target.transform);

            if (!domePanelOpened)
                return;
        }

        // Preserves the original behavior:
        // PausePoint advances immediately; other locations wait.
        if (target.CompareTag(targetTagPausePoint))
        {
            AdvanceTarget();
        }
        else
        {
            currentTime += Time.fixedDeltaTime;

            if (currentTime >= pauseDuration)
            {
                AdvanceTarget();
            }
        }
    }

    private void AdvanceTarget()
    {
        currentTargetIndex++;
        currentTime = 0f;

        if (currentTargetIndex >= route.Count)
        {
            isPlaying = false;
            return;
        }

        ClearDomeVisit();
    }

    private static bool IsDomeLocation(GameObject target) =>
        target.name.StartsWith("Do", System.StringComparison.Ordinal);

    private void BeginDomeVisit(Transform waypoint)
    {
        if (domeWaypoint == waypoint)
            return;

        ClearDomeVisit();
        domeWaypoint = waypoint;
        domePanelOpenTime = Time.unscaledTime + domePanelDelay;
    }

    private void LateUpdate()
    {
        if (domeWaypoint == null ||
            domePanelOpened ||
            domeTourPanel == null ||
            Time.unscaledTime < domePanelOpenTime)
        {
            return;
        }

        domePanelOpened = true;
        domeTourPanel.SetActive(true);
    }

    private void ClearDomeVisit()
    {
        domeWaypoint = null;
        domePanelOpened = false;
        domePanelOpenTime = 0f;

        if (domeTourPanel != null)
            domeTourPanel.SetActive(false);
    }

    public void ResetDomeVisit() => ClearDomeVisit();
}
