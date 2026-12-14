using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering.Fullscreen.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
    public GameObject settingPanel;
    public Toggle toggle;
    public TMP_Dropdown tMP_Dropdown;
    public Text toggleLable;
    private Resolution[] availableResolutions;
    private Resolution defaultResolution;
    public Button defaultButton;
    public Button closeButton;
    public static SettingManager Instance { get; private set; }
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
        InitResolution();
        toggle.isOn = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
        UpdateToggleLable(toggle.isOn);
        toggle.onValueChanged.AddListener(SetDisplayMode);
        tMP_Dropdown.onValueChanged.AddListener(SetResolution);
        defaultButton.onClick.AddListener(SetDefault);
        closeButton.onClick.AddListener(CloseSetting);
        settingPanel.SetActive(false);
    }

    private void SetDefault()
    {
        tMP_Dropdown.value = tMP_Dropdown.options.FindIndex(option => option.text == $"{defaultResolution.width}x{defaultResolution.height}");
        toggle.isOn=true;
    }

    private void CloseSetting()
    {
       settingPanel.SetActive(false);
    }

    private void SetDisplayMode(bool isFullScreen)
    {
        Screen.fullScreenMode = isFullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        UpdateToggleLable(isFullScreen);
    }

    private void UpdateToggleLable(bool isFullScreen)
    {
        toggleLable.text=isFullScreen?"全屏":"窗口化";
    }
    void SetResolution(int index)
    {
        string[] dimensions = tMP_Dropdown.options[index].text.Split("x");
        int width = int.Parse(dimensions[0].Trim());
        int height = int.Parse(dimensions[1].Trim());
        Screen.SetResolution(width,height,Screen.fullScreenMode);
    }

    public void ShowSettingPanel()
    {
         settingPanel.SetActive(true);
    }
    private void InitResolution()
    {
availableResolutions = Screen.resolutions;
tMP_Dropdown.ClearOptions();
var resolutionMap = new Dictionary<string, Resolution>();
int currentResolutionIndex = 0;
foreach(var res in availableResolutions)
        {
            // const float aspectRatio = 16 / 9f;
            // const float epsilon = 0.01f;
            // if (Mathf.Abs((float)res.width / res.height - aspectRatio) >= epsilon)
            // {
            //     continue;
            // }
            string option = res.width +"x"+res.height;
            if (!resolutionMap.ContainsKey(option))
            {
                resolutionMap[option] = res;
                tMP_Dropdown.options.Add(new TMP_Dropdown.OptionData(option));
                if (res.width == Screen.currentResolution.width && res.height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = tMP_Dropdown.options.Count - 1;
                    defaultResolution=res;
                }
            }
        }
        tMP_Dropdown.value = currentResolutionIndex;
        tMP_Dropdown.RefreshShownValue();
    }
}
