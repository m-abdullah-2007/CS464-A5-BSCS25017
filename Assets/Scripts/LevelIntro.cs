using System.Collections;
using UnityEngine;

// The first two seconds: the sun comes up, the door opens, and the player can already move.
public class LevelIntro : MonoBehaviour
{
    [SerializeField] LevelLighting lighting;
    [SerializeField] DoorController door;      // optional
    [SerializeField] float riseSeconds = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;

    IEnumerator Start()
    {
        if (lighting == null) lighting = FindFirstObjectByType<LevelLighting>();
        if (lighting != null && lighting.Sun != null) StartCoroutine(RiseSun());
        yield return new WaitForSeconds(doorAtSeconds);
        if (door != null) door.SetOpen(true);   // same method the E key uses
    }

    IEnumerator RiseSun()
    {
        Light sun = lighting.Sun;
        float target = lighting.TargetIntensity;
        sun.intensity = 0f;
        for (float t = 0f; t < riseSeconds; t += Time.deltaTime)
        {
            sun.intensity = Mathf.Lerp(0f, target, Mathf.SmoothStep(0f, 1f, t / riseSeconds));
            yield return null;
        }
        sun.intensity = target;
    }
}
