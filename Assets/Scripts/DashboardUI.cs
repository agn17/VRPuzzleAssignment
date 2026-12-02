using TMPro;
using UnityEngine;

public class DashboardUI : MonoBehaviour
{
    [SerializeField] PuzzleManager manager;
    [SerializeField] TMP_Text remainingText, timerText, errorText;
    [SerializeField] UIFader errorPanel, completedPanel;

    void Start()
    {
        manager.ProgressChanged += (rem, tot) => remainingText.text = $"Objects Remaining: {rem}/{tot}";
        manager.TimeChanged += t => timerText.text = $"{(int)t / 60:00}:{(int)t % 60:00}";
        manager.ErrorRaised += msg => { errorText.text = msg; errorPanel.Flash(); };
        manager.Completed += () => completedPanel.Show();
        manager.Restarted += () => completedPanel.Hide();
    }
    // Buttons: OnClick ? manager.ResetObjects / manager.RestartTask
}