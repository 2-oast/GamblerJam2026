using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public GameObject textBox;
    public TMP_Text text;
    public static DialogueManager dialogueManager;
    public DialogueSO[] dialogues;
    public Image character;
    public Sprite defaultSprite;
    public bool activeText {get; private set;}
    bool interacted;

    void Awake()
    {
        character.sprite = defaultSprite;
        dialogueManager = this;
    }
    void Start()
    {
        //StartDialogue("Test");
    }

    void Update()
    {
        textBox.SetActive(activeText);
    }

    public void StartDialogue(string dialogueName)
    {
        StopAllCoroutines();

        DialogueSO dialogue = dialogues[0];

        foreach (DialogueSO dialogueSO in dialogues)
        {
            if (dialogueSO.name == dialogueName)
                dialogue = dialogueSO;
        }

        interacted = false;

        StartCoroutine(PlayDialogue(dialogue));
    }

    IEnumerator PlayDialogue(DialogueSO dialogue)
    {
        activeText = true;

        int currentIndex = 0;
        int totalIndex = dialogue.dialogues.Length;

        while (currentIndex < totalIndex)
        {
            DialogueSO.Dialogue currentDialogue = dialogue.dialogues[currentIndex];

            string rawText = currentDialogue.text;

            int characterIndex = 0;
            int totalCharacters = rawText.Length;

            string outputText = "";

            character.sprite = currentDialogue.sprite;

            while (characterIndex < totalCharacters)
            {
                char character = rawText[characterIndex];

                outputText = $"{outputText}{character}";

                text.text = outputText;

                if (!char.IsWhiteSpace(character))
                {
                    float startTime = currentDialogue.speed;
                    float timer = startTime;

                    while (timer > 0 && (!Keyboard.current.spaceKey.wasPressedThisFrame && currentDialogue.skippable || !currentDialogue.skippable))
                    {
                        timer -= Time.deltaTime;
                        yield return null;
                    }
                }

                characterIndex++;
            }

            text.text = rawText;

            yield return null;
            yield return new WaitUntil(() => Keyboard.current.spaceKey.wasPressedThisFrame);
            yield return null;

            currentIndex++;
        }
        character.sprite = defaultSprite;

        activeText = false;
    }
}