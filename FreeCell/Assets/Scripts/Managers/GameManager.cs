using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public CardView cardPrefab;
    public CardPile[] tabs;
    public CardPile[] freeCells;
    public CardPile[] foundations;

    public GameObject winPanel;

    [HideInInspector]
    public List<CardPile> allPiles = new List<CardPile>();

    private void Awake() {
        Instance = this;
        
        allPiles.Clear();
        allPiles.AddRange(tabs);
        allPiles.AddRange(freeCells);
        allPiles.AddRange(foundations);
    }

    private void Start() {
        DealCards();
    }

    void DealCards() {
        List<CardData> deck = DeckManager.Instance.GenerateDeck();
        Shuffle(deck);

        int tabIndex = 0;

        foreach (CardData data in deck) {
            // Instantiate card
            CardView card = Instantiate(cardPrefab);

            // Assign sprite and data
            Sprite sprite = DeckManager.Instance.GetCardSprite(data.suit, data.rank);
            card.SetCard(data, sprite);

            // Add card to tableau
            tabs[tabIndex].AddCard(card);

            // Get card index in pile
            int cardIndex = tabs[tabIndex].CardCount() - 1;

            // Set position with vertical offset
            Vector3 pos = tabs[tabIndex].transform.position + new Vector3(0, -cardIndex * 0.3f, 0);
            card.transform.position = pos;

            // Set sorting order so top cards draw on top
            SpriteRenderer sr = card.GetComponent<SpriteRenderer>();
            sr.sortingOrder = cardIndex;

            // Move to next tableau
            tabIndex = (tabIndex + 1) % tabs.Length;
        }
    }


    void Shuffle(List<CardData> deck) { 
        for (int i = 0; i < deck.Count; i++) {
            int rand = Random.Range(i, deck.Count);
            (deck[i], deck[rand]) = (deck[rand], deck[i]);
        }
    }

    public bool CheckWin() {
        foreach (CardPile foundation in foundations) {
            if (foundation.CardCount() != 13) return false;
        }
        return true;
    }

    public int MaxMovableStackSize() {
        int emptyFreeCells = 0;

        foreach (CardPile pile in allPiles) {
            if (pile.pileType == PileType.FreeCell && pile.cards.Count == 0) {
                emptyFreeCells++;
            }
        }
        return emptyFreeCells + 1;
    }

    public void ShowWinScreen() {
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void NewGame() {
        if (winPanel != null) winPanel.SetActive(false);

        foreach (CardPile pile in allPiles) {
            foreach (CardView card in pile.cards) {
                Destroy(card.gameObject);
            }
            pile.cards.Clear();
        }
        DealCards();
    }
    
}
