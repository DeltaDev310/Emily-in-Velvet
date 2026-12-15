using UnityEngine;

public class DialogueCollision : MonoBehaviour
{
    [Header("Manager Reference")]
    public DialogueManager dialogueManager;

    [Header("Dialogue Content")]
    [TextArea(3, 5)]
    public string[] lines;

    [Tooltip("Index")]
    public int[] characterIndices;

    [Header("Optional Overrides")]
    public bool overrideTextSpeed = false;
    public float textSpeed = 0.03f;

    [Header("Behavior")]
    public bool destroyAfterCollision = true;

    private bool hasTriggered;

    private void Reset()
    {
        if (dialogueManager == null)
        {
            dialogueManager = FindFirstObjectByType<DialogueManager>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasTriggered) return;
        if (!collision.collider.CompareTag("Player")) return;

        hasTriggered = true;

        if (dialogueManager != null)
        {
            if (overrideTextSpeed)
            {
                dialogueManager.textSpeed = textSpeed;
            }

            dialogueManager.StartDialogue(lines, characterIndices);
        }

        if (destroyAfterCollision)
        {
            Destroy(gameObject);
        }
    }
}