using System.Collections;
using Oculus.Interaction;
using UnityEngine;
using Oculus.Interaction.HandGrab;

[RequireComponent(typeof(Rigidbody), typeof(Grabbable))]
public class PuzzleObject : MonoBehaviour
{
    [SerializeField] ShapeType shape;
    Behaviour[] _interactables;
    [SerializeField] Renderer rend;
    [SerializeField] Color hoverColor = new Color(1f, 0.9f, 0.3f);
    [SerializeField] float returnDelay = 1.5f;

    public ShapeType Shape => shape;
    public bool IsPlaced { get; private set; }

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    Grabbable _grab; Rigidbody _rb; MaterialPropertyBlock _mpb;
    Vector3 _homePos; Quaternion _homeRot; Color _baseCol;
    PuzzleSocket _socket; int _zoneCount, _hoverCount; Coroutine _routine;

    void Awake()
    {
        var list = new System.Collections.Generic.List<Behaviour>();
        list.AddRange(GetComponentsInChildren<HandGrabInteractable>(true));
        list.AddRange(GetComponentsInChildren<GrabInteractable>(true));
        _interactables = list.ToArray();
        _grab = GetComponent<Grabbable>(); _rb = GetComponent<Rigidbody>();
        _homePos = transform.position; _homeRot = transform.rotation;
        _mpb = new MaterialPropertyBlock();
        _baseCol = rend.sharedMaterial.GetColor(BaseColor);
    }
    void OnEnable() => _grab.WhenPointerEventRaised += OnPointer;
    void OnDisable() => _grab.WhenPointerEventRaised -= OnPointer;

    void OnPointer(PointerEvent e)
    {
        if (e.Type == PointerEventType.Select && _grab.SelectingPointsCount == 1)
        {
            StopRoutine();
            FeedbackManager.Instance.Grab();
            PuzzleManager.Instance.NotifyFirstGrab();
        }
        else if (e.Type == PointerEventType.Unselect)
            _routine = StartCoroutine(ResolveRelease());
    }

    // Wire these from InteractableUnityEventWrapper (WhenHover / WhenUnhover) on each interactable.
    public void OnHoverStart() { if (IsPlaced) return; _hoverCount++; Tint(hoverColor); FeedbackManager.Instance.Hover(); }
    public void OnHoverEnd() { _hoverCount = Mathf.Max(0, _hoverCount - 1); if (_hoverCount == 0) Tint(_baseCol); }
    void Tint(Color c) { rend.GetPropertyBlock(_mpb); _mpb.SetColor(BaseColor, c); rend.SetPropertyBlock(_mpb); }

    IEnumerator ResolveRelease()
    {
        yield return null;                                   // let SelectingPointsCount update
        if (_grab.SelectingPointsCount > 0 || IsPlaced) yield break;
        if (_socket != null) { PuzzleManager.Instance.TryPlace(this, _socket); yield break; }
        yield return new WaitForSeconds(returnDelay);        // allow throws to land
        if (_grab.SelectingPointsCount > 0 || IsPlaced) yield break;
        if (_socket != null) PuzzleManager.Instance.TryPlace(this, _socket);
        else if (_zoneCount == 0) ReturnHome();              // dropped outside the target zone
    }

    void OnTriggerEnter(Collider c)
    {
        if (c.TryGetComponent(out PuzzleSocket s)) _socket = s;
        else if (c.TryGetComponent(out TargetZone _)) _zoneCount++;
    }
    void OnTriggerExit(Collider c)
    {
        if (c.TryGetComponent(out PuzzleSocket s) && _socket == s) _socket = null;
        else if (c.TryGetComponent(out TargetZone _)) _zoneCount = Mathf.Max(0, _zoneCount - 1);
    }

    public void ReturnHome() { StopRoutine(); _routine = StartCoroutine(MoveTo(_homePos, _homeRot, 0.4f, false)); }

    public void SnapTo(Transform target, bool instant = false)
    {
        StopRoutine();
        IsPlaced = true;
        foreach (var b in _interactables) b.enabled = false;   // no further grabbing
        Tint(_baseCol);
        if (instant) { Freeze(); transform.SetPositionAndRotation(target.position, target.rotation); }
        else _routine = StartCoroutine(MoveTo(target.position, target.rotation, 0.25f, true));
    }

    public void ResetFull()
    {
        StopRoutine(); IsPlaced = false;
        foreach (var b in _interactables) b.enabled = true;
        Freeze(); transform.SetPositionAndRotation(_homePos, _homeRot); Unfreeze();
    }

    IEnumerator MoveTo(Vector3 p, Quaternion r, float dur, bool keepFrozen)
    {
        Freeze();
        Vector3 p0 = transform.position; Quaternion r0 = transform.rotation;
        for (float t = 0; t < 1f; t += Time.deltaTime / dur)
        {
            float k = Mathf.SmoothStep(0, 1, t);
            transform.SetPositionAndRotation(Vector3.Lerp(p0, p, k), Quaternion.Slerp(r0, r, k));
            yield return null;
        }
        transform.SetPositionAndRotation(p, r);
        if (!keepFrozen) Unfreeze();
    }

    void Freeze()
    {
#if UNITY_6000_0_OR_NEWER
        _rb.linearVelocity = Vector3.zero;
#else
        _rb.velocity = Vector3.zero;
#endif
        _rb.angularVelocity = Vector3.zero; _rb.isKinematic = true;
    }
    void Unfreeze() => _rb.isKinematic = false;
    void StopRoutine() { if (_routine != null) StopCoroutine(_routine); _routine = null; }
}