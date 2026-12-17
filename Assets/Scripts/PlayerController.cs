using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Tilemap ground;
    [SerializeField] private Tilemap obstacles;
    [SerializeField] private float moveSpeed = 5f;

    private PlayerActions playerActions;
    private Vector3 targetPosition;

    private void Awake()
    {
        playerActions = new PlayerActions();
        targetPosition = transform.position;
    }

    private void OnEnable() => playerActions.Enable();
    private void OnDisable() => playerActions.Disable();

    private void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (transform.position != targetPosition) return;

        Vector2 direction = GetDirection();
        if (direction != Vector2.zero && CanMove(direction))
        {
            targetPosition += (Vector3)direction;
            TimeEvents.AdvanceTime(1);
        }
    }

    private Vector2 GetDirection()
    {
        Vector2 input = playerActions.Actions.Movement.ReadValue<Vector2>();

        if (input.magnitude < 0.5f) return Vector2.zero;

        if (Mathf.Abs(input.x) >= Mathf.Abs(input.y))
            return new Vector2(Mathf.Sign(input.x), 0f);

        return new Vector2(0f, Mathf.Sign(input.y));
    }

    private bool CanMove(Vector2 direction)
    {
        Vector3Int gridPosition = ground.WorldToCell(targetPosition + (Vector3)direction);
        return ground.HasTile(gridPosition) && !obstacles.HasTile(gridPosition);
    }
}