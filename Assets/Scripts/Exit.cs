using UnityEngine;

public class Exit : MonoBehaviour
{

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        if (collision.gameObject.TryGetComponent(out EntityHealth entityHealth))
        {
            GameManager.Instance.Victory();
        }
    }
}
