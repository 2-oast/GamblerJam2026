using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController gameController;
    public TMP_Text moneyText;
    public float money = 0;
    public int cardCount = 2;
    public Transform spawn;

    [HideInInspector]
    public int highestLayer = 0;

    void Awake()
    {
        gameController = this;
    }

    void Update()
    {
        moneyText.text = money.ToString();

        if (cardCount <= 0)
        {
            cardCount++;
            DialogueManager.dialogueManager.StartDialogue("Out of Cards");
            GameObject go = (GameObject)Instantiate(Resources.Load("Card"));
            go.transform.position = spawn.position;
        }

        if (cardCount > 15)
        {
            DialogueManager.dialogueManager.StartDialogue("Overrun", true);
        }
    }
}
