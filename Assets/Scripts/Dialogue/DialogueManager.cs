using UnityEngine;
using System.Collections;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    public TextMeshProUGUI dialogueText;

    [TextArea(3, 5)]
    public string[] dialogueLines;

    [Header("Settings")]
    public float textSpeed = 0.03f;

    public PlayerMovement playerMovement;

    [Header("Character Panels")]
    public GameObject[] characterPanels;
    public int[] dialogueCharacters;

    private int currentLineIndex;
    private bool isTyping;

    public GameObject dialoguePanel;
    public GameObject dialgueTextObject;
    public GameObject dialogueCharacterObject;

    void Start()
    {
        dialogueText.text = string.Empty;
        StartDialogue();
    }

    void Update()
    {
        NextLine();
    }

    void StartDialogue()
    {
        playerMovement.canMove = false;

        dialoguePanel.SetActive(true);
        dialgueTextObject.SetActive(true);
        dialogueCharacterObject.SetActive(true);

        currentLineIndex = 0;
        StartCoroutine(DisplayDialogue());
    }

    IEnumerator DisplayDialogue()
    {
        ChangeCharacter(dialogueCharacters[currentLineIndex]);
        
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in dialogueLines[currentLineIndex])
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }

        isTyping = false;
    }

    void NextLine()
    {
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                StopAllCoroutines();

                dialogueText.text = dialogueLines[currentLineIndex];
                isTyping = false;
            }
            else if (currentLineIndex < dialogueLines.Length - 1)
            {
                currentLineIndex++;
                StartCoroutine(DisplayDialogue());
            }
            else if (currentLineIndex == dialogueLines.Length - 1)
            {
                dialoguePanel.SetActive(false);
                dialgueTextObject.SetActive(false);
                dialogueCharacterObject.SetActive(false);

                playerMovement.canMove = true;
            }
        }
    }

    void ChangeCharacter(int characterIndex)
    {
        // Disable every character panel
        foreach (GameObject panel in characterPanels)
        {
            panel.SetActive(false);
        }

        // Enable the selected character
        characterPanels[characterIndex].SetActive(true);
    }
}
