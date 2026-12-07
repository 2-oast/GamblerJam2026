using System;
using UnityEngine;

public abstract class GridObject
{
    public enum ObjectType
    {
        Empty,
        Plant,
    }

    public ObjectType currentType;
}

public class Empty : GridObject
{
    public Empty()
    {
        currentType = ObjectType.Empty;
    }
}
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

        GameObject plantGO = new GameObject(plantSO.name);

        plantGO.transform.parent = GridManager.gridManager.transform;
        plantGO.AddComponent<SpriteRenderer>();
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

