using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using Yarn.Unity;

public class VNCommands : MonoBehaviour
{
    public CharacterSpriteController spriteController;

    // sprite commands
    [YarnCommand("sprite")]
    public void Sprite(string character, string emotion)
    {
        spriteController.SetSprite(character, emotion);
        Debug.Log($"sprite called with character: {character}, {emotion}");
    }

    [YarnCommand("show")]
    public void Show(string character)
    {
        spriteController.Show(character);
    }

    [YarnCommand("hide")]
    public void Hide(string character)
    {
        spriteController.Hide(character);
        Debug.Log($"hide: {character}");
    }
}
