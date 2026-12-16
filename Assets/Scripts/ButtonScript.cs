using UnityEngine;
using UnityEngine.UIElements;

public class ButtonScript : MonoBehaviour
{
    // Adjustable vaiables
    [SerializeField] private float transitionSpeed;

    // Prefabs
    [SerializeField] private GameObject buffPrefab;

    // Unadjustable variables
    [SerializeField] private bool isEnabled;

    // Components
    private BoxCollider2D myCollider;
    private SpriteRenderer myRenderer;
    private Material myMaterial;

    private void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Subscribe events
        InputManager.onCardSelect += OnInputPressed;
        GameManager.onSelectUpdate += OnUpdate;

        // Get components
        myCollider = GetComponent<BoxCollider2D>();
        myRenderer = GetComponent<SpriteRenderer>();
        myMaterial = myRenderer.material;

        // Set alpha
        myMaterial.SetFloat("_Alpha", 0f);

    }

    private void OnDestroy()
    {
        // Unsubscribe events
        InputManager.onCardSelect -= OnInputPressed;
        GameManager.onSelectUpdate -= OnUpdate;
    }

    private void OnUpdate()
    {
        // Transition
        float matAlpha = myMaterial.GetFloat("_Alpha");

        if (isEnabled && matAlpha < 1)
        {
            matAlpha += Time.deltaTime * transitionSpeed;
            if (matAlpha > 1) matAlpha = 1;
            myMaterial.SetFloat("_Alpha", matAlpha);
        }
        else if (!isEnabled && matAlpha > 0)
        {
            matAlpha -= Time.deltaTime * transitionSpeed;
            if (matAlpha > 1) matAlpha = 1;
            myMaterial.SetFloat("_Alpha", matAlpha);
        }
    }

    private void OnInputPressed()
    {
        if (myCollider.enabled == true)
        {
            // Get mouse position
            Vector2 mousePos = InputManager.GetMousePos();

            // Get collider bounds
            Vector2 colliderPos = new Vector2(transform.position.x, transform.position.y) + myCollider.offset;
            Vector2 colliderSize = new Vector2(myCollider.size.x / 2f, myCollider.size.y / 2f);

            // Check if mouse is within collider
            if (mousePos.x < colliderPos.x + colliderSize.x &&
                mousePos.x > colliderPos.x - colliderSize.x &&
                mousePos.y < colliderPos.y + colliderSize.y &&
                mousePos.y > colliderPos.y - colliderSize.y) OnCardClick();
        }
    }

    private void OnCardClick() 
    { 
        // Add buff
        GameManager.AddBuff(buffPrefab);

        // Resume game
        CardManager.ResumeGame();
    }

    public void ShowCard(bool value) 
    {
        myCollider.enabled = value;
        isEnabled = value;
    }

    public void SetBuff(GameObject buff, Sprite sprite)
    {
        buffPrefab = buff;
        myRenderer.sprite = sprite;
    }

    public float GetTransitionSpeed() { return transitionSpeed; }
}
