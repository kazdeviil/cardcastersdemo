using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonusCardInfo : MonoBehaviour
{
    public BonusCard card;
    public TextMeshProUGUI icon;
    public Button button;

    private void Start()
    {
        if (card != null)
        {
            icon.text = card.Icon;
        }
    }
}
