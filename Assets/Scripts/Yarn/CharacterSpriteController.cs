using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharacterSpriteController : MonoBehaviour
{
    [System.Serializable]
    public class Character
    {
        public string characterName;
        public Image image;
        public Sprite neutral;
        public Sprite happy;
        public Sprite angry;
    }

    public List<Character> characters;

    Dictionary<string, Character> lookup;

    void Awake()
    {
        lookup = new Dictionary<string, Character>();
        foreach (var c in characters)
        {
            lookup[c.characterName] = c;
        }
    }

    public void SetSprite(string characterName, string emotion)
    {
        if (!lookup.TryGetValue(characterName, out var character))
        {
            Debug.LogWarning($"Character not found: {characterName}");
            return;
        }

        switch (emotion)
        {
            case "neutral":
                character.image.sprite = character.neutral;
                break;
            case "happy":
                character.image.sprite = character.happy;
                break;
            case "angry":
                character.image.sprite = character.angry;
                break;
            default:
                Debug.LogWarning($"Unknown emotion: {emotion}");
                break;
        }
    }

    public void Show(string characterName)
    {
        if (lookup.TryGetValue(characterName, out var character))
        {
            character.image.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"Character not found: {characterName}");
        }
    }
    public void Hide(string characterName)
    {
        if (lookup.TryGetValue(characterName, out var character))
        {
            character.image.gameObject.SetActive(false);
        }
    }
}
