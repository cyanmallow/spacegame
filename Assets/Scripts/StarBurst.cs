using UnityEngine;

public class StarBurst : MonoBehaviour
{
    public Vector2 spawnArea = new Vector2(8, 6);
    public float minWait = 2f, maxWait = 6f;

    async void Start()
    {
        var ps = GetComponent<ParticleSystem>();
        Vector3 center = transform.position;

        while (true)
        {
            transform.position = center + new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x) / 2,
                Random.Range(-spawnArea.y, spawnArea.y) / 2, 0);

            ps.Play();

            await Awaitable.WaitForSecondsAsync(
                Random.Range(minWait, maxWait), destroyCancellationToken);
        }
    }
}