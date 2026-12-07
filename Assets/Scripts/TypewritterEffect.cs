using UnityEngine;
using Unity.Burst.CompilerServices;
using TMPro;
using System.Collections;

public class TypewritterEffect : MonoBehaviour
{
public float typingSpeed = Constants.typingSpeed; 
public TextMeshProUGUI textMeshPro;
public Coroutine typingCoroutine;
public bool isTyping = false;
private string fullText;
public void StartTyping(string textToType)
        {
       if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
       fullText=textToType;
        typingCoroutine = StartCoroutine(TypeText(textToType)); 
    }
    IEnumerator TypeText(string textToType)
    {
        isTyping = true;
        textMeshPro.text = ""; // Clear the text before typing
        foreach (char letter in textToType.ToCharArray())
        {
            textMeshPro.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }
    public void CompleteTyping()
    
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        textMeshPro.text = fullText; // Display the full text immediately
        isTyping = false;
    }
    public bool IsTyping()
    {
        return isTyping;
    }
}
