using System;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;
using System.IO;
using UnityEditor.Overlays;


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
    private int slotsPerPage = 4;
    private int totalSlots = 12;
    private System.Action<int> currentAction;
    private System.Action menuAction;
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
            UpdateUI();
        }
    }

    private void OnNextButtonClicked()
    {
        if ((currentPage + 1) * slotsPerPage < totalSlots)
        {
            currentPage++;
            UpdateUI();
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
    public void ShowSavePanel(System.Action<int> saveAction)
    {
        isSave = true;
        currentAction = saveAction;
        saveLoadPanel.SetActive(true);
        saveTitleText.text = "保存游戏";
        UpdateUI();
        LoadSaveSlots();
    }

    public void ShowLoadPanel(System.Action<int> loadAction,System.Action menuAction)
    {
        isSave = false;
        currentAction = loadAction;
        this.menuAction=menuAction;
        saveLoadPanel.SetActive(true);
        saveTitleText.text = "加载游戏";
        UpdateUI();
    }
    private void LoadSaveSlots()
    {

    }

    void UpdateUI()
    {
        for(int i = 0; i < slotsPerPage; i++)
        {
            int slotIndex = currentPage * slotsPerPage + i;
            if (slotIndex < totalSlots)
            {
                UpdateSaveLoadButtons(saveButtons[i], slotIndex);
                LoadStoryAndScreenshot(saveButtons[i],slotIndex);

            }
            else
            {
               saveButtons[i].gameObject.SetActive(false);
            }
        }

    }
    void UpdateSaveLoadButtons(Button button, int slotIndex)
    {
       button.interactable = true;
       button.gameObject.SetActive(true);
        string savePath = GenerateDataPath(slotIndex);
        var fileExists = File.Exists(savePath);
        if  (!isSave  && !fileExists)
        {
            button.interactable=false;
        }
       var text = button.GetComponentsInChildren<TextMeshProUGUI>();
            text[0].text = null;
            text[1].text=slotIndex.ToString()+"empty";
        button.GetComponentInChildren<RawImage>().texture = null;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(()=>OnButtonClicked(button,slotIndex));
    }

    private void OnButtonClicked(Button button, int slotIndex)
    {
        menuAction?.Invoke();
        currentAction?.Invoke(slotIndex);
        if  (isSave)
        {
            LoadStoryAndScreenshot(button,slotIndex);
        }
        else
        {
            GoBack();
        }
    }

    private void GoBack()
    {
       saveLoadPanel.SetActive(false);
    }

    private string GenerateDataPath(int index)
    {
        return Path.Combine(Application.persistentDataPath,Constants.Save_Path,index+Constants.Save_Extension);
    }

    void LoadStoryAndScreenshot(Button button,int slotIndex)
    {
        var savePath = GenerateDataPath(slotIndex);

        if (File.Exists(savePath))
        {
            string jsonData = File.ReadAllText(savePath);
         var saveData = JsonConvert.DeserializeObject<VMManager.SaveData>(jsonData);
                if (saveData.savedScreenshotData!=null)
                {
                Texture2D screenshot = new Texture2D(2, 2);
                screenshot.LoadImage(saveData.savedScreenshotData);
                button.GetComponentInChildren<RawImage>().texture=screenshot;
            }
            if (saveData.savedSpeakingContent != null)
            {
                var textComponts = button.GetComponentsInChildren<TextMeshProUGUI>();
                textComponts[0].text = saveData.savedSpeakingContent;
                textComponts[1].text = File.GetLastWriteTime(savePath).ToString("G");
            }
        }
    
    }
}
