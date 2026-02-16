using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// Code help: https://forum.unity.com/threads/different-attach-transform-depending-on-left-or-right-hand-grab.1320504/
public class XRHandedGrabInteractable : XRGrabInteractable
{

    public Transform LeftHandAttachTransform;

    public Transform RightHandAttachTransform;

    //  OnSelectEntering - set attachTransform - then call base
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        if (args.interactorObject == GameManager.Instance.Player.leftInteractor)
        {
            attachTransform.SetPositionAndRotation(LeftHandAttachTransform.position, LeftHandAttachTransform.rotation);
        }
        else if (args.interactorObject == GameManager.Instance.Player.rightInteractor)
        {
            attachTransform.SetPositionAndRotation(RightHandAttachTransform.position, RightHandAttachTransform.rotation);
        }

        base.OnSelectEntering(args);
    }
}