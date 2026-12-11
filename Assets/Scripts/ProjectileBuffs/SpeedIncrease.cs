using UnityEngine;

public class SpeedIncerase : ProjectileBuff
{
    [SerializeField] private float speedAdditive;
    [SerializeField] private float scaleMultiplier;

    protected override void TriggerBuff()
    {
        attachedObject.moveSpeed += speedAdditive;
        attachedObject.transform.localScale *= scaleMultiplier;
    }
}
