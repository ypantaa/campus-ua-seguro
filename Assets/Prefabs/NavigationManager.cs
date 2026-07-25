using UnityEngine;
using TMPro;

public class NavigationManager : MonoBehaviour
{
    public Transform player;
    public Transform[] points;
    public RouteGenerator routeGenerator;
    public TextMeshProUGUI instructionText;
    public float arrivalDistance = 1.5f;

    private int currentPoint = 0;

    void Start()
    {
        UpdateInstruction();
    }

    void Update()
    {
        if (player == null || points.Length == 0)
            return;

        UpdateInstruction();

        if (currentPoint >= points.Length)
            return;

        float distance = Vector3.Distance(
            player.position,
            points[currentPoint].position
        );

        if (distance <= arrivalDistance)
        {
            Debug.Log("Punto alcanzado: " + (currentPoint + 1));
            currentPoint++;

            if (currentPoint < points.Length - 1)
            {
                routeGenerator.ShowSegment(currentPoint);
                UpdateInstruction();
            }
            else
            {
                routeGenerator.HideAllSegments();
                instructionText.text = "Has llegado a Facultad de Ingeniería";
            }
        }
    }

    void UpdateInstruction()
    {
        float distance = Vector3.Distance(
        player.position,
        points[currentPoint].position
    );

    instructionText.text =
        "Sigue recto\n" +
        Mathf.Round(distance) + " m";
    }
}