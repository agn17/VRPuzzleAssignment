using Oculus.Interaction.Feedback;
using System;
using System.Collections;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [SerializeField] PuzzleObject[] objects;
    [SerializeField] PuzzleSocket[] sockets;
    [SerializeField] DoorController door;
    [SerializeField] AudioSource voice;
    [SerializeField] AudioClip instructionClip;

    public event Action<int, int> ProgressChanged;   // remaining, total
    public event Action<float> TimeChanged;
    public event Action<string> ErrorRaised;
    public event Action Completed;
    public event Action Restarted;

    int _placed; float _elapsed; Coroutine _timer;
    readonly WaitForSeconds _one = new WaitForSeconds(1f);

    void Awake() => Instance = this;

    void Start()
    {
        LoadProgress();
        ProgressChanged?.Invoke(objects.Length - _placed, objects.Length);
        TimeChanged?.Invoke(_elapsed);
        if (_placed == objects.Length) { door.Open(); Completed?.Invoke(); }
        else if (voice && instructionClip) voice.PlayOneShot(instructionClip);   // bonus
    }

    public void NotifyFirstGrab()
    {
        if (_timer == null && _placed < objects.Length) _timer = StartCoroutine(Tick());
    }

    IEnumerator Tick()
    {
        while (true) { yield return _one; _elapsed++; TimeChanged?.Invoke(_elapsed); }
    }

    public void TryPlace(PuzzleObject obj, PuzzleSocket socket)
    {
        if (socket.Filled || socket.Accepts != obj.Shape)
        {
            ErrorRaised?.Invoke($"Wrong placement! The {obj.Shape} doesn't fit the {socket.Accepts} socket.");
            FeedbackManager.Instance.Wrong();
            obj.ReturnHome();
            return;
        }
        obj.SnapTo(socket.SnapPoint);
        socket.MarkFilled();
        FeedbackManager.Instance.Place(socket.SnapPoint.position);
        _placed++;
        SaveProgress();
        ProgressChanged?.Invoke(objects.Length - _placed, objects.Length);
        if (_placed == objects.Length) Complete();
    }

    void Complete()
    {
        if (_timer != null) StopCoroutine(_timer); _timer = null;
        door.Open();
        FeedbackManager.Instance.Complete();
        Completed?.Invoke();
    }

    // Wrist menu / dashboard buttons
    public void ResetObjects() { foreach (var o in objects) if (!o.IsPlaced) o.ReturnHome(); }

    public void RestartTask()
    {
        if (_timer != null) StopCoroutine(_timer); _timer = null;
        _elapsed = 0; _placed = 0;
        foreach (var s in sockets) s.ResetSocket();
        foreach (var o in objects) o.ResetFull();
        door.Close();
        PlayerPrefs.DeleteKey("elapsed");
        foreach (var o in objects) PlayerPrefs.DeleteKey("placed_" + o.Shape);
        ProgressChanged?.Invoke(objects.Length, objects.Length);
        TimeChanged?.Invoke(0);
        Restarted?.Invoke();
    }

    void SaveProgress()
    {
        foreach (var o in objects) PlayerPrefs.SetInt("placed_" + o.Shape, o.IsPlaced ? 1 : 0);
        PlayerPrefs.SetFloat("elapsed", _elapsed);
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        _elapsed = PlayerPrefs.GetFloat("elapsed", 0);
        foreach (var o in objects)
        {
            if (PlayerPrefs.GetInt("placed_" + o.Shape, 0) != 1) continue;
            foreach (var s in sockets)
                if (s.Accepts == o.Shape) { o.SnapTo(s.SnapPoint, true); s.MarkFilled(false); _placed++; }
        }
    }

    void OnApplicationPause(bool paused) { if (paused) SaveProgress(); }
}