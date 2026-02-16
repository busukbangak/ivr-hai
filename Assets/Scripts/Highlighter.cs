using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Highlighter : MonoBehaviour
{
    [HideInInspector]
    public bool IsHit;

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.Dog?.State == DogState.Bring) return;
        if (other.tag != "Toy") return;
        IsHit = true;
    }
}
