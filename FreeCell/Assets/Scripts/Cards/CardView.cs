using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]

public class CardView : MonoBehaviour
{
    public CardData data;
    private SpriteRenderer spriteRenderer;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetCard(CardData cardData, Sprite cardSprite) {
        data = cardData;
        spriteRenderer.sprite = cardSprite;
    }

    public void SetSortingOrder (int order) {
        GetComponent<SpriteRenderer>().sortingOrder = order;
    }
}
