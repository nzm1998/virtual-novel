using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoadManager : MonoBehaviour
{
    public GameObject saveLoadPanel;
    public Button[] saveButtons;
    public TextMeshProUGUI saveTitleText;
    public Button prevButton;
    public Button nextButton;
    public Button backButton;
    private bool isSave;
    private int currentPage = 0;
    private int slotsPerPage = 0;
    private int totalSlots = 0;
    public static SaveLoadManager Instance { get; private set; }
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prevButton.onClick.AddListener(OnPrevButtonClicked);
        nextButton.onClick.AddListener(OnNextButtonClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);
        saveLoadPanel.SetActive(false);
    }

    private void OnPrevButtonClicked()
    {
       if (currentPage > 0)
        {
            currentPage--;
            UpdateSaveLoadButtons();
            LoadSaveSlots();
        }
    }

    private void OnNextButtonClicked()
    {
        if ((currentPage + 1) * slotsPerPage < totalSlots)
        {
            currentPage++;
            UpdateSaveLoadButtons();
            LoadSaveSlots();
        }
    }

    private void OnBackButtonClicked()
    {
        saveLoadPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowSaveLoadPanel(bool isSave)
    {
        this.isSave = isSave;
        saveLoadPanel.SetActive(true);
        saveTitleText.text = isSave ? "保存游戏" : "读取游戏";
        UpdateSaveLoadButtons();
        saveLoadPanel.SetActive(true);
        LoadSaveSlots();
    }

    private void LoadSaveSlots()
    {

    }

    void UpdateSaveLoadButtons()
    {
        for(int i = 0; i < slotsPerPage; i++)
        {
            int slotIndex = currentPage * slotsPerPage + i;
            if (slotIndex < totalSlots)
            {
                saveButtons[i].interactable = true;
                saveButtons[i].gameObject.SetActive(true);
                var textComponent = saveButtons[i].GetComponentsInChildren<TextMeshProUGUI>();
                textComponent[0].text = null;
                textComponent[1].text = $"存档 {slotIndex + 1}";
                saveButtons[i].GetComponentInChildren<RawImage>().texture = null;
            }
            else
            {
                saveButtons[i].interactable = false;
               saveButtons[i].gameObject.SetActive(false);
            }
        }

    }
}
