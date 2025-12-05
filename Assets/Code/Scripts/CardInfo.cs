using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardInfo : MonoBehaviour
{
    // references to prefab assets
    public Cards Card;
    public Image CardBackground;
    public TextMeshProUGUI NameTxt;
    public TextMeshProUGUI SingTxt;
    public TextMeshProUGUI DanceTxt;
    public TextMeshProUGUI MagicTxt;
    public TextMeshProUGUI TauntTxt;
    public GameObject OutCover;

    public void Start()
    {
        // sets information on each card 

        // stops game from throwing errors when card prefab is in a scene with an unassigned card
        if (Card != null)
        {
            NameTxt.text = Card.CardName;
            SingTxt.text = Card.Singing.ToString();
            DanceTxt.text = Card.Dancing.ToString();
            MagicTxt.text = Card.Magic.ToString();
            TauntTxt.text = Card.Taunting.ToString();

            // temporary while assets are not being used, shows card rarity via color
            if (Card.CardRarity == Cards.Rarity.Common)
            {
                CardBackground.color = Color.white;
            }
            else if (Card.CardRarity == Cards.Rarity.Uncommon)
            {
                CardBackground.color = Color.green;
            }
            else if (Card.CardRarity == Cards.Rarity.Rare)
            {
                CardBackground.color = Color.blue;
            }
            else
            {
                CardBackground.color = Color.red;
            }

            // must set sprite
        }
    }

    public void Out()
    {
        // shows visual indicator for a card being unplayable for rest of match
        OutCover.SetActive(true);
    }
}
