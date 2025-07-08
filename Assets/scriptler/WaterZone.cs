using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterZone : MonoBehaviour
{
    public GameObject grownPlant;

    private bool hasWatered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasWatered && other.CompareTag("WaterCan"))
        {
            hasWatered = true;
            // Büyüme efekti baþlat
            grownPlant.SetActive(true); // önceden gizlenmiþ bir bitki prefabýysa
        }
    }
}

