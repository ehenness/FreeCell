using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CardDrag : MonoBehaviour
{
    private CardView cardView;
    private CardPile currentPile;

    private Vector3 dragOffset;
    private bool isDragging = false;
    private int originalSortingOrder;

    private List<CardView> draggedStack = new List<CardView>();

    public CardPile CurrentPile => currentPile;

    private Camera mainCamera;

    private void Awake() {
        cardView = GetComponent<CardView>();
        mainCamera = Camera.main;
    }

    public void SetPile(CardPile pile) {
        currentPile = pile;
    }

    private void Update() {
        // START DRAG
        if (!isDragging && Mouse.current.leftButton.wasPressedThisFrame) {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 mouse2D = new Vector2(mousePos.x, mousePos.y);

            Collider2D myCollider = GetComponent<Collider2D>();

            if (myCollider != null &&
                myCollider.OverlapPoint(mouse2D) && currentPile != null) {
                    draggedStack.Clear();

                    if (currentPile.pileType == PileType.Tableau) {
                        // Get stack starting from this card
                        draggedStack = currentPile.GetStackFromCard(cardView);

                        // Validate the stack
                        if (!currentPile.IsValidStack(draggedStack)) {
                            draggedStack.Clear();
                            return; // cannot drag an invalid stack
                        }

                        // Optional: enforce max movable stack size
                        if (draggedStack.Count > GameManager.Instance.MaxMovableStackSize()) {
                            draggedStack.Clear();
                            return;
                        }
                    } else {
                        // FreeCell or Foundation: only single card
                        draggedStack.Add(cardView);
                    }

                    StartDrag(mouse2D);
                }
            }

        // DRAGGING
        if (isDragging) {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0f;

            // Move only the bottom card visually (others snap on drop)
            transform.position = mousePos + dragOffset;

            if (Mouse.current.leftButton.wasReleasedThisFrame) {
                EndDrag();
            }
    }
}


    private void StartDrag(Vector2 mouse2D) {
        isDragging = true;
        dragOffset = transform.position - (Vector3)mouse2D;

        // Lift card
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        //originalSortingOrder = sr.sortingOrder;
        sr.sortingOrder = 1000;
    }

    private void EndDrag() {
        isDragging = false;

        // Get mouse position
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0f;
        Vector2 mouse2D = new Vector2(mousePos.x, mousePos.y);

        CardPile targetPile = null;

        // Find which pile the card was dropped on
        RaycastHit2D[] hits = Physics2D.RaycastAll(mouse2D, Vector2.zero);
        foreach (RaycastHit2D hit in hits) {
            CardPile pile = hit.collider.GetComponent<CardPile>();
            if (pile != null) {
                targetPile = pile;
                break;
            }
        }

        bool moved = false;

        // Attempt move if pile exists and move is legal
        if (targetPile != null && draggedStack.Count > 0 && targetPile.CanAddCard(draggedStack[0])) {
            // Remove all dragged cards from current pile
            foreach (CardView c in draggedStack)
                currentPile.RemoveCard(c);

            // Add all dragged cards to target pile
            foreach (CardView c in draggedStack)
                targetPile.AddCard(c);

            // Update reference to the current pile
            currentPile = targetPile;
            moved = true;

            if (GameManager.Instance.CheckWin()) {
                GameManager.Instance.ShowWinScreen();
            }
        }

        // Snap cards back into place (whether moved or not)
        currentPile.UpdateCardPositions();

        // Clear the dragged stack for the next drag
        draggedStack.Clear();
    }

}

