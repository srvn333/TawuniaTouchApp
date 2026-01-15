using UnityEngine;
using UnityEngine.UI;

public class SelectableButton : MonoBehaviour
{
    public RawImage targetImage;
    public PanelSelectionGroup group;

    void Awake()
    {
        if (group != null)
            group.Register(this);
    }

    public void OnClick()
    {
        if (group != null)
            group.Select(this);
    }

    public void SetColor(Color color)
    {
        if (targetImage != null)
            targetImage.color = color;
    }
}
