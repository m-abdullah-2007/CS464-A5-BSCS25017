using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// The script owns WHEN the door moves. The clips own HOW (ease, overshoot, swing).
[RequireComponent(typeof(Animator))]
public class DoorController : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Transform player;
    [SerializeField] float closeDelay = 1.5f;
    [SerializeField] float range = 3f;

    Animator animator;
    float leftAt = -1f;

    public bool IsOpen { get; private set; }

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (player == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    // The only place that writes the parameter: E key, a lever, the level intro.
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (player == null) return;

        bool near = (player.position - transform.position).sqrMagnitude <= range * range;
        if (near && PressedE()) SetOpen(!IsOpen);

        if (!IsOpen) return;
        if (near) { leftAt = -1f; return; }
        if (leftAt < 0f) leftAt = Time.time;
        else if (Time.time - leftAt >= closeDelay) SetOpen(false);
    }

    static bool PressedE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}
