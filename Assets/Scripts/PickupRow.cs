using UnityEngine;

// Lays out a row of pickups from the pool, each 1.1 rad further along its bob.
public class PickupRow : MonoBehaviour
{
    [SerializeField] PickupPool pool;
    [SerializeField] int count = 8;
    [SerializeField] float spacing = 1.5f;
    [SerializeField] float phaseStep = 1.1f;

    void Start()
    {
        if (pool == null) return;
        for (int i = 0; i < count; i++)
            pool.Rent(transform.position + transform.right * (i * spacing), i * phaseStep);
    }
}
