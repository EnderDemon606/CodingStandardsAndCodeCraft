using UnityEngine;

public class SizeIncrease : ProjectileBuff
{
    [SerializeField] private float scaleAdditive;
    [SerializeField] private float animationSpeedMultiplier;

    protected override void TriggerBuff()
    {
        attachedObject.transform.localScale += new Vector3(scaleAdditive, scaleAdditive, 0f);
        attachedObject.animationSpeed *= animationSpeedMultiplier;
    }
}