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


    private void DialogueDivider(int dialogueID)
    {
       // DialogueLine line = dialoguesRef.TryGetDialogue(dialogueID);  à finir
    }
}
