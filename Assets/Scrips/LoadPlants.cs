using UnityEngine;

public class LoadPlants : MonoBehaviour
{
    public PlantSO[] loadedPlants;
    public DialogueSO[] loadedDialogues;

    void Start()
    {
        loadedPlants = Resources.LoadAll<PlantSO>("Scriptable Objects/Plants");
        MutationManager.mutationManager.plants = loadedPlants;
        loadedDialogues = Resources.LoadAll<DialogueSO>("Scriptable Objects/Dialogue");
        DialogueManager.dialogueManager.dialogues = loadedDialogues;
    }
}