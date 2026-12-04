using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;

// Frame time, batches and GC bytes, four labels a second.
// Shown in the Editor and Development Builds only. Assign a TMP_Text for the cleanest readings;
// without one it falls back to OnGUI (which allocates a little itself).
public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    ProfilerRecorder batches, gcAlloc;
    readonly StringBuilder sb = new StringBuilder(96);
    string text = "";
    float elapsed, worst;
    int frames;

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        if (!Debug.isDebugBuild && !Application.isEditor) { if (label) label.enabled = false; return; }

        float dt = Time.unscaledDeltaTime;
        elapsed += dt; frames++;
        if (dt > worst) worst = dt;
        if (elapsed < 0.25f) return;

        sb.Clear();
        sb.Append("Frame ").Append((elapsed / frames * 1000f).ToString("F1")).Append(" ms (worst ")
          .Append((worst * 1000f).ToString("F1")).Append(")\n");
        sb.Append("Batches ").Append(batches.Valid ? batches.LastValue : 0).Append('\n');
        sb.Append("GC ").Append(gcAlloc.Valid ? gcAlloc.LastValue : 0).Append(" B");
        text = sb.ToString();
        if (label) label.text = text;

        elapsed = 0f; frames = 0; worst = 0f;
    }

    void OnGUI()
    {
        if (label != null || (!Debug.isDebugBuild && !Application.isEditor)) return;
        GUI.Label(new Rect(10, 10, 360, 70), text);
    }
}
