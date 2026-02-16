using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Player : MonoBehaviour
{

    public XRDirectInteractor leftInteractor;
    public XRDirectInteractor rightInteractor;
    public InputActionProperty rightTrigger;
    public InputActionProperty leftTrigger;

    public GameObject MainCamera;

    [HideInInspector]
    public bool IsGrabbing = false;
    [HideInInspector]
    public bool IsPinchingRight = false;
    [HideInInspector]
    public bool IsPinchingLeft = false;

    [HideInInspector]
    public List<string> ItemsInHand = new List<string>();

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        IsPinchingRight = rightTrigger.action.ReadValue<float>() == 1 ? true : false;
        IsPinchingLeft = leftTrigger.action.ReadValue<float>() == 1 ? true : false;
    }

    [System.Obsolete]
    private void OnEnable()
    {

        leftInteractor.onSelectEntered.AddListener(TakeInput);
        leftInteractor.onSelectExited.AddListener(StopInput);
        rightInteractor.onSelectEntered.AddListener(TakeInput);
        rightInteractor.onSelectExited.AddListener(StopInput);

    }

    private void TakeInput(XRBaseInteractable interactable)
    {
        ItemsInHand.Add(interactable.name);
        IsGrabbing = true;
    }

    private void StopInput(XRBaseInteractable interactable)
    {
        ItemsInHand.Remove(interactable.name);
        IsGrabbing = false;
    }
}
