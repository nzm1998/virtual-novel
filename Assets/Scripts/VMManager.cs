using UnityEngine;
using static UnityEngine.Debug;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using static Constants;
using System;
using UnityEngine.EventSystems;
using Newtonsoft.Json;
using UnityEditor.Overlays;
using Unity.VisualScripting;
public class VMManager : MonoBehaviour
{
    private string storyPath = Constants.Story_Path+ Constants.Default_Story_File + Constants.Story_Extension;
    private List<ExcelReader.ExcelData> storyData;
    private int currentLineIndex = 0;
    public TMPro.TextMeshProUGUI characterNameText;
    public TMPro.TextMeshProUGUI dialogueLineText;
    public TypewritterEffect typewritterEffect;
    public Image image;
    public AudioSource audioSource;
    public Image backgroundImage;
    public AudioSource backgroundAudioSource;
    public Image character1Image;
    public Image character2Image;
    public GameObject choicePanel;
    public Button choiceButton1;
    public Button choiceButton2;
    public GameObject buttomButton;
    public Button autoPlayButton;
    public Button skipButton;
    public Button saveButton;
    public Button loadButton;
    private bool isSkipMode = false;
    private bool isAutoPlay = false;
    private int maxReachedLineIndex; 
    private string currentStoryFileName;
    public GameObject gamePanel;
    public Button setting;
    public Button history;
    public Button home;
    public Button close;
    public GameObject dialoguePanel;
    public GameObject BottomButtonPanel;
    public ScreenShotter screenShotter;
    private string saveFolderPath;
    private byte[] screenShotData;
    private string currentSpeakingContent;
    private readonly string defaultStoryFileName = Constants.Default_Story_File;
    private readonly int defaultStartLine = 0;
    private bool isSkip = false;
    private bool isLoad = false;
    private Dictionary<string, int> maxReachedLineIndexDict = new Dictionary<string, int>();
    private LinkedList<string> historyRecord=new LinkedList<string>();

    public static VMManager Instance { get; private set; }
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
        BottomButtonAddListener();
        gamePanel.SetActive(false);
        InitSaveFolder();
    }

    private void InitSaveFolder()
    {
      saveFolderPath = Path.Combine(Application.persistentDataPath, Constants.Save_Path);
        if (!Directory.Exists(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
        }
    }

    public void StartGame()
    {
        initAndLoadStory(defaultStoryFileName,defaultStartLine);
    }
    // Update is called once per frame
    void Update()
    {
          if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
              return;
        if ((Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space))&& gamePanel.activeSelf && !MenuManager.Instance.mainMenuPanel.activeSelf
        && !SaveLoadManager.Instance.saveLoadPanel.activeSelf
        &&!HistoryManager.Instance.histroyScrollView.activeSelf)
        {
            if(!dialoguePanel.activeSelf)
            {
                OpenUI();
            }
             if (!IsHittingBottomButton())
                {
                DisplayNextLine();
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (dialoguePanel.activeSelf)
                {
                    CloseUI();
                }
                else
                {
                    OpenUI();
                }
            }
            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
            {
                Debug.Log("按下crtl");
                CrtlSkip();
            }
        }
       
    }

    private void CrtlSkip()
    {
        typingSpeed = Constants.skipModeTypingSpeed;
        StartCoroutine(SkipWhilePressingCrtl());
    }
    private IEnumerator SkipWhilePressingCrtl()
    {
        while(Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            DisplayNextLine();
            yield return new WaitForSeconds(Constants.waitingTime);
        }
    }

    void initAndLoadStory(string storyFileName,int lineNumber)
    {
        init(lineNumber);
        LoadStoryFromFile(storyFileName);
        if  (isLoad)
        {
            RecoverLastBackgroundAndAction();
            isLoad=false;
        }
        DisplayNextLine();
    }

    private void RecoverLastBackgroundAndAction()
    {
        var data = storyData[currentLineIndex];
        if (data.lastBackgroundImage != null && data.lastBackgroundImage != "")
        {
            UpdateBackgroundImage(data.lastBackgroundImage);
        }
         if (data.lastBackgroundMusic != null && data.lastBackgroundMusic != "")
        {
            UpdateBackgroundAudio(data.lastBackgroundImage);
        }
        if (data.Character1Action != "appearAt" && data.Character1ImagePath != null && data.Character1ImagePath != "")
        {
            HandleCharacterAction("apperaAt",data.Character1ImagePath,character1Image,data.lastCoordinateX1);
        }
         if (data.Character2Action != "appearAt" && data.Character2ImagePath != null && data.Character2ImagePath != "")
        {
            HandleCharacterAction("apperaAt",data.Character2ImagePath,character2Image,data.lastCoordinateX2);
        }
    }

    void init(int lineNumber)
    {
       image.gameObject.SetActive(false);
       backgroundImage.gameObject.SetActive(false);
       character1Image.gameObject.SetActive(false);
        character2Image.gameObject.SetActive(false);
        choicePanel.SetActive(false);
        currentLineIndex = lineNumber;
    }
    void LoadStoryFromFile(string storyFileName)
    {
        currentStoryFileName = storyFileName;
        var path = Constants.Story_Path + storyFileName + Constants.Story_Extension;
        storyData = ExcelReader.ReadExcel(path); // Implement the logic to load the story from the specified file path

        if (storyData == null || storyData.Count == 0)
        {
            Debug.LogError("Failed to load story data from file: " + path);
        }  // You can use Unity's file I/O methods or any other method to read the file
        if (maxReachedLineIndexDict.ContainsKey(storyFileName))
        {
            maxReachedLineIndex = maxReachedLineIndexDict[storyFileName];
        }
        else
        {
            maxReachedLineIndex = 0;
            maxReachedLineIndexDict[storyFileName] = maxReachedLineIndex;
        }
    }
    void DisplayNextLine()
    {
       if(currentLineIndex > maxReachedLineIndex)
        {
            maxReachedLineIndex = currentLineIndex;
            maxReachedLineIndexDict[currentStoryFileName] = maxReachedLineIndex;
        }
       if (currentLineIndex == storyData.Count - 1)
        {
           if(isAutoPlay)
            {
                isAutoPlay = false;
                autoPlayButton.GetComponentInChildren<TextMeshProUGUI>().text = "auto播放";
            }
           if (storyData[currentLineIndex].CharacterName == Constants.EndofStory)
            {
                Debug.Log("End of story reached.");
                return;
            }
            if (storyData[currentLineIndex].CharacterName == Constants.Choice)
            {
                ShowChoice();
                return;
            }
        }
       if (currentLineIndex >= storyData.Count)
        {
            Debug.Log("End of story reached.");
            return;
        }

      if(typewritterEffect.IsTyping())
        {
            typewritterEffect.CompleteTyping();
        }
        else
        {
        DisplayThisLine();
        }
    }
    void DisplayThisLine()
    {
        var currentContent = storyData[currentLineIndex];
        currentLineIndex++;
        string playerName = PlayerData.Instance.playerName;
        currentSpeakingContent = currentContent.DialogueLine.Replace("[Name]",playerName);
        characterNameText.text = currentContent.CharacterName.Replace("[Name]",playerName);
        dialogueLineText.text = currentContent.DialogueLine.Replace("[Name]",playerName);
        typewritterEffect.StartTyping(currentSpeakingContent);
        RecordHistory(characterNameText.text,currentSpeakingContent);
        if(currentContent.avatarImagePath != null && currentContent.avatarImagePath != "")
        {
            UpdateImage(currentContent.avatarImagePath);
        }
        else
        {
            image.gameObject.SetActive(false); // Hide the image if no path is provided
        }
        if(currentContent.audioFilePath != null && currentContent.audioFilePath != "")
        {
            UpdateAudio(currentContent.audioFilePath);
        }
        else
        {
            audioSource.Stop(); // Stop the audio if no path is provided
        }
        if(currentContent.BackgroundImagePath != null && currentContent.BackgroundImagePath != "")
        {
            UpdateBackgroundImage(currentContent.BackgroundImagePath);
        }
        if(currentContent.BackgroundAudioPath != null && currentContent.BackgroundAudioPath != "")
        {
            UpdateBackgroundAudio(currentContent.BackgroundAudioPath);
        }
        if(currentContent.Character1Action != null && currentContent.Character1Action != "")
        {
            HandleCharacterAction(currentContent.Character1Action, currentContent.Character1ImagePath,character1Image, currentContent.X1);
        }
        if(currentContent.Character2Action != null && currentContent.Character2Action != "")
        {
            HandleCharacterAction(currentContent.Character2Action, currentContent.Character2ImagePath,character2Image, currentContent.X2);
        }
    }
    void UpdateImage(string imagePath)
    {
        string imageFilePath = Constants.Image_Path + imagePath;
        Sprite sprite = Resources.Load<Sprite>(imageFilePath);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.gameObject.SetActive(true); // Show the image if a valid path is provided
        }
        else
        {
            Debug.LogError("Failed to load sprite from path: " + imagePath);
        }
    }
    void UpdateAudio(string audioPath)
    {
        string audioFilePath = Constants.Audio_Path + audioPath;
        AudioClip clip = Resources.Load<AudioClip>(audioFilePath);
        if (clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
        else
        {
            Debug.LogError("Failed to load audio clip from path: " + audioPath);
        }
    }
    void UpdateBackgroundImage(string imagePath)
    {
        string imageFilePath = Constants.BackgroundImage_Path + imagePath;
        Sprite sprite = Resources.Load<Sprite>(imageFilePath);
        if (sprite != null)
        {
            backgroundImage.sprite = sprite;
            backgroundImage.gameObject.SetActive(true); // Show the background image if a valid path is provided
        }
        else
        {
            Debug.LogError("Failed to load background sprite from path: " + imagePath);
        }
    }
    void UpdateBackgroundAudio(string audioPath)
    {
        string audioFilePath = Constants.Audio_Path + audioPath;
        AudioClip clip = Resources.Load<AudioClip>(audioFilePath);
        if (clip != null)
        {
            backgroundAudioSource.clip = clip;
            backgroundAudioSource.Play();
        }
        else
        {
            Debug.LogError("Failed to load background audio clip from path: " + audioPath);
        }
}
void HandleCharacterAction(string action,string imageFileName,Image characterImage, string xPosition)
    {
        if (action == Constants.Appear_At)
        {
            string imagePath = Constants.CharacterImage_Path+imageFileName;
            UpdateCharacterImage(imagePath,characterImage);
            float xPos = float.Parse(xPosition);
            characterImage.rectTransform.anchoredPosition = new Vector2(xPos, characterImage.rectTransform.anchoredPosition.y);
            characterImage.gameObject.SetActive(true);
            characterImage.DOFade(1f, (isLoad?0:Constants.Duration)).From(0f); // Fade in the character image
        }
        else if (action == Constants.Disappear)
        {
           characterImage.DOFade(0f, Constants.Duration).OnComplete(() => characterImage.gameObject.SetActive(false)); // Fade out the character image and then deactivate it
        }
        else if (action == Constants.Move_To)
        {
            float xPos = float.Parse(xPosition);
            characterImage.rectTransform.DOAnchorPosX(xPos, Constants.Duration);
        }
    }
    void UpdateCharacterImage(string imagePath,Image characterImage)
    {
        Sprite sprite = Resources.Load<Sprite>(imagePath);
        if (sprite != null)
        {
            characterImage.sprite = sprite;
        }
        else
        {
            Debug.LogError("Failed to load character sprite from path: " + imagePath);
        }
    }
    void ShowChoice()
    {
        var currentContent = storyData[currentLineIndex];
        choicePanel.SetActive(true);
        choiceButton1.onClick.RemoveAllListeners();
        choiceButton2.onClick.RemoveAllListeners();
        choiceButton1.GetComponentInChildren<TextMeshProUGUI>().text = currentContent.DialogueLine; // Assuming the dialogue line contains the text for choice 1
        choiceButton1.onClick.AddListener(() => initAndLoadStory(currentContent.avatarImagePath,defaultStartLine)); // Assuming Character1ImagePath contains the story file name for choice 1
        choiceButton2.GetComponentInChildren<TextMeshProUGUI>().text = currentContent.audioFilePath; // Assuming the audio file path contains the text for choice 2
        choiceButton2.onClick.AddListener(() => initAndLoadStory(currentContent.BackgroundImagePath,defaultStartLine)); // Assuming BackgroundImagePath contains the story file name for choice 2
}
bool IsHittingBottomButton()
    {
        // Check if the mouse click is over the bottom button
        return RectTransformUtility.RectangleContainsScreenPoint(buttomButton.GetComponent<RectTransform>(), Input.mousePosition, Camera.main);
    }
    void OnAutoButtonClicked()
    {
      isAutoPlay = !isAutoPlay; // Toggle the auto-play state
        if (isAutoPlay)
        {
            autoPlayButton.GetComponentInChildren<TextMeshProUGUI>().text = "停止auto播放";
            StartCoroutine(AutoPlayCoroutine());
        }
        else
        {
            autoPlayButton.GetComponentInChildren<TextMeshProUGUI>().text = "auto播放";
        }
    }
    void OnSkipButtonClicked()
    {
      
        if (!isSkipMode&&CanSkip())
        {
            StartSkip();
        }
        else if (isSkipMode)
        {
            StopCoroutine(SkipModeCoroutine());
            EndSkip();
        }
    }
    bool CanSkip()
    {
        return currentLineIndex < maxReachedLineIndex; // Check if there are more lines to skip
    }
    void StartSkip()
    {
        isSkipMode = true;
        skipButton.GetComponentInChildren<TextMeshProUGUI>().text = "停止跳过";
        typewritterEffect.typingSpeed = Constants.skipModeTypingSpeed; // Set the typing speed for skip mode
        StartCoroutine(SkipModeCoroutine());
    }
    private IEnumerator SkipModeCoroutine()
    {
        while (isSkipMode && currentLineIndex < maxReachedLineIndex)
        {
            DisplayNextLine();
            yield return new WaitForSeconds(0.2f); // Wait for the skip mode typing speed before displaying the next line
        }
        EndSkip(); // End skip mode when there are no more lines to skip
    }
    void EndSkip()
    {
        isSkipMode = false;
        skipButton.GetComponentInChildren<TextMeshProUGUI>().text = "跳过";
        typewritterEffect.typingSpeed = Constants.typingSpeed; // Reset the typing speed to normal
    }
    private IEnumerator AutoPlayCoroutine()
    {
        while (isAutoPlay)
        {
            if (!typewritterEffect.IsTyping())
            {
            DisplayNextLine();
            }
              yield return new WaitForSeconds(Constants.waitingTime);
        }
    }
    void BottomButtonAddListener()
    {
       autoPlayButton.onClick.AddListener(OnAutoButtonClicked);
        skipButton.onClick.AddListener(OnSkipButtonClicked);
        saveButton.onClick.AddListener(OnSaveButtonClicked);
        loadButton.onClick.AddListener(OnLoadButtonClicked);
        // setting.onClick.AddListener(OnSettingButtonClicked);
        history.onClick.AddListener(OnHistoryButtonClicked);
        home.onClick.AddListener(OnHomeButtonClicked);
        close.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnHistoryButtonClicked()
    {
       HistoryManager.Instance.ShowHistory(historyRecord);
    }
    void RecordHistory(string speaker,string content)
    {
        string recordHistory = speaker + ":" + content;
        if (historyRecord.Count >= 50)
        {
            historyRecord.RemoveFirst();
        }
        historyRecord.AddLast(recordHistory);
    }

    private void OnCloseButtonClicked()
    {
       CloseUI();
    }

    private void CloseUI()
    {
        dialoguePanel.SetActive(false);
        BottomButtonPanel.SetActive(false);
    }
    private void OpenUI()
    {
        dialoguePanel.SetActive(true);
        BottomButtonPanel.SetActive(true);
    }

    private void OnHomeButtonClicked()
    {
        gamePanel.SetActive(false);
        MenuManager.Instance.mainMenuPanel.SetActive(true);
    }

    private void OnSaveButtonClicked()
    {
        CloseUI();
        Texture2D screenshot = screenShotter.CaptureScreenShot();
        screenShotData=screenshot.EncodeToPNG();
       SaveLoadManager.Instance.ShowSavePanel(SaveGame); // Show the save panel
    }

    private void SaveGame(int slotIndex)
    {
        var saveData = new SaveData
        {
            savedStoryFileName=currentStoryFileName,
            savedLine=currentLineIndex,
            savedSpeakingContent = currentSpeakingContent,
            savedScreenshotData = screenShotData,
            savedHistoryRecord = historyRecord,
            savedPlayerName=PlayerData.Instance.playerName
        };
        string savePath = Path.Combine(saveFolderPath, slotIndex + Constants.Save_Extension);
        string json = JsonConvert.SerializeObject(saveData, Formatting.Indented);
        File.WriteAllText(savePath,json);
    }
    public class SaveData
    {
        public string savedStoryFileName;
        public int savedLine;
        public string savedSpeakingContent;
        public byte[] savedScreenshotData;
        public LinkedList<string> savedHistoryRecord;
        public string savedPlayerName;
    }

    private void OnLoadButtonClicked()
    {
        ShowLoadPanel(null);
    }
    void LoadGame(int slotIndex)
    {
        string savePath = Path.Combine(saveFolderPath, slotIndex + Constants.Save_Extension);
        if (File.Exists(savePath))
        {
            isLoad = true;
            string json = File.ReadAllText(savePath);
            var saveData = JsonConvert.DeserializeObject<SaveData>(json);
            historyRecord = saveData.savedHistoryRecord;
            PlayerData.Instance.playerName=saveData.savedPlayerName;
            historyRecord.RemoveLast();
            var lineNumber = saveData.savedLine - 1;
            initAndLoadStory(saveData.savedStoryFileName,lineNumber);
        }
    }

    public void ShowLoadPanel(Action action)
    {
     SaveLoadManager.Instance.ShowLoadPanel(LoadGame,action);
    }
}
