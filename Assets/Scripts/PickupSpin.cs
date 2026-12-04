using UnityEngine;

// Arithmetic only: no clip, no Animator. 'visual' must be a CHILD of the pickup root.
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] int value = 1;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;   // bobs per second
    public float bobPhase;                    // radians; set per pickup so a row is out of step

    PickupPool pool;
    Vector3 baseLocal;

    public void SetPool(PickupPool owner) => pool = owner;

    void Awake()
    {
        if (visual == null) visual = transform;
        if (pool == null) pool = GetComponentInParent<PickupPool>();
        baseLocal = visual.localPosition;
    }

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = baseLocal + new Vector3(0f, bob, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null) GameManager.Instance.AddScore(value);
        Fx.Pickup(transform.position);

        if (pool != null) pool.Return(this);
        else gameObject.SetActive(false);
    }
}
