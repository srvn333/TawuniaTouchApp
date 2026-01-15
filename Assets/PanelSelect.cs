using UnityEngine;
using System.Collections.Generic;

public class PanelSelectionGroup : MonoBehaviour
{
    private List<SelectableButton> buttons = new List<SelectableButton>();

    public Color selectedColor = new Color32(0x55, 0x40, 0xA8, 0xFF);
    public Color normalColor = Color.white;

    public void Register(SelectableButton button)
    {
        if (!buttons.Contains(button))
            buttons.Add(button);
    }

    public void Select(SelectableButton selected)
    {
        foreach (var btn in buttons)
        {
            btn.SetColor(btn == selected ? selectedColor : normalColor);
        }
    }

    public void ResetSelection()
    {
        foreach (var btn in buttons)
        {
            btn.SetColor(normalColor);
        }
    }

    void OnEnable()
    {
        ResetSelection();
    }
}
