using UnityEngine;

[CreateAssetMenu(fileName = "NewPlant", menuName = "Plant")]
public class PlantSO : ScriptableObject
{
    public PlantData plantData;
    public Sprite sprite;
    public Sprite[] growthSprites;
    public float growthTime;
    public void SpecialFunction()
    {
        //idk maybe u want to be special?
    }
}
