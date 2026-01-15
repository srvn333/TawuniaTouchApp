using UnityEngine;

public enum Language
{
    English,
    Arabic
}

public class LanguageManager : MonoBehaviour
{
    public static Language CurrentLanguage;

    [Header("UI Panels")]
    public GameObject languagePanel;
    public GameObject videoPanel;

    [Header("Texture Switcher")]
    public VideoButtonTextureSwitcher textureSwitcher;

    void Start()
    {
        // Default state on app launch
        CurrentLanguage = Language.English;

        languagePanel.SetActive(true);
        videoPanel.SetActive(false);
    }

    public void SelectEnglish()
    {
        CurrentLanguage = Language.English;

        languagePanel.SetActive(false);
        videoPanel.SetActive(true);

        textureSwitcher.ApplyLanguage(CurrentLanguage);
    }

    public void SelectArabic()
    {
        CurrentLanguage = Language.Arabic;

        languagePanel.SetActive(false);
        videoPanel.SetActive(true);

        textureSwitcher.ApplyLanguage(CurrentLanguage);
    }

    public void BackToLanguage()
    {
        languagePanel.SetActive(true);
        videoPanel.SetActive(false);
    }
}
