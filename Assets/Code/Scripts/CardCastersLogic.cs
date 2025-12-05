using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardCastersLogic : MonoBehaviour
{
    // player, opponent for different decks and ai levels
    public GameObject player;
    public GameObject opponent;
    public CardCastersOpponent[] Opponents;

    // canvases, inputBlock is some workaround i came up with to disallow clicking certain buttons when you shouldnt be able to but theres probably a better way?
    [SerializeField] private GameObject inputBlock;
    [SerializeField] private GameObject deckCanvas;
    [SerializeField] private GameObject gameCanvas;

    // general ui stuff
    [SerializeField] private GameObject card;
    [SerializeField] private GameObject[] cardDisplay;
    [SerializeField] private GameObject bonusCard;
    [SerializeField] private GameObject[] bonusCardDisplay;
    [SerializeField] private GameObject previewCard;
    [SerializeField] private GameObject readyButton;
    [SerializeField] private GameObject oppCard;
    [SerializeField] private GameObject playerNumTxt;
    [SerializeField] private GameObject playerWinTxt;
    [SerializeField] private GameObject oppNumTxt;
    [SerializeField] private GameObject oppWinTxt;
    [SerializeField] private GameObject drawTxt;

    // player/opponent scores and such
    [SerializeField] private TextMeshProUGUI playerUsername;
    [SerializeField] private TextMeshProUGUI oppUsername;
    [SerializeField] private GameObject[] playerCardsDisplay;
    [SerializeField] private GameObject[] oppCardsDisplay;
    [SerializeField] private TextMeshProUGUI playerScoreTxt;
    private int playerScore;
    [SerializeField] private TextMeshProUGUI oppScoreTxt;
    private int oppScore;
    [SerializeField] private TextMeshProUGUI playerRemainingCardsTxt;
    [SerializeField] private TextMeshProUGUI oppRemainingCardsTxt;

    // decks, playerLost will be obsolete further down the line
    private bool playerLost;
    public Deck playerDeck;
    public Deck oppDeck;

    // more ui stuff
    [SerializeField] private GameObject statPopup;
    [SerializeField] private TextMeshProUGUI statText;
    [SerializeField] private GameObject statPopupSmall;
    [SerializeField] private TextMeshProUGUI statTextSmall;
    private string[] stats = new string[] {"Singing", "Dancing", "Magic", "Taunting"};
    public int random;

    // actual ints for cards
    private int playerNum;
    private int oppNum;

    // timer ui stuff
    [SerializeField] private GameObject timerObj;
    private int seconds;
    [SerializeField] private TextMeshProUGUI secondsTxt;
    private float timer;
    private float timerMax = 1;
    private bool timing;

    

    void Start()
    {
        player = GameObject.Find("player");
        opponent = GameObject.Find("opponent");
        // resets states of all ui elements
        gameCanvas.SetActive(false);
        deckCanvas.SetActive(true);
        inputBlock.SetActive(false);
        previewCard.SetActive(false);
        ResetTimers();
    }

    private void Update()
    {
        // timer
        if (timing)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                seconds--;
                secondsTxt.text = seconds.ToString();
                timer = timerMax;
            }
            if (seconds < 1)
            {
                Debug.Log("Time's up!");
                timing = false;
                SetStat();
            }
            else if (seconds < 9)
            {
                inputBlock.SetActive(false);
            }
        }
    }

    void ResetTimers()
    {
        // stops timer and sets values to default
        timing = false;
        timer = timerMax;
        seconds = 10;
    }

    public void PlayGame()
    {
        // checks if player has enough cards to play
        for (int i = 0; i < playerDeck.CardDeck.Length; i++)
        {
            // doesnt start if not enough cards
            if (playerDeck.CardDeck[i] == null)
            {
                Debug.Log("Not enough cards");
                return;
            }
            // sets ui
            else
            {
                if (i == playerDeck.CardDeck.Length - 1)
                {
                    playerLost = false;
                    Color color = new Color32(185, 143, 87, 255);
                    for (int j = 0; j < playerCardsDisplay.Length; j++)
                    {
                        playerCardsDisplay[j].GetComponent<Image>().color = color;
                    }
                    playerScore = 0;
                    oppScore = 0;
                    UpdateScores();
                    playerUsername.text = player.GetComponent<PlayerData>().Username;
                    oppUsername.text = opponent.GetComponent<CardOpponentAI>().me.Name;
                    deckCanvas.SetActive(false);
                    gameCanvas.SetActive(true);
                    oppCard.SetActive(false);
                    SetCards();
                    SetStat();
                    ResetTexts();
                }
            }
        }
    }

    void SetCards()
    {
        // sets corresponding listeners to player cards and resets card states
        for (int i = 0; i < playerDeck.CardDeck.Length; i++)
        {
            int m = i;
            cardDisplay[i].GetComponent<CardInfo>().Card = playerDeck.CardDeck[i];
            cardDisplay[i].GetComponent<CardInfo>().Start();
            cardDisplay[i].GetComponent<Button>().onClick.AddListener(() => ClickCard(m));

            playerDeck.ExhaustedCard[i] = false;
            playerDeck.OutCard[i] = false;
            oppDeck.ExhaustedCard[i] = false;
            oppDeck.OutCard[i] = false;

            playerDeck.CardDeck[m] = cardDisplay[i].GetComponent<CardInfo>().Card;
        }
    }

    void SetStat()
    {
        // called for each "round" to give a random stat to call upon

        // sets ui and starts timer
        timerObj.SetActive(true);
        statPopupSmall.SetActive(false);
        statPopup.SetActive(true);
        random = UnityEngine.Random.Range(0, stats.Length);
        statText.text = stats[random];
        seconds = 10;
        secondsTxt.text = seconds.ToString();
        timing = true;

        // calls on opponent ai to play a card and selects the card's details
        opponent.GetComponent<CardOpponentAI>().CreatePlayable();
        oppCard.GetComponent<CardInfo>().Card = oppDeck.CardDeck[opponent.GetComponent<CardOpponentAI>().SelectedCardIndex];
    }

    void ClickCard(int card)
    {
        // shows stats of selected card when clicked
        previewCard.GetComponent<CardInfo>().Card = cardDisplay[card].GetComponent<CardInfo>().Card;
        previewCard.GetComponent<CardInfo>().Start();
        previewCard.SetActive(true);
        readyButton.SetActive(true);
    }

    public void PlayCard()
    {
        // call when player clicks ready

        // stops timer and hides timer ui, shows relevant ui
        inputBlock.SetActive(true);
        timerObj.SetActive(false);
        statPopup.SetActive(false);
        statPopupSmall.SetActive(true);
        statTextSmall.text = stats[random];
        oppCard.GetComponent<CardInfo>().Start();
        oppCard.SetActive(true);

        TextMeshProUGUI playerNumText = playerNumTxt.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI oppNumText = oppNumTxt.GetComponent<TextMeshProUGUI>();

        // gets and shows relevant stat of each card relative to the current round's chosen stat
        playerNum = previewCard.GetComponent<CardInfo>().Card.Stats[random];
        playerNumText.text = playerNum.ToString();
        oppNum = oppCard.GetComponent<CardInfo>().Card.Stats[random];
        oppNumText.text = oppNum.ToString();

        playerNumTxt.SetActive(true);
        oppNumTxt.SetActive(true);
        // shows round result
        if (playerNum - oppNum > 0)
        {
            playerWinTxt.SetActive(true);
        }
        else if (playerNum - oppNum < 0) 
        {
            oppWinTxt.SetActive(true);
        }
        else
        {
            drawTxt.SetActive(true);
        }

        // exhausts played cards, marks card as out if lost or draw
        for (int i = 0; i < cardDisplay.Length; i++)
        {
            if (cardDisplay[i].GetComponent<CardInfo>().Card == previewCard.GetComponent<CardInfo>().Card)
            {
                playerDeck.GetComponent<Deck>().ExhaustedCard[i] = true;
                if (playerNum - oppNum <= 0)
                {
                    playerDeck.GetComponent<Deck>().OutCard[i] = true;
                }
            }
        }
        for (int i = 0; i < oppDeck.GetComponent<Deck>().CardDeck.Length; i++)
        {
            if (opponent.GetComponent<CardOpponentAI>().SelectedCardIndex == i)
            {
                if (playerNum - oppNum >= 0)
                {
                    oppDeck.GetComponent<Deck>().OutCard[i] = true;
                }
            }
        }

        ResetTimers();
        readyButton.SetActive(false);

        StartCoroutine(nameof(RoundEnd));
    }

    void UpdateScores()
    {
        if (playerNum - oppNum > 0)
        {
            playerScore += 50;
        }
        else if (playerNum - oppNum < 0)
        {
            oppScore += 50;
        }
        playerScoreTxt.text = playerScore.ToString();
        oppScoreTxt.text = oppScore.ToString();

        int p = 10;
        for (int i = 0; i < playerDeck.OutCard.Length; i++)
        {
            if (playerDeck.OutCard[i])
            {
                p--;
            }
        }
        int o = 10;
        for (int i = 0; i < oppDeck.OutCard.Length; i++)
        {
            if (oppDeck.OutCard[i])
            {
                o--;
            }
        }
        playerRemainingCardsTxt.text = $"{p}/10";
        oppRemainingCardsTxt.text = $"{o}/10";
    }

    void ResetTexts()
    {
        // disable round result texts
        playerNumTxt.SetActive(false);
        playerWinTxt.SetActive(false);
        drawTxt.SetActive(false);
        oppNumTxt.SetActive(false);
        oppWinTxt.SetActive(false);
    }

    void UpdateCards()
    {
        // disable both card previews
        previewCard.SetActive(false);
        oppCard.SetActive(false);
        ResetTexts();

        SetStat();

        int f = 0;
        for (int i = 0; i < playerDeck.ExhaustedCard.Length; i++)
        {
            if (playerDeck.ExhaustedCard[i])
            {
                f++;
            }
        }
        if (f == playerDeck.ExhaustedCard.Length)
        {
            int x = 0;
            for (int j = 0; j < playerDeck.ExhaustedCard.Length; j++)
            {

                playerDeck.ExhaustedCard[j] = false;
                if (playerDeck.OutCard[j])
                {
                    x++;
                    playerDeck.ExhaustedCard[j] = true;
                }
                else
                {
                    cardDisplay[j].GetComponent<Button>().interactable = true;
                }
            }
            if (x == 10)
            {
                playerLost = true;
            }
        }

        // disables buttons for unusable cards, updates card ui at top
        int p = 0;
        int o = 0;
        for (int i = 0; i < cardDisplay.Length; i++)
        {
            if (playerDeck.GetComponent<Deck>().ExhaustedCard[i])
            {
                cardDisplay[i].GetComponent<Button>().interactable = false;
                if (playerDeck.GetComponent<Deck>().OutCard[i])
                {
                    cardDisplay[i].GetComponent<CardInfo>().Out();
                    playerCardsDisplay[p].GetComponent<Image>().color = Color.grey;
                    p++;
                }
            }
            if (oppDeck.GetComponent<Deck>().OutCard[i])
            {
                oppCardsDisplay[o].GetComponent<Image>().color = Color.grey;
                o++;
            }
        }
    }

    IEnumerator RoundEnd()
    {
        // timer to show round results, then starts new round
        yield return new WaitForSeconds(3);
        inputBlock.SetActive(false);
        UpdateScores();
        if (opponent.GetComponent<CardOpponentAI>().Defeated)
        {
            Debug.Log("You won");
        }
        else if (playerLost)
        {
            Debug.Log("You lost");
        }
        else
        {
            UpdateCards();
        }
    }



    public void SelectOpponent(int opp)
    {
        opponent.GetComponent<CardOpponentAI>().me = Opponents[opp];
        Debug.Log("Dueling " + Opponents[opp].Name);
    }







    public int PlusTwo(int original)
    {
        int newNumber = original + 2;
        return newNumber;
    }

    public int PlusFour(int original)
    {
        int newNumber = original + 4;
        return newNumber;
    }

    public int PlusSix(int original)
    {
        int newNumber = original + 6;
        return newNumber;
    }

    public int Double(int original)
    {
        int newNumber = 2 * original;
        return newNumber;
    }

    public int Halve(int original)
    {
        int newNumber = (original / 2);
        return newNumber;
    }

    public int Equalise(int original)
    {
        return original;
    }

    public (int player, int opponent) Swap(int playerOriginal, int oppOriginal)
    {
        int playerNew = oppOriginal;
        int oppNew = playerOriginal;
        return (playerNew, oppNew);
    }
}
