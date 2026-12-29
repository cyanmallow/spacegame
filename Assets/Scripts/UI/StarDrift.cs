using UnityEngine;

public class StarDrift : MonoBehaviour
{
    public float radius = 0.2f;   // how far it wanders
    public float speed = 0.5f;    // how fast
    public float tilt = 10f;      // rotation wobble in degrees

    Vector3 startPos;
    float startRot;
    float seed;

    void Start()
    {
        startPos = transform.position;
        startRot = transform.eulerAngles.z;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float t = Time.time * speed;
        float x = Mathf.PerlinNoise(seed, t) - 0.5f;
        float y = Mathf.PerlinNoise(t, seed) - 0.5f;

        transform.position = startPos + new Vector3(x, y) * radius * 2f;
        transform.rotation = Quaternion.Euler(0, 0, startRot + Mathf.Sin(t * 2f + seed) * tilt);
    }
}