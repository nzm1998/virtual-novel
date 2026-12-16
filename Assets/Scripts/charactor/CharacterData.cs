using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName ="characterData",fileName ="characterData")]
public class CharacterData : ScriptableObject
{
    public string characterID;
    public Sprite standSprite;
    public Vector2 defaultPosition;
    public Vector2 defaultScale=Vector2.zero;
    [System.Serializable]
    public class Expression
    {
        public string name;//happy,sad
        public Sprite sprite;
    }
    public List<Expression> expressionList = new List<Expression>();
    public Dictionary<string, Sprite> expressions;
    void OnEnable()
    {
        expressions = new Dictionary<string, Sprite>();
        foreach(var expr in expressionList)
        {
            if (!expressions.ContainsKey(expr.name))
            expressions.Add(expr.name,expr.sprite);
        }
    }
}
