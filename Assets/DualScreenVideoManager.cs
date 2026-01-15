using UnityEngine;
using UnityEngine.Video;
using System.IO;

public class DualScreenVideoManager : MonoBehaviour
{
    [Header("Video Player")]
    public VideoPlayer videoPlayer;

    private const string DEFAULT_LANGUAGE = "English";
    private const int DEFAULT_VIDEO_INDEX = 1;

    void Start()
    {
        PlayDefaultIdle();
    }

    public void PlayVideo(int index)
    {
        string languageFolder =
            LanguageManager.CurrentLanguage == Language.English
            ? "English"
            : "Arabic";

        PlayFromStreamingAssets(languageFolder, index, false);
    }

    public void PlayDefaultIdle()
    {
        PlayFromStreamingAssets(DEFAULT_LANGUAGE, DEFAULT_VIDEO_INDEX, true);
    }

    private void PlayFromStreamingAssets(string languageFolder, int index, bool loop)
    {
        string path = Path.Combine(
            Application.streamingAssetsPath,
            languageFolder,
            $"video{index}.mp4"
        );

        if (!File.Exists(path))
        {
            Debug.LogError("Video not found: " + path);
            return;
        }

        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = path;
        videoPlayer.isLooping = loop;
        videoPlayer.Play();
    }
}
