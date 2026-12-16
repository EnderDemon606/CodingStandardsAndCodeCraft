using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public abstract class ThrowableObject : MonoBehaviour
{
    // Tags (infuences what upgrades funtion on the projectile)
    [SerializeField] private List<ProjectileManager.ThrowableObjectTags> tags;

    // Adjustable variables
    [SerializeField] public float moveSpeed;
    [SerializeField] public float animationSpeed; // Tied to lifespan
    [SerializeField] public float rotateSpeed;
    [SerializeField] public bool useOriginalStartPos;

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
    enum ProjectileState
    {
        instantiating,
        throwing,
        fading
    }
    ProjectileState state;

    // Events
    protected delegate void OnObjectAction();
    protected event OnObjectAction onFadeStart;
    protected event OnObjectAction onThrowStart;
    protected event OnObjectAction onHit;


    void Start()
    {
        // Subscribe update function
        GameManager.onGameUpdate += OnUpdate;

        // Retrieve components
        myMaterial = GetComponentInChildren<SpriteRenderer>().material;
        myCollider = GetComponentInChildren<Collider2D>();

        // Set values
        state = ProjectileState.instantiating;

        // Retrieve position
        Vector3 myPos = transform.position;

        // Set renderer position
        if (!useOriginalStartPos) transform.Find("Renderer").localPosition = new Vector3(1f / transform.localScale.x, 0f, 0f);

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

        // Disable hitbox
        myCollider.enabled = false;

        // Setup special projectile properties
        OnSetup();

        // Set animation speed
        if (myAnimator.speed != animationSpeed) myAnimator.speed = animationSpeed;
    }

    protected virtual void OnSetup() { }

    void OnUpdate()
    {
        // Switch states
        switch (state)
        {
            case ProjectileState.instantiating:
                // Rotate object
                RotateToTarget();

                break;
            case ProjectileState.throwing:
                // Throw object
                OnThrow(moveSpeed);

                break;
            case ProjectileState.fading:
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

        float appliedZRotation = zRotationDistance * rotateSpeed * animationSpeed * Time.deltaTime;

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
        state = ProjectileState.fading;
        this.fadeTime = fadeTime / animationSpeed;
        fadeDuration = fadeTime / animationSpeed;

        // Trigger event
        if (onFadeStart != null) onFadeStart.Invoke();
    }

    public virtual void StartThrow()
    {
        // Enable movement
        state = ProjectileState.throwing;

        // Enable hitbox
        myCollider.enabled = true;

        // Trigger event
        if (onThrowStart != null) onThrowStart.Invoke();
    }

    protected abstract void OnThrow(float moveSpeed);

    public void OnHit() { if (onHit != null) onHit.Invoke(); }

    private void DestroyProjectile()
    {
        // Destroy object
        GameManager.DestroyObject(gameObject);
    }

    private void OnDestroy()
    {
        // Unsubscribe from update
        GameManager.onGameUpdate -= OnUpdate;

        OnClassDestroy();
    }

    protected virtual void OnClassDestroy() { }

    public Sprite GetSprite() { return GetComponentInChildren<SpriteRenderer>().sprite; }

    public List<ProjectileManager.ThrowableObjectTags> GetTags() { return tags; }

    public void PauseAnimation(bool pause)
    {
        if (pause) myAnimator.speed = 0;
        else myAnimator.speed = animationSpeed;
    }
}