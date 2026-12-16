using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlTypes;
public class CharacterManager : MonoBehaviour
{
   public static CharacterManager Instance { get; private set; }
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
    public RectTransform container;
    public CharacterDisplay characterDisplayPrefab;
    public CharacterData[] characterDatas;
    private List<CharacterDisplay> pool = new();
    private Dictionary<string, CharacterDisplay> activeDisplays = new();
    public void ShowCharacter(string characterID,Vector2?position=null,string expressionKey=null)
    {
        var data = characterDatas.FirstOrDefault(c => c.characterID == characterID);
        if (data == null)
            return;
        Sprite spriteToUse = data.standSprite;
        if (expressionKey != null && data.expressions.ContainsKey(expressionKey))
        {
            spriteToUse=data.expressions[expressionKey];
        }
        if(activeDisplays.TryGetValue(characterID,out var disp))
        {
            disp.Setup(spriteToUse, position ?? data.defaultPosition, data.defaultScale);
            return;
        }
        var available = pool.FirstOrDefault(d => !d.gameObject.activeSelf);
        if (available == null)
        {
            available = Instantiate(characterDisplayPrefab, container);
            pool.Add(available);
        }
        available.Setup(spriteToUse, position ?? data.defaultPosition, data.defaultScale);
        activeDisplays[characterID]=available;
    }
    public void HideCharacter(string characterID)
    {
         if(activeDisplays.TryGetValue(characterID,out var disp))
        {
            disp.gameObject.SetActive(false);
            activeDisplays.Remove(characterID);
        } 
    }
    public void ClearAll()
    {
        foreach(var character in activeDisplays)
        {
            character.Value.gameObject.SetActive(false);
        }
        activeDisplays.Clear();
    }
}
