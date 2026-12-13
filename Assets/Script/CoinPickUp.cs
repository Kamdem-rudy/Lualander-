using UnityEngine;

public class CoinPickUp : MonoBehaviour
{
    public void SelfDestroy()
    {
        Destroy(gameObject);
    }
}
