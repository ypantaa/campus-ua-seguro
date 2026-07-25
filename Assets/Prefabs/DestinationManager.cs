using UnityEngine;

public class DestinationManager : MonoBehaviour
{
    public GameObject destinationPanel;
    public GameObject rutaIngenieria;

    public void SelectDestination(string destination)
    {
        Debug.Log("Destino seleccionado: " + destination);
        destinationPanel.SetActive(false);

        if (destination == "Ingeniería")
        {
            rutaIngenieria.SetActive(true);
        }
    }
}