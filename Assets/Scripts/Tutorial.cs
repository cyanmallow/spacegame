using UnityEngine;
using Yarn.Unity;

public class Tutorial : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string startNode;

    const string TutorialKey = "TutorialDone";

    void Start()
    {
        bool done = PlayerPrefs.GetInt(TutorialKey, 0) == 1;
        OpenTutorial();
    }

    public void CompleteTutorial()
    {
        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();

        // move to main menu
        Debug.Log("Pretend that this is main menu!");
    }

    private async void OpenTutorial()
    {
        // scene at start
        await dialogueRunner.RunDialogue(startNode);
        // tutorial stage
        LevelManager.Instance.PlayLevel(0);
    }
}