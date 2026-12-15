using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string videoPath = "video/1.mp4";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string fullPath = Path.Combine(Application.streamingAssetsPath, videoPath);
        videoPlayer.url = fullPath;
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Play();
        
    }

    private void OnVideoEnd(VideoPlayer source)
    {
       SceneManager.LoadScene("SampleScene");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
