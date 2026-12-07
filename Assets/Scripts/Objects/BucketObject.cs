using UnityEngine;

public class BucketObject : ThrowableObject
{
    protected override void OnThrow(float moveSpeed)
    {
        transform.Find("Renderer").localPosition += Vector3.right * moveSpeed * Time.deltaTime;
    }
}
