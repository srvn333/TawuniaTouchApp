using UnityEngine;
using UnityEngine.UI;

public class VideoButtonTextureSwitcher : MonoBehaviour
{
    [Header("Button RawImages (Order matters)")]
    public RawImage[] buttonImages; // size = 4

    [Header("English Textures")]
    public Texture[] englishTextures; // size = 4

    [Header("Arabic Textures")]
    public Texture[] arabicTextures; // size = 4

    void Start()
    {
        ApplyLanguage(LanguageManager.CurrentLanguage);
    }

    public void ApplyLanguage(Language lang)
    {
        Texture[] targetSet =
            lang == Language.English
            ? englishTextures
            : arabicTextures;

        for (int i = 0; i < buttonImages.Length; i++)
        {
            buttonImages[i].texture = targetSet[i];
        }
    }
}
