using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    void Awake()
    {
        GameManager.SubscribeToScene(gameObject);
    }
}