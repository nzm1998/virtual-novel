using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using System;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public Button startButton;
    public Button loadButton;
    public Button settingsButton;
    public Button exitButton;
    public Button continueButton;
    private bool hasStarted = false; 
    public static MenuManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        AddButtonListeners();
    }

    private void AddButtonListeners()
    {
        startButton.onClick.AddListener(ShowInputPanel);
        loadButton.onClick.AddListener(OnLoadButtonClicked);
        settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        // exitButton.onClick.AddListener(OnExitButtonClicked);
        continueButton.onClick.AddListener(OnContinueButtonClicked);
    }

    private void ShowInputPanel()
    {
      InputManager.Instance.ShowInputPanel();
    }

    private void OnSettingsButtonClicked()
    {
        SettingManager.Instance.ShowSettingPanel();
    }

    private void OnLoadButtonClicked()
    {
       VMManager.Instance.ShowLoadPanel(ShowGamePanel);
    }
    private void ShowGamePanel()
    
    {
        mainMenuPanel.SetActive(false);
        VMManager.Instance.gamePanel.SetActive(true);
    }

    public void OnStartButtonClicked()
    {
hasStarted = true; 
VMManager.Instance.StartGame();
ShowGamePanel();

    }

    private void OnContinueButtonClicked()
    {
if(hasStarted)
        {
ShowGamePanel();
        }
    }
}
