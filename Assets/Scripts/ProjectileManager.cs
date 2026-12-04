using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    void Awake()
    {
        GameManager.SubscribeToScene(gameObject);
    }
}
