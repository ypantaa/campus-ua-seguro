using UnityEngine;
using TMPro;

public class NavigationManager : MonoBehaviour
{
    public Transform player;
    public Transform[] points;
    public RouteGenerator routeGenerator;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI distanceText;
    public float arrivalDistance = 1.5f;

    private int currentPoint = 0;

   void Update()
    {
        if (player == null || points.Length == 0)
            return;

        if (currentPoint >= points.Length)
            return;

        float distance = Vector3.Distance(
            player.position,
            points[currentPoint].position
        );

        instructionText.text = "Sigue recto";
        distanceText.text = Mathf.Round(distance) + " m";

        if (distance <= arrivalDistance)
        {
            Debug.Log("Punto alcanzado: " + (currentPoint + 1));
            currentPoint++;

            if (currentPoint < points.Length - 1)
            {
                routeGenerator.ShowSegment(currentPoint);
            }
            else
            {
                routeGenerator.HideAllSegments();
                instructionText.text = "Has llegado";
                distanceText.text = "";
            }
        }
    }
}