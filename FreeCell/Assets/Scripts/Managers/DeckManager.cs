using UnityEngine;
using System.Collections.Generic;

public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance;

    public List<Sprite> cardSprites;
    private Dictionary<string, Sprite> spriteLookup;

    private void Awake() {
        Instance = this;
        BuildSpriteLookup();
    }

    void BuildSpriteLookup() {
        spriteLookup = new Dictionary<string, Sprite>();

        foreach (var sprite in cardSprites) {
            spriteLookup[sprite.name] = sprite;
        }
    }

    public Sprite GetCardSprite(Suit suit, Rank rank) {
        string key = $"{suit}_{rank}";
        return spriteLookup[key];
    }

    public List<CardData> GenerateDeck() {
        List<CardData> deck = new List<CardData>();
        foreach (Suit suit in System.Enum.GetValues(typeof(Suit))) {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank))) {
                deck.Add(new CardData(suit, rank));
            }
        }
        return deck;
    }
}
