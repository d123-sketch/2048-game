
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private Image background;

    public int Value { get; private set; }

    public void SetValue(int value)
    {
        Value = value;

        numberText.text = value.ToString();

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        switch (Value)
        {
            case 2:
                background.color = HexColor("#EEE4DA");
                numberText.color = HexColor("#776E65");
                break;

            case 4:
                background.color = HexColor("#EDE0C8");
                numberText.color = HexColor("#776E65");
                break;

            case 8:
                background.color = HexColor("#F2B179");
                numberText.color = Color.white;
                break;

            case 16:
                background.color = HexColor("#F59563");
                numberText.color = Color.white;
                break;

            case 32:
                background.color = HexColor("#F67C5F");
                numberText.color = Color.white;
                break;

            case 64:
                background.color = HexColor("#F65E3B");
                numberText.color = Color.white;
                break;

            default:
                background.color = HexColor("#EDCF72");
                numberText.color = Color.white;
                break;
        }
    }

    private Color HexColor(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }
}
