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
    private Vector2Int coord;
    private const float ACE_SPREAD = 0.12f;
    public GridPlant(PlantSO plantSO, Vector2Int c)
    {
        plant = plantSO;
        currentType = ObjectType.Plant;
        growthTimer = plantSO.growthTime;
        coord = c;
        
        GameObject plantGO = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Growing Plant"));

        plantGO.transform.parent = GridManager.gridManager.transform;
        growingPlant = plantGO.AddComponent<GrowingPlant>();

        growingPlant.growthSprites = plant.growthSprites;
        growingPlant.plantSO = plant;
        growingPlant.coord = coord;

        growthTimer = plant.growthTime;
        progressInterval = growthTimer / (plant.growthSprites.Length - 1);
        currentProgress = progressInterval;

        growingPlant.Initialize();

        isMature = false;
    }

    public void AdvanceGrowth(float time)
    {
        if (isMature)
            return;
        
        growthTimer -= time;
        currentProgress -= time;

        if (plant.plantData.number == 1 && UnityEngine.Random.value < ACE_SPREAD * time)
            AceSpread();

        if (growthTimer < 0)
        {
            isMature = true;
            growingPlant.Grow();
            growingPlant.Mature();
            return;
        }

        if (currentProgress < 0)
        {
            currentProgress += progressInterval;
            growingPlant.Grow();
        }
    }

    void AceSpread()
    {
        Vector2Int dir;

        float value = UnityEngine.Random.value;

        if (value < 0.25f)
            dir = Vector2Int.down;
        else if (value < 0.5f)
            dir = Vector2Int.up;
        else if (value < 0.75f)
            dir = Vector2Int.left;
        else
            dir = Vector2Int.right;

        if (CheckGrid(dir))
            GridManager.gridManager.CreatePlant(coord + dir, plant);
    }

    bool CheckGrid(Vector2Int dir)
    {
        Vector2Int newCoord = coord + dir;

        if (newCoord.x < 0 || newCoord.y < 0 ||
            newCoord.x >= GridManager.gridManager.gridSize || newCoord.y >= GridManager.gridManager.gridSize)
            return false;
        
        GridObject gridObject = GridManager.gridManager.grid[newCoord];

        if (gridObject.currentType == ObjectType.Empty)
            return true;

        return false;
    }
}