using UnityEngine;
using UnityEngine.InputSystem;

public class ThrowableObject : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private float moveSpeed;
    [SerializeField] private float animationSpeed; // Tied to lifespan
    [SerializeField] private float rotateSpeed;

    // Unadjustable variables
    private float targetZAngle;
    private float fadeTime;
    private float fadeDuration;
    private Vector3 targetPos;

    // Components
    private Material myMaterial;
    private Animator myAnimator;
    private Collider2D myCollider;

    // Projectile state
    enum projectileState
    {
        instantiating,
        throwing,
        fading
    }
    projectileState state;

    // Events
    protected delegate void OnObjectAction();
    protected event OnObjectAction onFadeStart;
    protected event OnObjectAction onThrowStart;


    void Start()
    {
        // Subscribe update function
        GameManager.onGameUpdate += OnUpdate;

        // Retrieve components
        myMaterial = GetComponentInChildren<SpriteRenderer>().material;
        myCollider = GetComponentInChildren<Collider2D>();

        // Set values
        state = projectileState.instantiating;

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

        // Set animation speed
        myAnimator.speed = animationSpeed;

        // Disable hitbox
        myCollider.enabled = false;
    }

    void OnUpdate()
    {
        switch (state)
        {
            case projectileState.instantiating:
                // Rotate object
                RotateToTarget();

                break;
            case projectileState.throwing:
                // Throw object
                OnThrow(moveSpeed);

                break;
            case projectileState.fading:
                // Throw object
                OnThrow(moveSpeed);
                // Fade object
                OnFade();

                break;
        }
    }

    private void RotateToTarget()
    {
        // Retrieve current angle
        float currentZAngle = transform.rotation.eulerAngles.z;
        if (currentZAngle > 180f) currentZAngle -= 360f;

        // Calculate rotation distance
        float zRotationDistance = targetZAngle - currentZAngle;

        float appliedZRotation = zRotationDistance * rotateSpeed * Time.deltaTime;

        // Apply rotation
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + appliedZRotation);
    }

    protected virtual void OnFade()
    {
        // Update fade progress
        fadeTime -= Time.deltaTime;

        if (fadeTime <= 0) DestroyProjectile();

        else
        {
            float progress = fadeTime / fadeDuration;

            myMaterial.SetFloat("_Alpha", progress);
        }
    }

    public void StartFade(float fadeTime)
    {
        // Start fade transition
        state = projectileState.fading;
        this.fadeTime = fadeTime;
        fadeDuration = fadeTime;

        // Trigger event
        if (onFadeStart != null) onFadeStart.Invoke();
    }

    public virtual void StartThrow()
    {
        // Enable movement
        state = projectileState.throwing;

        // Enable hitbox
        myCollider.enabled = true;

        // Trigger event
        if (onThrowStart != null) onThrowStart.Invoke();
    }

    protected virtual void OnThrow(float moveSpeed) { }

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

    public Sprite GetSprite()
    {
        return GetComponentInChildren<SpriteRenderer>().sprite;
    }
}