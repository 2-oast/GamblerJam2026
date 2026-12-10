using UnityEngine;
using System;

public class GridPlant : GridObject
{
    public PlantSO plant;
    public GrowingPlant growingPlant;
    public float growthTimer;
    public bool isMature;
    private float progressInterval;
    private float currentProgress;
    public GridPlant(PlantSO plantSO, Vector2Int coord)
    {
        plant = plantSO;
        currentType = ObjectType.Plant;
        growthTimer = plantSO.growthTime;
        
        GameObject plantGO = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Growing Plant"));

        plantGO.transform.parent = GridManager.gridManager.transform;
        growingPlant = plantGO.AddComponent<GrowingPlant>();

        growingPlant.growthSprites = plant.growthSprites;
        growingPlant.plantSO = plant;
        growingPlant.coord = coord;

        growthTimer = plant.growthTime;
        progressInterval = growthTimer / (plant.growthSprites.Length - 1);
        currentProgress = progressInterval;

        isMature = false;
    }

    public void AdvanceGrowth(float time)
    {
        if (isMature)
            return;
        
        growthTimer -= time;
        currentProgress -= time;

        if (growthTimer < 0)
        {
            isMature = true;
            growingPlant.Grow();
            growingPlant.Mature();
            return;
        }

        if (currentProgress < 0)
        {
            currentProgress = progressInterval;
            growingPlant.Grow();
        }
    }
}