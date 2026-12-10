using UnityEngine;
using System.Collections.Generic;

public abstract class ProjectileBuff : MonoBehaviour
{
    // Tags
    [SerializeField] private List<ProjectileManager.ThrowableObjectTags> applicableTags;

    // Componets
    protected ThrowableObject attachedObject;

    private void Awake()
    {
        // Retrieve components
        attachedObject = transform.parent.GetComponent<ThrowableObject>();

        TriggerBuff();
    }

    protected abstract void TriggerBuff();

    public List<ProjectileManager.ThrowableObjectTags> GetApplicableTags() { return applicableTags; }
}