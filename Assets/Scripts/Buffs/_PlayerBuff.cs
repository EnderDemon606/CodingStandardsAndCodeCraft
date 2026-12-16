using UnityEngine;
using System.Collections.Generic;

public abstract class PlayerBuff : MonoBehaviour
{
    // Enum
    public enum BuffTarget
    {
        Projectile,
        Player
    }

    // Tags
    [SerializeField] private BuffTarget buffTarget;
    [SerializeField] private List<ProjectileManager.ThrowableObjectTags> applicableTags;

    // Componets
    private GameObject attachedObject;

    private void Awake()
    {
        // Retrieve components
        attachedObject = transform.parent.gameObject;

        TriggerBuff(attachedObject);
    }

    protected abstract void TriggerBuff(GameObject attachedObject);

    public BuffTarget GetBuffTarget() { return buffTarget; }

    public List<ProjectileManager.ThrowableObjectTags> GetApplicableTags() { return applicableTags; }
}