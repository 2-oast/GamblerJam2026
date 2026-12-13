using UnityEngine;

public class Seller : MonoBehaviour, IInteractCard
{
    public AudioSource source;
    public void OnInteract(PlantSO plant)
    {
        source.Play();
        GameController.gameController.cardCount--;
        GameController.gameController.money += Mathf.FloorToInt(Evaluate(plant.plantData));

        if (plant.plantData.color == PlantData.Color.Red && plant.plantData.shape == PlantData.Shape.Heart
            && plant.plantData.number == 22)
            DialogueManager.dialogueManager.StartDialogue("You can", true);
    }

    float Evaluate(PlantData plant)
    {
        float baseVal = Mathf.Pow(1.25f, plant.number + 1) - 1;

        if (plant.shape == PlantData.Shape.Heart && plant.color == PlantData.Color.Red)
            baseVal *= 2.2f;
        
        if (plant.color == PlantData.Color.Black && plant.shape == PlantData.Shape.Heart)
            baseVal *= 1.5f;

        if (plant.color == PlantData.Color.Red && plant.shape == PlantData.Shape.NotHeart)
            baseVal *= 3.1f;
        
        return baseVal;
    }
}
