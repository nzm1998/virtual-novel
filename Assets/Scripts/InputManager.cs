using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject inputPanel;
    public Button confirmButton;
    public TMP_InputField tMP_InputField;
    public static InputManager Instance{ get; private set; }
    private void Awake() {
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
        confirmButton.GetComponentInChildren<TextMeshProUGUI>().text = "确认";
        confirmButton.onClick.AddListener(OnConfirm);
        inputPanel.SetActive(false);
    }

    private void OnConfirm()
    {
        string playerName = tMP_InputField.text.Trim();
        if (isInvalidName(playerName))
            return;
        PlayerData.Instance.playerName = playerName;
        inputPanel.SetActive(false);
        MenuManager.Instance.OnStartButtonClicked();
    }

    private bool isInvalidName(string playerName)
    {
        return string.IsNullOrEmpty(playerName);
    }

    // Update is called once per frame
    public void ShowInputPanel()
    {
        inputPanel.SetActive(true);
    }
}
