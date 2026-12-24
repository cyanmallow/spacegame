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
    //public Transform planetPoint, starPoint;

    int currentLevel;
    bool changing;

    // choose a level
    public async void PlayLevel(int i)
    {
        if (changing) return;
        await ChangeToLevel(i);
    }
    private async Awaitable ChangeToLevel(int i)
    {
        changing = true;
        player.enabled = false;
        await ScreenFader.Instance.FadeThrough(() => Load(i)); 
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
}
