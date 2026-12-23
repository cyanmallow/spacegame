using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelManager : MonoBehaviour
{
    [System.Serializable]
    public class Level
    {
        public int levelNumber;
        public Tilemap currentWalls;
        public Transform startingPosition, exit, cameraPoint;
    }

    public Level[] levels;
    [SerializeField] private SwipeMover player;
    public Transform planetPoint, starPoint;

    int currentLevel;
    bool changing;
    bool inMenu;
    [SerializeField] private CanvasGroup fade;

    private void Update()
    {
        
    }
    // view all levels
    public async void LookUp() => await MoveCameraTo(starPoint.position);

    private async Task MoveCameraTo(Vector3 to)
    {
        Transform cam = Camera.main.transform;
        Vector3 from = cam.position;

        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            cam.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
            await Awaitable.NextFrameAsync(destroyCancellationToken);
        }
        cam.position = to;
    }

    // choose a level
    public async void PlayLevel(int i)
    {
        if (changing) return;
        inMenu = false;
        await ChangeToLevel(i);
    }
    private async Awaitable ChangeToLevel(int i)
    {
        changing = true;
        player.enabled = false;
        await Fade(1);
        Load(i);
        await Fade(0);
        player.enabled = true;
        changing = false;
    }
    private void Load(int i)
    {
        currentLevel = i;
        player.walls = levels[i].currentWalls;
        player.transform.position = levels[i].startingPosition.position;
        Camera.main.transform.position = levels[i].cameraPoint.position;
    }

    // fade effect
    private async Awaitable Fade(float to)
    {
        while (fade.alpha != to)
        {
            fade.alpha = Mathf.MoveTowards(fade.alpha, to, Time.deltaTime * 2);
            await Awaitable.NextFrameAsync(destroyCancellationToken);
            // kinda not needed, since im never destroying level manager
        }
    }
}
