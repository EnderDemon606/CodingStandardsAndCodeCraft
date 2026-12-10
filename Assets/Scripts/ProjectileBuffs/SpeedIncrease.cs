using UnityEngine;

public class SpeedIncerase : ProjectileBuff
{
    [SerializeField] private float speedIncrease;
    protected override void TriggerBuff()
    {
        attachedObject.moveSpeed += speedIncrease;
    }
}
