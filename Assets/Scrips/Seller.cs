using UnityEngine;

public class Seller : MonoBehaviour, IInteractCard
{
    public void OnInteract(PlantSO plant)
    {
        GameController.gameController.cardCount--;
        GameController.gameController.money += Mathf.FloorToInt(Evaluate(plant.plantData));
    }

    float Evaluate(PlantData plant)
    {
        float baseVal = Mathf.Pow(1.2f, plant.number + 1) - 1;

        if (plant.shape == PlantData.Shape.Heart)
            baseVal *= 1.5f;
        
        if (plant.color == PlantData.Color.Red)
            baseVal *= 1.5f;
        
        return baseVal;
    }
}
