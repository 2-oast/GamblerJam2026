using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue")]
public class DialogueSO : ScriptableObject
{
    public Dialogue[] dialogues;
    [Serializable]
    public struct Dialogue
    {
        public string text;
        public Sprite sprite;
        public float speed;
        public bool skippable;
    }
}
