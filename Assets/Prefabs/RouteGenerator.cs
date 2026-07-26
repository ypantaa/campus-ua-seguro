using System.Collections.Generic;
using UnityEngine;

public class RouteGenerator : MonoBehaviour
{
    public GameObject arrowPrefab;
    public Transform[] points;
    public float spacing = 1f;

    private List<GameObject> segments = new List<GameObject>();

    void Start()
    {
        GenerateRoute();
        ShowSegment(0);
    }

    void GenerateRoute()
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            GameObject segment = new GameObject("Segmento_" + i);
            segment.transform.SetParent(transform);

            Vector3 start = points[i].position;
            Vector3 end = points[i + 1].position;
            Vector3 direction = end - start;

            float distance = direction.magnitude;
            int arrowCount = Mathf.FloorToInt(distance / spacing);

            for (int j = 0; j < arrowCount; j++)
            {
                Vector3 position =
                    start + direction.normalized * spacing * j;
                position.y += 0.01f;
                Quaternion rotation = Quaternion.LookRotation(direction);

                GameObject arrow = Instantiate(
                     arrowPrefab,
                    position,
                    rotation,
                    segment.transform
                );

                arrow.transform.localScale =
                     new Vector3(0.35f, 0.01f, 0.65f);
            }

            segments.Add(segment);
        }
    }

    public void ShowSegment(int segmentIndex)
    {
        for (int i = 0; i < segments.Count; i++)
        {
            segments[i].SetActive(i == segmentIndex);
        }
    }

    public void HideAllSegments()
    {
        foreach (GameObject segment in segments)
        {
            segment.SetActive(false);
        }
    }
}