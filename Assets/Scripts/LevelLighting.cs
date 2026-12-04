using UnityEngine;
using UnityEngine.SceneManagement;

// Writes the level's look in Awake, from the row for this scene's build index.
public class LevelLighting : MonoBehaviour
{
    [SerializeField] Light sun;

    public Light Sun => sun;
    public float TargetIntensity { get; private set; }

    void Awake()
    {
        if (sun == null) sun = RenderSettings.sun != null ? RenderSettings.sun : FindFirstObjectByType<Light>();

        int index = SceneManager.GetActiveScene().buildIndex;
        var look = LevelLooks.All[index >= 0 && index < LevelLooks.All.Length ? index : 0];

        // Must be Flat first: with Source = Skybox the ambient colour is ignored.
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        if (sun != null)
        {
            sun.color = look.sun;
            sun.intensity = look.intensity;
            TargetIntensity = look.intensity;
        }
    }
}
