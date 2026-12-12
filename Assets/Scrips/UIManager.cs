using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject shop;

    public void ActivateShop(bool active)
    {
        shop.SetActive(active);
    }
}
