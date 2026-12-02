using UnityEngine;

public class HandVisualToggle : MonoBehaviour
{
    [SerializeField] GameObject[] handVisualRoots;   // the objects holding HandVisual / hand meshes
    bool _on = true;
    public void Toggle() { _on = !_on; foreach (var g in handVisualRoots) g.SetActive(_on); }
}