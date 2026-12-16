using UnityEngine;

public class ReloadSpeedIncrease : PlayerBuff
{
    [SerializeField] private float reloadCooldownMultiplier;
    [SerializeField] private float sizeIncreaseAdditive;

    protected override void TriggerBuff(GameObject attachedObject)
    {
        // Multiply reload cooldown
        ProjectileManager projectileManager = GameManager.FindSceneObject("ProjectileManager").GetComponent<ProjectileManager>();
        projectileManager.SetReloadCooldown(projectileManager.GetReloadCooldown() * reloadCooldownMultiplier);

        // Add size
        attachedObject.transform.localScale += new Vector3(sizeIncreaseAdditive, sizeIncreaseAdditive, 0f);
    }
}