using UnityEngine;
using System.Collections.Generic;

public class CardManager : MonoBehaviour
{
    // Buffs
    [SerializeField] private List<GameObject> buffPrefabs;
    [SerializeField] private List<Sprite> buffCardSprites;

    // Card objects
    private static List<GameObject> cardObjects;

    // Unadjustable variables
    private static bool resumeGame;
    private static float resumeTimer;

    private void Start()
    {
        // Retrieve cards
        cardObjects = GameManager.FindAllSceneObjects("Card");

        // Set values
        if (cardObjects.Count != 0)
            resumeTimer = cardObjects[0].GetComponent<ButtonScript>().GetTransitionSpeed();
        else
            Debug.LogWarning("CardManager: No cards detected in scene objects, subscribe an object with the card tag to scene");
        resumeGame = false;

        // Check if buff cards and sprites align
        if (buffPrefabs.Count != buffCardSprites.Count) Debug.LogError("CardManager: Buff prefabs and sprites not matching, add/remove additional instances");

        // Subscribe events
        GameManager.onSelectUpdate += OnUpdate;
        GameManager.onPlayerLevelUp += ShowMenu;
    }

    private void OnDestroy()
    {
        // Unsubscribe event
        GameManager.onSelectUpdate -= OnUpdate;
    }

    private void OnUpdate()
    {
        if (resumeGame == true)
        {
            resumeTimer -= Time.deltaTime;

            if (resumeTimer <= 0)
            {
                // Change game state
                GameManager.SetGameState(GameManager.GameState.Playing);
                resumeGame = false;
                resumeTimer = cardObjects[0].GetComponent<ButtonScript>().GetTransitionSpeed();

                // Randomize cards
                RandomizeCards();
            }
        }
    }

    public static void ShowCards(bool value)
    {
        foreach (GameObject obj in cardObjects)
        {
            // Show cards
            obj.GetComponent<ButtonScript>().ShowCard(value);
        }
    }

    private void RandomizeCards()
    {
        // Get all available buffs
        List<int> availableBuffIndex = new List<int>();

        for (int i = 0; i < buffPrefabs.Count; i++)
            availableBuffIndex.Add(i);

        // Apply random buffs
        foreach (GameObject obj in cardObjects)
        {
            // Select buff
            int i = Random.Range(0, availableBuffIndex.Count);
            int buffNum = availableBuffIndex[i];

            // Apply buff
            ButtonScript cardScript = obj.GetComponent<ButtonScript>();
            cardScript.SetBuff(buffPrefabs[buffNum], buffCardSprites[buffNum]);

            // Remove buff from selection pool
            availableBuffIndex.RemoveAt(i);
        }
    }

    private void ShowMenu()
    {
        // Change game state
        GameManager.SetGameState(GameManager.GameState.Selecting);

        // Show cards
        ShowCards(true);
    }

    public static void ResumeGame()
    {
        ShowCards(false);

        resumeGame = true;
    }
}