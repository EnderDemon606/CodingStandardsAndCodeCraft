using UnityEngine;

public class SizeIncrease : PlayerBuff
{
    [SerializeField] private float scaleAdditive;
    [SerializeField] private float moveSpeedMultiplier;

    protected override void TriggerBuff(GameObject attachedObject)
    {
        ThrowableObject attachedScript = attachedObject.GetComponent<ThrowableObject>();

        attachedObject.transform.localScale += new Vector3(scaleAdditive, scaleAdditive, 0f);
        attachedScript.moveSpeed *= moveSpeedMultiplier;
    }
}