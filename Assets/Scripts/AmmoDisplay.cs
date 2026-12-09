using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoDisplay : MonoBehaviour
{
    // Image object prefab
    [SerializeField] private GameObject imagePrefab;

    // Empty ammo sprite
    [SerializeField] private Sprite emptyShellSprite;

    // Adjustable variables
    [SerializeField] private Vector2 listOffset;
    [SerializeField] private float listSpacing;

    // Display object list
    private List<Image> displayImages;

    void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Set list
        displayImages = new List<Image>();
    }

    private void OnDestroy()
    {
        // Unsubscribe from scene
        GameManager.UnsubscribeToScene(gameObject);
    }

    public void SetMaxAmmo(int maxAmmo)
    {
        // Loop list
        for (int i = 0; i < maxAmmo; i++)
        {
            // Instantiate object
            GameObject displayObject = GameManager.InstantiateObject(imagePrefab, transform, Vector3.zero, transform.rotation);

            // Set object position
            Vector2 pos = listOffset;
            pos.y -= listSpacing * i;
            displayObject.GetComponent<RectTransform>().anchoredPosition = pos;

            // Add object to list
            displayImages.Add(displayObject.GetComponent<Image>());
        }
    }

    public void ReloadDisplay(List<Sprite> spriteList)
    {
        // Apply images
        for (int i = 0; i < displayImages.Count; i++)
        {
            if (spriteList.Count > i)
                displayImages[i].sprite = spriteList[i];
            else
                displayImages[i].sprite = emptyShellSprite;
        }
    }
}