using UnityEngine;

public class Shop : MonoBehaviour
{
    public static Shop shop;

    void Awake()
    {
        shop = this;
    }
}
