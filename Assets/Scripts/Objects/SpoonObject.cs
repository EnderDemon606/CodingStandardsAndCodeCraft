using UnityEngine;

public class SpoonObject : ThrowableObject
{
    // Components
    private TrailRenderer myTrailRenderer;

    private void Awake()
    {
        // Retrieve components
        myTrailRenderer = GetComponentInChildren<TrailRenderer>();

        myTrailRenderer.enabled = false;

        // Subscribe trail enable function
        onThrowStart += EnableTrail;
    }

    private void EnableTrail() { 

        // Enable trail
        myTrailRenderer.enabled = true;
        onThrowStart -= EnableTrail;
    }

    protected override void OnThrow(float moveSpeed)
    {
        // Apply rotation
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + moveSpeed * -200f * Time.deltaTime);
    }
}