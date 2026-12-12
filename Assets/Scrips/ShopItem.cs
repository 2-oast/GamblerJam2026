using System;
using TMPro;
using UnityEngine;

public class ShopItem : MonoBehaviour
{
    public float price;
    public bool restockable;
    public TMP_Text text;
    public string soldOutText;
    public Color soldOutColor;
    public Action action;
    [SerializeField]
    private bool buyable = true;

    void Awake()
    {
        text.text = price.ToString();
    }
    public void Purchase()
    {
        if (GameController.gameController.money < price)
            return;

        GameController.gameController.money -= price;

        if (!restockable)
            buyable = false;

        action();
    }
}
