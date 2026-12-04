using UnityEngine;

// A lamp that breathes: Perlin noise is smooth and repeatable, Random.value jitters.
[RequireComponent(typeof(Light))]
public class LampBreath : MonoBehaviour
{
    [SerializeField] float amount = 0.15f;   // +/- fraction of base intensity
    [SerializeField] float speed = 0.8f;

    Light lamp;
    float baseIntensity, seed;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        lamp.intensity = baseIntensity * (1f + noise * amount);
    }
}
