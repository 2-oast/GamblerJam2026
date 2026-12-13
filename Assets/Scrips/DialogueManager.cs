using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public GameObject textBox;
    public TMP_Text text;
    public static DialogueManager dialogueManager;
    public DialogueSO[] dialogues;
    public Image character;
    public Sprite defaultSprite;
    public bool playTutorial;
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clip;
    public Vector2 pitchRange;
    private HashSet<int> blockedDialogue = new HashSet<int>();
    public bool activeText {get; private set;}
    bool interacted;

    void Awake()
    {
        character.sprite = defaultSprite;
        dialogueManager = this;
    }
    void Start()
    {
        if (playTutorial)
            StartDialogue("Tutorial");
    }

    void Update()
    {
        textBox.SetActive(activeText);
    }

    void PlayAudio()
    {
        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);

        audioSource.Play();
    }

    public void StartDialogue(string dialogueName, bool oneTime = false)
    {
        DialogueSO dialogue = null;

        for (int i = 0; i < dialogues.Length; i++)
        {
            DialogueSO dialogueSO = dialogues[i];

            if (blockedDialogue.Contains(i))
                continue;

            if (dialogueSO.name != dialogueName)
                continue;
            
            if (oneTime)
                blockedDialogue.Add(i);
            
            dialogue = dialogueSO;
        }

        interacted = false;

        if (dialogue is null)
        {
            return;
        }

        StopAllCoroutines();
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
                PlayAudio();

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