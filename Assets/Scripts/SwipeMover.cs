using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class SwipeMover : MonoBehaviour
{
    [SerializeField] private Tilemap walls;
    [SerializeField] private float moveSpeed = 5f;


    Vector2 swipeStart;
    Vector3 target;
    bool moving;
    public bool inMenu = true;


    void Update()
    {
        if (inMenu) { return; }
        if (moving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * Time.deltaTime);
            moving = transform.position != target;
            return; // ignore swipes while sliding
        }

        var pointer = Pointer.current; // mouse or touch
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
            swipeStart = pointer.position.ReadValue();

        if (pointer.press.wasReleasedThisFrame)
        {
            Vector2 swipe = pointer.position.ReadValue() - swipeStart;
            if (swipe.magnitude < 50f) return; // just a tap

            Vector3Int dir;
            if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                dir = swipe.x > 0 ? Vector3Int.right : Vector3Int.left;
            else
                dir = swipe.y > 0 ? Vector3Int.up : Vector3Int.down;

            Slide(dir);
        }
    }

    void Slide(Vector3Int dir)
    {
        Vector3Int cell = walls.WorldToCell(transform.position);
        for (int i = 0; i < 100; i++)
        {
            if (walls.HasTile(cell + dir))
            {
                target = walls.GetCellCenterWorld(cell);
                moving = true;
                return;
            }
            cell += dir;
        }
        Debug.LogWarning($"No wall {dir} of the player. Check the maze and Walls slot.");
    }
}
