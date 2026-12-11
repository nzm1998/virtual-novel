using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HistoryManager : MonoBehaviour
{
public Transform historyContent;
public GameObject historyItemPrefab;
public GameObject histroyScrollView;
public Button closeButton;
private LinkedList<string> historyRecords;
    public static HistoryManager Instance { get; private set; }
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
        histroyScrollView.SetActive(false);
        closeButton.onClick.AddListener(CloseHistory);
    }

    private void CloseHistory()
    {
       histroyScrollView.SetActive(false);
    }
    public void ShowHistory(LinkedList<string> records)
    {
        foreach(Transform child in historyContent)
        {
            Destroy(child.gameObject);
        }
        historyRecords = records;
        LinkedListNode<string> currentNode = historyRecords.Last;
        while (currentNode != null)
        {
            AddHistoryItem(currentNode.Value);
            currentNode=currentNode.Previous;
        }
        histroyScrollView.SetActive(true);
        historyContent.GetComponent<RectTransform>().localPosition=Vector3.zero;
    }

    private void AddHistoryItem(string value)
    {
        GameObject historyItem = Instantiate(historyItemPrefab, historyContent);
        historyItem.GetComponentInChildren<TextMeshProUGUI>().text = value;
        historyItem.transform.SetAsFirstSibling();
    }
}
