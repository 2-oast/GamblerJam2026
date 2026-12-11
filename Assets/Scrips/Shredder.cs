using UnityEngine;

public class Shredder : MonoBehaviour, IInteractCard
{
    public void OnInteract(PlantSO plant)
    {
        GameController.gameController.cardCount--;
    }
}
