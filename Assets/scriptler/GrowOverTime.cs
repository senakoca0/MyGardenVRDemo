using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowOverTime : MonoBehaviour
{
    public float growDuration = 2f; // ne kadar sürede büyüsün
    private Vector3 targetScale;
    private float timer = 0f;

    void Start()
    {
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        if (timer < growDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / growDuration;
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, progress);
        }
    }
}
