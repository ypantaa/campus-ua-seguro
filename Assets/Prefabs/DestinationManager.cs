using System.Collections;
using UnityEngine;
using TMPro;

public class DestinationManager : MonoBehaviour
{
    public GameObject homepagePanel;
    public GameObject selectDestinationPanel;
    public GameObject loadingPanel;
    public GameObject navigationPanel;
    public TextMeshProUGUI destinationNameText;

    public GameObject rutaIngenieria;

    public void ShowDestinationSelection()
    {
        homepagePanel.SetActive(false);
        selectDestinationPanel.SetActive(true);
    }

    public void SelectDestination(string destination)
{
    switch (destination)
    {
        case "Ingeniería":
            destinationNameText.text = "Facultad de Ingeniería y Arquitectura";
            break;

        case "Biblioteca":
            destinationNameText.text = "Biblioteca";
            break;

        case "Comedor":
            destinationNameText.text = "Comedor";
            break;

        case "CAE":
            destinationNameText.text = "Centro de Atención al Estudiante";
            break;
    }

    Debug.Log("Destino seleccionado: " + destination);

    selectDestinationPanel.SetActive(false);
    loadingPanel.SetActive(true);

    StartCoroutine(StartNavigation(destination));
}

    IEnumerator StartNavigation(string destination)
    {
        yield return new WaitForSeconds(2.5f);

        loadingPanel.SetActive(false);
        navigationPanel.SetActive(true);

        if (destination == "Ingeniería")
        {
            rutaIngenieria.SetActive(true);
        }
    }
}