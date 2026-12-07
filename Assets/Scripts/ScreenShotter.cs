using UnityEngine;
using UnityEngine.UI;

public class ScreenShotter : MonoBehaviour
{
    public Texture2D CaptureScreenShot()
    {
        int width = Screen.width;
        int height = Screen.height;
        RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 24);
        Camera camera = Camera.main;
        camera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        camera.Render();
        Texture2D screenShot = new Texture2D(width, height, TextureFormat.RGB24, false);
        screenShot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        screenShot.Apply();
        camera.targetTexture = null;
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(renderTexture);
        Texture2D risizedScreenshot = ResizeTexture(screenShot, width / 6, height / 6);
        Destroy(screenShot);
        return risizedScreenshot;
    }
    private Texture2D ResizeTexture(Texture2D source, int newWidth, int newHeight)
    {
        RenderTexture rt = RenderTexture.GetTemporary(newWidth, newHeight);
        Graphics.Blit(source, rt);
        RenderTexture.active = rt;
        Texture2D resized = new Texture2D(newWidth, newHeight);
        resized.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
        resized.Apply();
        RenderTexture.active = null;    
        RenderTexture.ReleaseTemporary(rt);
        return resized;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
