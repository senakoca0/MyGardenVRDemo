using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoilTrigger : MonoBehaviour
{
    public GameObject plantPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Seed"))
        {
            Instantiate(plantPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
            Destroy(other.gameObject); // tohumu yok et
        }
    }
}
     
