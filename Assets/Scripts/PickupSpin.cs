using UnityEngine;

// Arithmetic only: no clip, no Animator. 'visual' must be a CHILD of the pickup root.
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;   // bobs per second
    public float bobPhase;                    // radians; set per pickup so a row is out of step

    Vector3 baseLocal;

    void Awake()
    {
        if (visual == null) visual = transform;
        baseLocal = visual.localPosition;
    }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = baseLocal + new Vector3(0f, bob, 0f);
    }
}
