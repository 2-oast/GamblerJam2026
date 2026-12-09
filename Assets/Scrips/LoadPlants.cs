using UnityEngine;

public class LoadPlants : MonoBehaviour
{
    public PlantSO[] loadedPlants;

    void Start()
    {
        loadedPlants = Resources.LoadAll<PlantSO>("Scriptable Objects/Plants");
        MutationManager.mutationManager.plants = loadedPlants;
    }
}