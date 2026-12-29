using UnityEngine;

public class ClickableStarSprite : MonoBehaviour
{
    [SerializeField] private int level;
    private void OnMouseDown()
    {
        LevelManager.Instance.PlayLevel(level);
    }
}
