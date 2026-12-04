using UnityEngine;

// Receives the Animation Events: Door_Open @0.02 s "door-open", Door_Close @0.58 s "door-shut".
// Keep this on the same GameObject as the Animator.
public class DoorEvents : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip latch;
    [SerializeField] AudioClip thud;

    public void PlaySound(string id)
    {
        if (source == null) return;
        switch (id)
        {
            case "door-open": if (latch) source.PlayOneShot(latch); break;
            case "door-shut": if (thud)  source.PlayOneShot(thud);  break;
        }
    }
}
