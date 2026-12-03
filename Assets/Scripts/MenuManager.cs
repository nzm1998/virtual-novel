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
    private bool hasStarted = false; // Flag to check if continue is available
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
        startButton.onClick.AddListener(OnStartButtonClicked);
        // loadButton.onClick.AddListener(OnLoadButtonClicked);
        // settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        // exitButton.onClick.AddListener(OnExitButtonClicked);
        continueButton.onClick.AddListener(OnContinueButtonClicked);
    }

    private void OnStartButtonClicked()
    {
hasStarted = true; 
VMManager.Instance.StartGame();
mainMenuPanel.SetActive(false); 
VMManager.Instance.gamePanel.SetActive(true); 

    }

    private void OnContinueButtonClicked()
    {
if(hasStarted)
        {
            mainMenuPanel.SetActive(false); 
            VMManager.Instance.gamePanel.SetActive(true); 
        }
    }
}
