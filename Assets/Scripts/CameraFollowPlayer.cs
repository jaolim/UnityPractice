using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{

    [SerializeField] private Rigidbody2D player;
    [SerializeField] private float smoothSpeed = 5f;

    void Update()
    {
        Vector3 targetPosition = new Vector3(
            player.transform.position.x,
            player.transform.position.y,
            transform.position.z
            );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
            );
    }
}
