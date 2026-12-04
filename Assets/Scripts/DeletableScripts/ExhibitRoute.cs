using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
internal struct TourWaypoint
{
    public GameObject position;
    public GameObject lookTarget;
}

internal static class ExhibitRoute
{
    private static readonly string[] TourPrefixes =
    {
        "Ch", "Je", "Bu", "Hi", "Ta", "In", "Mu", "Ea", "Do"
    };

    private static readonly Regex StopName = new Regex(@"^([A-Za-z]{2})[A-Za-z]{2}(\d{2})([A-Za-z]+)-(\d+)$");

    // Vp and Dp identify the role; both objects share section, station, side and step.
    private static bool TryKey(GameObject point, out (int, int, string, int) key)
    {
        key = default;
        var match = StopName.Match(point.name);
        if (!match.Success) return false;
        int section = Array.IndexOf(TourPrefixes, match.Groups[1].Value);
        if (section < 0 || !int.TryParse(match.Groups[4].Value, out int step)) return false;
        key = (section, -int.Parse(match.Groups[2].Value), match.Groups[3].Value, step);
        return true;
    }

    internal static void Collect(List<TourWaypoint> route)
    {
        var displays = new Dictionary<(int, int, string, int), GameObject>();
        foreach (var display in GameObject.FindGameObjectsWithTag("Display"))
        {
            if (!TryKey(display, out var key)) continue;
            if (displays.ContainsKey(key)) Debug.LogWarning("Duplicate tour display: " + display.name, display);
            else displays.Add(key, display);
        }

        var positions = new SortedDictionary<(int, int, string, int), GameObject>();
        foreach (var tag in new[] { "ViewingPoint", "PausePoint" })
        {
            foreach (var point in GameObject.FindGameObjectsWithTag(tag))
                {
                if (!TryKey(point, out var key)) continue;
                if (positions.ContainsKey(key)) Debug.LogWarning("Duplicate tour position: " + point.name, point);
                else positions.Add(key, point);
            }
        }

        foreach (var pair in positions)
        {
            displays.TryGetValue(pair.Key, out var display);
            route.Add(new TourWaypoint { position = pair.Value, lookTarget = display });
        }
    }
}
