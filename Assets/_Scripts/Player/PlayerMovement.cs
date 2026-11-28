using UnityEngine;

public class PlayerMovement
{
    private readonly float _moveSpeed = 5f;


    public void Move(Transform transform, Vector2 direction)
    {
        float moveAmount = _moveSpeed * Time.deltaTime;
        float moveX = direction.x * moveAmount;
        float moveZ = direction.y * moveAmount;

        transform.Translate(moveX, 0f, moveZ, Space.World);
    }


    public void Rotate(Transform transform, Vector2 direction)
    {
        if (direction.sqrMagnitude > 0f)
        {
            var lookDirection = new Vector3(direction.x, 0f, direction.y);
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }
}
