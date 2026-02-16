using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Clicker : MonoBehaviour
{

    public GameObject ClickerButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Click(ActivateEventArgs args)
    {
        GameManager.Instance.Fetch();
        GetComponent<AudioSource>().Play();
        ClickerButton.transform.localPosition = new Vector3(ClickerButton.transform.localPosition.x, ClickerButton.transform.localPosition.y / 2, ClickerButton.transform.localPosition.z);
    }

    public void Declick(DeactivateEventArgs args)
    {
        ClickerButton.transform.localPosition = new Vector3(ClickerButton.transform.localPosition.x, ClickerButton.transform.localPosition.y * 2, ClickerButton.transform.localPosition.z);
    }
}
