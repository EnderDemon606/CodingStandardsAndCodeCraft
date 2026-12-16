using UnityEngine;

public class SpeedIncerase : PlayerBuff
{
    [SerializeField] private float speedAdditive;
    [SerializeField] private float scaleMultiplier;

    protected override void TriggerBuff(GameObject attachedObject)
    {
        ThrowableObject attachedScript = attachedObject.GetComponent<ThrowableObject>();

        attachedScript.moveSpeed += speedAdditive;
        attachedObject.transform.localScale *= scaleMultiplier;
    }
}