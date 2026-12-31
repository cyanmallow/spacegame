using System.IO;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    [System.Serializable]
    public class Level
    {
        public int levelNumber;
        public Transform startingPosition, exit;
        public CinemachineCamera levelCamera;
    }

    public Level[] levels;
    [SerializeField] private SwipeMover player;
    int currentLevel;
    bool changing;
    private void Awake()
    {
        Instance = this;
    }
    // choose a level
    public async void PlayLevel(int i)
    {
        if (changing) return;
        Debug.Log("Level" + i);
        await ChangeToLevel(i);
        player.inMenu = false;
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
        player.transform.position = levels[i].startingPosition.position;
        levels[i].levelCamera.Priority = 10;
    }
    private void FinishLevel()
    {
        changing = false;

    }
}
