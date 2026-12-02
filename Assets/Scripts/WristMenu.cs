using Oculus.Interaction;
using Oculus.Interaction.Input;
using UnityEngine;

public class WristMenu : MonoBehaviour
{
    [SerializeField, Interface(typeof(IHand))] Object _leftHand;
    [SerializeField] Transform controllerAnchor;   // OVRCameraRig/TrackingSpace/LeftControllerAnchor
    [SerializeField] Transform head;               // CenterEyeAnchor
    [SerializeField] UIFader fader;
    [SerializeField] float showDot = 0.85f;
    IHand _hand; bool _visible;

    void Awake() => _hand = _leftHand as IHand;

    void LateUpdate()
    {
        Vector3 pos;
        if (_hand.IsTrackedDataValid && _hand.GetJointPose(HandJointId.HandWristRoot, out Pose p)) pos = p.position;
        else pos = controllerAnchor.position;

        transform.position = pos + Vector3.up * 0.09f;
        Vector3 toMenu = transform.position - head.position;
        transform.rotation = Quaternion.LookRotation(toMenu, Vector3.up);

        bool lookAt = Vector3.Dot(head.forward, toMenu.normalized) > showDot;
        if (lookAt != _visible) { _visible = lookAt; if (lookAt) fader.Show(); else fader.Hide(); }
    }
}