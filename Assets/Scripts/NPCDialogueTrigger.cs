using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPCDialogueTrigger : MonoBehaviour
{
    [Header("NPC Dialogue Settings")]
    public string speakerName = "Villager";
    [TextArea(3, 10)]
    public List<string> dialogueLines;

    [Header("Optional Quest NPC")]
    public bool isQuestGiver = false;

    private bool playerInRange = false;
    private DialogueManager dialogueManager;

    void Start()
    {
        dialogueManager = FindObjectOfType<DialogueManager>();
    }

    void Update()
    {
        if (dialogueManager == null)
            return;

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (isQuestGiver)
            {
                dialogueManager.StartDialogue(
                    speakerName,
                    dialogueLines,
                    yesAction: () =>
                    {
                        SceneManager.LoadScene("CharacterSelect");
                    },
                    noAction: () =>
                    {
                        Debug.Log("Quest declined");
                    }
                );
            }
            else
            {
                dialogueManager.StartDialogue(
                    speakerName,
                    dialogueLines
                );
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player entered range of " + gameObject.name);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            dialogueManager.EndDialogue();
        }
    }
}
