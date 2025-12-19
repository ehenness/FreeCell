using UnityEngine;
using System.Collections.Generic;

public enum Suit {
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum Rank {
    Ace = 1,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King
}

[System.Serializable]
public class CardData {
    public Suit suit;
    public Rank rank;

    public bool IsRed() => suit == Suit.Hearts || suit == Suit.Diamonds;
    public bool IsBlack() => !IsRed();
    public bool IsOppositeColor(CardData other) => (IsRed() && other.IsBlack()) || (IsBlack() && other.IsRed());

    private List<CardView> draggedStack = new List<CardView>();

    public CardData(Suit suit, Rank rank) {
        this.suit = suit;
        this.rank = rank;
    }
}
