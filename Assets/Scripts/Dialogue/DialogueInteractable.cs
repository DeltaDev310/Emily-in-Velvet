using UnityEngine;

public class DialogueInteractable : MonoBehaviour, IInteractable
{
    [Header("Manager Reference")]
    public DialogueManager dialogueManager;

    [Header("Dialogue Content")]
    [TextArea(3, 5)]
    public string[] lines;

    [Tooltip("Index into DialogueManager.characterPanels for each line")]
    public int[] characterIndices;

    [Header("Optional Overrides")]
    public bool overrideTextSpeed = false;
    public float textSpeed = 0.03f;

    [Header("Behavior")]
    public bool triggerOnce = false;

    private bool hasTriggered;

    private void Reset()
    {
        if (dialogueManager == null)
        {
            dialogueManager = FindFirstObjectByType<DialogueManager>();
        }
    }

    public void Interact()
    {
        if (triggerOnce && hasTriggered) return;
        if (dialogueManager == null) return;

        hasTriggered = true;

        if (overrideTextSpeed)
        {
            dialogueManager.textSpeed = textSpeed;
        }

        dialogueManager.StartDialogue(lines, characterIndices);
    }
}
