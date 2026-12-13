using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ShopItem : MonoBehaviour
{
    public float price;
    public bool restockable;
    public TMP_Text text;
    public string soldOutText;
    public Color soldOutColor;
    public string itemName;
    public UnityEvent buyEvent;
    [SerializeField]
    private bool buyable = true;

    void Awake()
    {
        text.text = price.ToString();
    }
    public void Purchase()
    {
        if (GameController.gameController.money < price || !buyable)
            return;

        GameController.gameController.money -= price;

        if (!restockable)
        {
            text.text = soldOutText;
            text.color = soldOutColor;
            buyable = false;
        }

        Shop.shop.gameObject.SetActive(false);
        buyEvent.Invoke();
    }
}
