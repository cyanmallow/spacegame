using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UIElements;
using System;

public class MenuCameras : MonoBehaviour
{
    public CinemachineCamera planetCam, starCam, playerCam;

    // main menu's start btn
    UIDocument uIDocument;
    private Button startButton;

    void Start()
    {
        uIDocument = GetComponent<UIDocument>();
        startButton = uIDocument.rootVisualElement.Q<Button>("StartButton");
        startButton.clicked += OnStartButtonClicked;


        // show main menu at first
        Show(planetCam);
    }

    private async void OnStartButtonClicked()
    {
        // change to star cam
        await ScreenFader.Instance.FadeThrough(() => Show(starCam));
    }

    public void Play() => Show(playerCam);   // call while the screen is black

    void Show(CinemachineCamera cam)
    {
        planetCam.Priority = 0;
        starCam.Priority = 0;
        playerCam.Priority = 0;
        cam.Priority = 10;
    }
}