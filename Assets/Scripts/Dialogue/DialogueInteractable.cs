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
        // Attempt to find a DialogueManager in the scene if not assigned
        if (dialogueManager == null)
        {
            dialogueManager = FindFirstObjectByType<DialogueManager>();
        }
    }

    public void Interact()
    {
        // Prevent interaction if dialogue is already active
        if (dialogueManager.IsDialogueActive) return;
        // Check if the dialogue should only trigger once and if it has already been triggered
        if (triggerOnce && hasTriggered) return;
        if (dialogueManager == null) return;

        hasTriggered = true;

        // Override text speed if specified
        if (overrideTextSpeed)
        {
            dialogueManager.textSpeed = textSpeed;
        }

        dialogueManager.StartDialogue(lines, characterIndices);
    }
}
