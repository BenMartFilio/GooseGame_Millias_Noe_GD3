using System;
using UnityEngine;

public class DialogueReader : MonoBehaviour
{
    [SerializeField] private SO_Dialogue dialoguesRef;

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
}
