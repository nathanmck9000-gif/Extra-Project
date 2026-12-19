using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Players
{
    public class PlayerMovement
    {
        public void Move(Transform transform, Vector2 direction, float moveSpeed)
        {
            float moveAmount = moveSpeed * Time.deltaTime;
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


        public void RotateTowardsPosition(Transform transform, Vector3 targetPosition)
        {
            Vector3 lookDirection = targetPosition - transform.position;

            // Only rotate around the Y axis.
            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            }
        }
    }
}