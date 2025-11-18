using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueText;
    public GameObject nextButton;
    public GameObject yesButton;
    public GameObject noButton;

    private Queue<string> sentences;
    private Action yesAction;
    private Action noAction;

    void Awake()
    {
        Instance = this;
        sentences = new Queue<string>();
    }

    public void StartDialogue(string speaker, List<string> lines,
        Action yesAction = null, Action noAction = null)
    {
        dialoguePanel.SetActive(true);
        nextButton.SetActive(true);
        this.yesAction = yesAction;
        this.noAction = noAction;

        yesButton.SetActive(false);
        noButton.SetActive(false);

        speakerNameText.text = speaker;
        sentences.Clear();

        foreach (var line in lines)
            sentences.Enqueue(line);

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;

        if (sentences.Count == 0 && yesAction != null)
        {
            
            nextButton.SetActive(false);

            yesButton.SetActive(true);
            noButton.SetActive(true);
        }
    }

    public void OnYes()
    {
        yesAction?.Invoke();
        EndDialogue();
    }

    public void OnNo()
    {
        noAction?.Invoke();
        EndDialogue();
    }

    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}
