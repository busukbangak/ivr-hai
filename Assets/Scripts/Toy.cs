using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Toy : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        XRGrabInteractable grabbable = GetComponent<XRGrabInteractable>();
        grabbable.selectExited.AddListener(OnSelectExited);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void EnableGrab()
    {
        GetComponent<XRGrabInteractable>().enabled = true;
    }

    public void DisableGrab()
    {
        GetComponent<XRGrabInteractable>().enabled = false;
    }

    public void Attach(Transform attachPointTransform)
    {
        GetComponent<Rigidbody>().isKinematic = true;
        transform.position = attachPointTransform.position;
        transform.parent = attachPointTransform;
    }

    public void Detach()
    {
        if (GameManager.Instance.State == GameState.Toss)
        {
            transform.parent = GameManager.Instance.TossedToysContainer.transform;
        }
        else
        {
            transform.parent = null;
        }
        GetComponent<Rigidbody>().isKinematic = false;
    }

    private void OnSelectExited(SelectExitEventArgs arg0)
    {
        Detach();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Left Hand" || collision.gameObject.name == "Right Hand") return;
        GetComponent<AudioSource>().Play();
    }

    void OnTriggerEnter(Collider collider)
    {
        if (transform.parent?.tag == "Dog") return;
        if (GameManager.Instance.State == GameState.Fetch) return;
        if (collider.gameObject.name == "Highlighter") tag = "Untagged";
    }
}
