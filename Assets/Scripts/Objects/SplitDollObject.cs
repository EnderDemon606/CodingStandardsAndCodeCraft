using UnityEngine;

public class SplitDollObject : ThrowableObject
{
    // Prefabs
    [SerializeField] private GameObject subObjectPrefab;

    // Adjustable variables
    [SerializeField] private float scaleMultiplier; // Multiplies scale each split
    [SerializeField] private float minScale; // Destroys projectile instead of splitting when scale is lower than min scale

    // Unadjustable variables
    private int iteration;

    protected override void OnSetup()
    {
        // Subscribe to hit event
        onHit += SplitProjectile;
    }

    protected override void OnClassDestroy()
    {
        onHit -= SplitProjectile;
    }

    protected override void OnThrow(float moveSpeed)
    {
        transform.Find("Renderer").localPosition += Vector3.right * moveSpeed * Time.deltaTime;
    }

    private void SplitProjectile()
    {
        // Create extra projectiles
        iteration++;
        float objScale = transform.localScale.x * Mathf.Pow(scaleMultiplier, iteration);

        if (objScale >= minScale)
        {
            CreateSubProjectile(90f);
            CreateSubProjectile(-90f);
        }

        // Delete current projectile
        GameManager.DestroyObject(gameObject);
    }

    private void CreateSubProjectile(float direction)
    {
        // Get direction
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        Quaternion rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + direction);

        // Instantiate object
        GameObject obj = GameManager.InstantiateObject(subObjectPrefab, transform.parent, transform.GetChild(0).position, rotation);

        // Apply buffs
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (child.name != "Renderer")
                Instantiate(transform.GetChild(i).gameObject, Vector3.zero, transform.rotation, obj.transform);
        }

        // Set size
        obj.GetComponent<SplitDollObject>().SetIteration(iteration);
        obj.transform.localScale *= Mathf.Pow(scaleMultiplier, iteration);
    }

    public void SetIteration(int iteration)
    {
        this.iteration = iteration;
    }
}