using System;
using UnityEngine;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    public enum CutsceneType
    {
        Intro,
        Outro
    }
    public CutsceneType cutsceneType;

    public VideoPlayer videoPlayer;
    public GameObject videoProjector;

    public float skipDelay = 1f;

    private float videoTimer;
    private bool videoFinished = false;

    private Action onVideoFinished;

    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        
        videoPlayer.loopPointReached += OnVideoFinished;

        if (cutsceneType == CutsceneType.Intro)
        {
            gameManager.isGameActive = false;
            gameManager.HUD.SetActive(false);
            videoPlayer.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (videoFinished)
            return;

        videoTimer += Time.unscaledDeltaTime;

        if (videoTimer >= skipDelay && (Input.anyKeyDown || Input.touchCount > 0))
        {
            FinishVideo();
        }
    }

    void OnVideoFinished(VideoPlayer videoPlayer)
    {
        FinishVideo();
    }

    public void PlayOutro(Action callback)
    {
        onVideoFinished = callback;

        videoTimer = 0f;
        videoFinished = false;

        gameManager.isGameActive = false;
        gameManager.HUD.SetActive(false);

        videoProjector.SetActive(true);
        videoPlayer.Play();
    }

    void FinishVideo()
    {
        if (videoFinished)
            return;

        videoFinished = true;

        videoPlayer.Stop();
        videoProjector.SetActive(false);

        if (cutsceneType == CutsceneType.Intro)
        {
            gameManager.isGameActive = true;
            gameManager.HUD.SetActive(true);
        }
        else if (cutsceneType == CutsceneType.Outro)
        {
            onVideoFinished?.Invoke();
            onVideoFinished = null;
        }
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}
