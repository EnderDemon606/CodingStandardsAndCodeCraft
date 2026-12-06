using UnityEngine;
using UnityEngine.InputSystem;

public class ThrowableObject : MonoBehaviour
{
    // Components
    private Material myMaterial;
    private Animator myAnimator;

    // Adjustable variables
    [SerializeField] private float rotateSpeed;

    // Unadjustable variables
    private float targetZAngle;
    private bool fadeOut;
    private float fadeTime;
    private float fadeDuration;
    private Vector3 targetPos;

    void Start()
    {
        // Subscribe update function
        GameManager.onGameUpdate += OnUpdate;

        // Retrieve components
        myMaterial = GetComponentInChildren<SpriteRenderer>().material;

        // Set values
        fadeOut = false;

        // Retrieve position
        Vector3 myPos = transform.position;

        // Calculate rotation angle
        Vector2 mousePos = Mouse.current.position.ReadValue();
        targetPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector2 rotateDistance = targetPos - myPos;
        targetZAngle = Mathf.Atan2(rotateDistance.y, rotateDistance.x) * Mathf.Rad2Deg;

        // Set rotate values
        if (targetZAngle > 180f) targetZAngle -= 360f;

        // Set correct animation
        myAnimator = GetComponent<Animator>();

        myAnimator.Play("Throw");
    }

    void OnUpdate()
    {
        // Retrieve current angle
        float currentZAngle = transform.rotation.eulerAngles.z;
        if (currentZAngle > 180f) currentZAngle -= 360f;

        // Calculate rotation distance
        float zRotationDistance = targetZAngle - currentZAngle;

        float appliedZRotation = zRotationDistance * rotateSpeed * Time.deltaTime;

        // Apply rotation
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z + appliedZRotation);

        // Check if fade is active
        if (fadeOut)
        {
            fadeTime -= Time.deltaTime;

            if (fadeTime <= 0) DestroyProjectile();

            else
            {
                float progress = fadeTime / fadeDuration;

                myMaterial.SetFloat("_Alpha", progress);
            }
        }
    }

    // Start fade transition
    public void StartFade(float fadeTime)
    {
        fadeOut = true;
        this.fadeTime = fadeTime;
        fadeDuration = fadeTime;
    }

    // Destroy object
    private void DestroyProjectile()
    {
        // Destroy object
        GameManager.DestroyObject(gameObject);
    }

    private void OnDestroy()
    {
        // Unsubscribe from update
        GameManager.onGameUpdate -= OnUpdate;
    }
}