using System.Collections;
using UnityEngine;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance { get; private set; }
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip hover, grab, place, wrong, complete;
    float _lastHover;

    void Awake() => Instance = this;

    public void Hover() { if (Time.time - _lastHover < 0.2f) return; _lastHover = Time.time; Play(hover, 0.4f); Buzz(0.1f, 0.05f); }
    public void Grab() { Play(grab, 0.8f); Buzz(0.4f, 0.10f); }
    public void Place(Vector3 at) { sfx.transform.position = at; Play(place, 1f); Buzz(0.7f, 0.20f); }
    public void Wrong() { Play(wrong, 1f); Buzz(1.0f, 0.35f); }
    public void Complete() { Play(complete, 1f); Buzz(0.8f, 0.60f); }

    void Play(AudioClip c, float v) { if (c) sfx.PlayOneShot(c, v); }
    void Buzz(float amp, float dur) => StartCoroutine(BuzzRoutine(amp, dur));

    IEnumerator BuzzRoutine(float amp, float dur)
    {
        OVRInput.SetControllerVibration(1f, amp, OVRInput.Controller.LTouch);
        OVRInput.SetControllerVibration(1f, amp, OVRInput.Controller.RTouch);
        yield return new WaitForSeconds(dur);
        OVRInput.SetControllerVibration(0, 0, OVRInput.Controller.LTouch);
        OVRInput.SetControllerVibration(0, 0, OVRInput.Controller.RTouch);
    }
}