using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PuzzleSocket : MonoBehaviour
{
    [SerializeField] ShapeType accepts;
    [SerializeField] Transform snapPoint;
    [SerializeField] Renderer ghost;
    [SerializeField] ParticleSystem burst;
    [SerializeField] Color idle = new Color(1, 1, 1, 0.35f), done = new Color(0.2f, 0.9f, 0.3f, 0.8f);

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    MaterialPropertyBlock _mpb;

    public ShapeType Accepts => accepts;
    public Transform SnapPoint => snapPoint;
    public bool Filled { get; private set; }

    void Awake() { _mpb = new MaterialPropertyBlock(); SetColor(idle); }
    public void MarkFilled(bool playBurst = true) { Filled = true; SetColor(done); if (playBurst && burst) burst.Play(); }
    public void ResetSocket() { Filled = false; SetColor(idle); }
    void SetColor(Color c) { ghost.GetPropertyBlock(_mpb); _mpb.SetColor(BaseColor, c); ghost.SetPropertyBlock(_mpb); }
}