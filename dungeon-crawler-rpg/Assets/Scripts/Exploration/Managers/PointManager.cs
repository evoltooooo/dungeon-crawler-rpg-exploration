using System.Collections.Generic;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public static PointManager Instance;

    private Dictionary<string, Transform> points =
        new();

    private void Awake()
    {
        Instance = this;

        points.Clear();

        foreach(var point in
            FindObjectsByType<ScenePoint>(
                FindObjectsSortMode.None))
        {
            points[point.PointId] =
                point.transform;
        }
    }

    public Transform GetPoint(string id)
    {
        return points[id];
    }
}