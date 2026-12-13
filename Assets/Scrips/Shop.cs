using Unity.VisualScripting;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public static Shop shop;
    [SerializeField]
    private Transform spawnPoint;
    [Header("Assets")]
    public GameObject heartCard;
    public GameObject clubCard;
    public GameObject wateringCan;


    void Awake()
    {
        shop = this;
    }

    public void BuyHeart()
    {
        GameObject go = Instantiate(heartCard);

        go.transform.position = spawnPoint.position;

        DialogueManager.dialogueManager.StartDialogue("Bought Heart", true);

        GameController.gameController.cardCount++;
    }
    public void BuyClub()
    {
        GameObject go = Instantiate(clubCard);

        go.transform.position = spawnPoint.position;

        GameController.gameController.cardCount++;
    }

    public void BuyWateringCan()
    {
        GameObject go = Instantiate(wateringCan);

        go.transform.position = spawnPoint.position;

        DialogueManager.dialogueManager.StartDialogue("Watering Can", true);
    }
}
