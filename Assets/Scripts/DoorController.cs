using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] Animator animator;
    static readonly int OpenHash = Animator.StringToHash("Open");
    public void Open() => animator.SetBool(OpenHash, true);
    public void Close() { animator.SetBool(OpenHash, false); animator.Play("Closed", 0, 0); }
}