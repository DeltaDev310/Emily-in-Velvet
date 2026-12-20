using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Transform interactionpoint;
    public float offsetDistance = 1.5f;
    public float interactRadius = 0.4f;
    public LayerMask interactableLayer;

    [Header("Dialogue")]
    public DialogueManager dialogueManager;

    private Vector2 facingDirection = Vector2.down;

    private void Update()
    {
        Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (moveInput != Vector2.zero)
        {
            if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
                facingDirection = new Vector2(Mathf.Sign(moveInput.x), 0f);
            else
                facingDirection = new Vector2(0f, Mathf.Sign(moveInput.y));
        }

        if (interactionpoint != null)
            interactionpoint.localPosition = facingDirection * offsetDistance;

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        if (interactionpoint == null) return;
        if (dialogueManager != null && dialogueManager.IsDialogueActive) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(interactionpoint.position, interactRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Interactable")) continue;

            if (hit.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
                return;
            }
        }
    }


    private void OnDrawGizmosSelected()
    {
        if (interactionpoint == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(interactionpoint.position, interactRadius);
    }
}
