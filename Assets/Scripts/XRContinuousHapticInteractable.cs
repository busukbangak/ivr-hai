using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[System.Serializable]
public class XRContinuousHapticInteractable : MonoBehaviour
{

    [Range(0, 1)]
    public float intensity, duration;

    public void Update()
    {
        if (IsControllerInteractorHovering(GameManager.Instance.Player.leftInteractor)) GameManager.Instance.Player.leftInteractor?.xrController.SendHapticImpulse(intensity, duration);
        if (IsControllerInteractorHovering(GameManager.Instance.Player.rightInteractor)) GameManager.Instance.Player.rightInteractor?.xrController.SendHapticImpulse(intensity, duration);
    }

    private bool IsControllerInteractorHovering(XRDirectInteractor interactor)
    {
        bool isHovering = false;
        foreach (IXRHoverInteractable interactable in interactor.interactablesHovered)
        {
            if (interactable.transform.name != gameObject.name) continue;
            isHovering = true;
            break;
        }
        return isHovering;
    }
}
