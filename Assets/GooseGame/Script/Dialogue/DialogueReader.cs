using System;
using System.Collections;
using UnityEngine;

public class DialogueReader : MonoBehaviour
{
    [SerializeField] private SO_Dialogue dialoguesRef;
    [SerializeField] private int nbCaractereMax; // Nombre de lettre maximal
    private int actualCharIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    private void DialogueDivider(uint dialogueID)
    {
        int lenghtText = 0;
        string completeText = "";
        DialogueLine line = dialoguesRef.dialoguesDictionary[dialogueID];
        foreach (DialogueText raw in line.text)
        {
            if (raw.isImage)
            {
                completeText = "<sprite = 0>";
            }
            else
            {
                completeText = completeText + raw.textOrBalise;
            }
        }
        
    }

    private void DialogueWriter(int lenghtText, string completeText)
    {
        if (actualCharIndex < lenghtText)
        {
            actualCharIndex++;
            TextOneMore(completeText, actualCharIndex, lenghtText);
            StartCoroutine(Delayer(0.3f));
        }
        else
        {
            actualCharIndex = 0;
        }
    }


    private void TextOneMore(string completeText, int charIndex, int lenghtText)
    {

    }

    private IEnumerator Delayer(float Delay)
    {
        yield return new WaitForSeconds(Delay);
    }

}



