using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct DialogueText
{
    public bool isImage;
    public string textOrBalise; // Si c'est une image alors mettre le nom de l'image (casse comprise)
}

[Serializable]
public struct DialogueLine
{
    public string Name;
    public DialogueText[] text;
    public string[] choice; //S'il est supérieur à 0 (la liste n'est pas vide), alors ça déclenche le processus de choix
    public int nextID; //S'il vaut 0 alors il n'y a pas de prochain dialogue
    public int eventPostDiagID; //S'il vaut 0 alors il n'y a pas d'event après avoir validé le dialogue
    public int eventDuringDiagID; //S'il vaut 0 alors il n'y a pas d'event qui se déclenche durant le dialogue (ex, caméra qui se tourne etc.)
}


[Serializable]
public struct Dialogues
{
    public uint ID;
    public DialogueLine line;
}

[CreateAssetMenu(fileName = "SO_Dialogue", menuName = "Scriptable Objects/SO_Dialogue")]
public class SO_Dialogue : ScriptableObject
{
    public Dialogues[] dialogues;



    //Toute cette partie de dictionnaire copie les données sérializé pour récupérer plus facilement l'ID dans le reader.


    public Dictionary<uint, DialogueLine> dialoguesDictionary = new Dictionary<uint, DialogueLine>();

    public void OnAfterDeserialize()
    {
        dialoguesDictionary.Clear();
        foreach (var entry in dialogues)
        {
            if (!dialoguesDictionary.ContainsKey(entry.ID))
                dialoguesDictionary.Add(entry.ID, entry.line);
        }
    }

    public void OnBeforeSerialize() { }
    public bool TryGetDialogue(uint id, out DialogueLine data) => dialoguesDictionary.TryGetValue(id, out data);
    public DialogueLine GetLevel(uint id) => dialoguesDictionary[id];
    public bool ContainsId(uint id) => dialoguesDictionary.ContainsKey(id);
    public IEnumerable<uint> Ids => dialoguesDictionary.Keys;
    public IEnumerable<DialogueLine> AllLevels => dialoguesDictionary.Values;
    public int Count => dialoguesDictionary.Count;

#if UNITY_EDITOR
    private void OnValidate()
    {
        var seen = new HashSet<uint>();
        foreach (var e in dialogues)
        {
            if (!seen.Add(e.ID))
                Debug.LogWarning($"[{name}] ID doublons : {e.ID}", this);
        }
    }
#endif
}
