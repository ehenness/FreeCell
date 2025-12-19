using UnityEngine;
using System.Collections.Generic;

public enum PileType {
    Tableau,
    FreeCell,
    Foundation
}

public class CardPile : MonoBehaviour
{
    public PileType pileType;
    public List<CardView> cards = new List<CardView>();

    public Vector2 cardOffset = new Vector2(0, -0.3f);

    public void AddCard(CardView card) {
        cards.Add(card);
        card.transform.SetParent(transform);

        CardDrag drag = card.GetComponent<CardDrag>();
        if (drag != null && drag.CurrentPile == null) drag.SetPile(this);
        
        UpdateCardPositions();
    }

    public CardView GetTopCard() {
        if (cards.Count == 0) return null;
        return cards[cards.Count - 1];
    }

    public void RemoveCard(CardView card) {
        cards.Remove(card);
        UpdateCardPositions();
    }

    public void UpdateCardPositions() {
        for (int i = 0; i <cards.Count; i++) {
            CardView card = cards[i];
            Vector3 pos = transform.position;

            switch (pileType) {
                case PileType.Tableau: 
                    pos += new Vector3(0, -i * 0.3f, -i * 0.0001f);
                    break;
                
                case PileType.FreeCell: 
                case PileType.Foundation: 
                    pos += new Vector3(0,0,-i*0.0001f);
                    break;
            }

            card.transform.position = pos;

            /*if (pileType == PileType.Tableau) {
                pos += new Vector3(0, -i * 0.3f, -i * 0.0001f);
                card.transform.position = pos;
            }*/

            //card.transform.position = pos;

            SpriteRenderer sr = card.GetComponent<SpriteRenderer>();
            if (sr!= null) sr.sortingOrder = i;
            //card.transform.position += new Vector3(0,0,-0.001f * i);
        }
    }

    public int CardCount() {
        return cards.Count;
    }

    // start of game logic stuff
    public bool CanAddCard(CardView card) {
        switch (pileType) {
            case PileType.Tableau: {
                if (cards.Count == 0) return true;
                CardView topCard = GetTopCard();
                int topRank = (int)topCard.data.rank;
                int newRank = (int)card.data.rank;
                return topCard.data.IsOppositeColor(card.data) && newRank == topRank - 1;
            }

            case PileType.FreeCell: {
                return cards.Count == 0;
            }

            case PileType.Foundation: {
                int newRank = (int)card.data.rank;
                if (cards.Count == 0) return newRank == 1;
                CardView topCard = GetTopCard();
                int topRank = (int)topCard.data.rank;
                return topCard.data.suit == card.data.suit && newRank == topRank + 1;
            }

            default: 
                return false;
        }
    }

    public List<CardView> GetStackFromCard(CardView card) {
        List<CardView> stack = new List<CardView>();

        int index = cards.IndexOf(card);
        if (index == -1) return stack;

        for (int i = index; i < cards.Count; i++) {
            stack.Add(cards[i]);
        }

        return stack;
    }

    public bool IsValidStack(List<CardView> stack) {
        for (int i = 0; i < stack.Count - 1; i++) {
            CardView upper = stack[i];
            CardView lower = stack[i+1];

            int upperRank = (int)upper.data.rank;
            int lowerRank = (int)lower.data.rank;

            if (upper.data.IsRed() == lower.data.IsRed()) return false;

            if (lowerRank != upperRank - 1) return false;
        }
        return true;
    }
}
