using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Action_TwoHandGrab : XRGrabInteractable
{
    #region Variables to use:

    [Header ("Hands Transforms: ")]
    [SerializeField] private Transform leftHandTransform;
    [SerializeField] private Transform rightHandTransform;

    #endregion

    #region Methods in use:

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        // Add your custom logic here for when the object is grabbed with two hands
        if (args.interactorObject.transform.CompareTag("Left Hand"))
        {
            attachTransform = leftHandTransform;
        }
        else if (args.interactorObject.transform.CompareTag("Right Hand"))
        {
            attachTransform = rightHandTransform;
        }

        base.OnSelectEntered(args);
    }

    #endregion
}
