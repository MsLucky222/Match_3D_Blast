using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] Dialogue dialogue;
    private Queue<string> sentences;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        sentences = new Queue<string>();
        StartDialogue();
    }

    private void StartDialogue()
    {
        animator.SetBool("IsOpen", true);
        sentences.Clear();

        foreach (var c in dialogue.Sentences)
        {
            sentences.Enqueue(c);
        }

        DisplayNextDialogue();
    }

    public void DisplayNextDialogue()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string word = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(word));
    }

    private IEnumerator TypeSentence(string word)
    {
        dialogueText.text = "";
        char[] letters = word.ToCharArray();

        foreach (var c in letters)
        {
            dialogueText.text += c;
            yield return null;
        }
    }

    private void EndDialogue()
    {
        animator.SetBool("IsOpen", false);
    }
}
