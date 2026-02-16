using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DogAnimationEventHandler : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPickup() {
        GameManager.Instance.Dog.ChangeState(DogState.Bring);
    }
}
