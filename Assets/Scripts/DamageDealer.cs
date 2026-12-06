using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] float _dps;
    [SerializeField] AudioClip _damageSound;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collision with non-player detected");
            return;
        }
        if(collision.gameObject.TryGetComponent(out EntityHealth entityHealth))
        {
            Debug.Log("Collision with player detected.");
            entityHealth.LoseHealth(Time.fixedDeltaTime * _dps);
        }
    }
}
