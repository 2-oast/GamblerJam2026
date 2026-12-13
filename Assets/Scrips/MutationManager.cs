using System;
using System.Collections.Generic;
using UnityEngine;

public class MutationManager : MonoBehaviour
{
    public MutationSO[] mutationPatterns;
    public PlantSO[] plants;
    private List<ApprovedPattern> approvedPatterns = new List<ApprovedPattern>();
    public static MutationManager mutationManager;

    void Awake()
    {
        mutationManager = this;
    }

    public void AdvanceGeneration()
    {
        approvedPatterns.Clear();

        foreach(MutationSO mutation in mutationPatterns)
        {
            int offsetX = mutation.size.x - 1;
            int offsetY = mutation.size.y - 1;

            for(int x = 0; x < GridManager.gridManager.gridSize - offsetX; x++)
            {
                for(int y = 0; y < GridManager.gridManager.gridSize - offsetY; y++)
                {
                    Vector2Int coord = new Vector2Int(x, y);

                    if (CheckPattern(mutation, coord))
                    {
                        approvedPatterns.Add(new ApprovedPattern(coord, mutation));
                    }
                }
            }
        }

        ApplyPatterns();
    }

    bool CheckPattern(MutationSO mutation, Vector2Int coord)
    {
        int sizeX = mutation.size.x;
        int sizeY = mutation.size.y;

        int i = 0;

        for(int x = 0; x < sizeX; x++)
        {
            for(int y = 0; y < sizeY; y++)
            {
                if (!CheckCoord(new Vector2Int(coord.x + x, coord.y + y), mutation.mutationPattern[i]))
                    return false;

                i++;
            }
        }

        if (UnityEngine.Random.value > mutation.chance)
            return false;

        return true;
    }

    bool CheckCoord(Vector2Int coord, MutationSO.MutationIdentity identity)
    {
        GridObject gridObject = GridManager.gridManager.grid[coord];
        //Debug.Log($"{coord} {gridObject.currentType} {identity.empty}");

        if (gridObject.currentType == GridObject.ObjectType.Empty && identity.empty)
            return true;
        
        if (gridObject.currentType != GridObject.ObjectType.Empty && identity.empty)
            return false;
        
        GridPlant plant;

        if (gridObject.currentType == GridObject.ObjectType.Plant)
            plant = gridObject as GridPlant;
        else
            return false;
        
        if (plant.isMature)
            return false;
        
        if (plant.plant.plantData.shape == identity.shape && plant.plant.plantData.color == identity.color)
            return true;

        return false;
    }

    void ApplyPatterns()
    {
        foreach(ApprovedPattern pattern in approvedPatterns)
        {
            MutationSO mutation = pattern.mutation;
            Vector2Int coord = pattern.coord;

            List<GridPlant> activePlants = new List<GridPlant>();

            int sizeY = mutation.size.y;
            int sizeX = mutation.size.x;

            Vector2Int target = new Vector2Int(-1, -1);

            int i = 0;

            for(int x = 0; x < sizeX; x++)
            {
                for(int y = 0; y < sizeY; y++)
                {
                    MutationSO.MutationIdentity identity = mutation.mutationPattern[i];
                    Vector2Int gridCoord = new Vector2Int(coord.x + x, coord.y + y);

                    if (identity.target)
                        target = gridCoord;

                    if (!identity.active || identity.empty)
                    {
                        i++;
                        continue;
                    }

                    GridPlant plant = GridManager.gridManager.grid[gridCoord] as GridPlant;

                    activePlants.Add(plant);

                    i++;
                }
            }

            if (target.x == -1)
                throw new System.Exception("Invalid Target");

            GridPlant[] activePlantsArray = activePlants.ToArray();

            CreatePlant(mutation, activePlantsArray, target);
        }
    }

    void CreatePlant(MutationSO mutation, GridPlant[] plants, Vector2Int target)
    {
        PlantData.Color color = mutation.outputColor;
        PlantData.Shape shape = mutation.outputShape;
        int number;

        switch(mutation.function)
        {
            case MutationSO.Function.Addition:
                int n1 = plants[0].plant.plantData.number;
                int n2 = plants[1].plant.plantData.number;
                number = SolveAddition(n1, n2);
                break;
            case MutationSO.Function.Subtraction:
                throw new NotImplementedException();
            case MutationSO.Function.Locked:
                number = mutation.outputNumber;
                break;
            default:
                number = 1;
                break;
        }

        if (mutation.minNumber != 0)
        {
            int total = 0;

            foreach (GridPlant plant in plants)
                total += plant.plant.plantData.number;
            
            if (total < mutation.minNumber)
                return;
        }

        PlantData newPlant = new PlantData(number, color, shape);
        PlantSO plantSO = FindPlant(newPlant);

        GridManager.gridManager.CreatePlant(target, plantSO);
    }

    PlantSO FindPlant(PlantData plantData)
    {
        foreach(PlantSO plantSO in plants)
        {
            if (plantSO.plantData == plantData)
                return plantSO;
        }

        return plants[0];
    }

    /// <summary>
    /// Worlds most advanced addition
    /// </summary>
    /// <param name="n1"></param>
    /// <param name="n2"></param>
    /// <returns>The product of addition with crazy rules</returns>
    int SolveAddition(int n1, int n2)
    {
        if (n1 + n2 <= 13)
            return n1 + n2;
        if (n1 + n2 == 14)
            return 1;
        if (Either(1, 14))
            return 15;
        if (n1 + n2 == 15)
            return 14;
        if (Either(11, 14))
            return 16;
        if (Either(12, 14))
            return 17;
        if (Either(13, 14))
            return 18;
        if (Either(12, 12))
            return 19;
        if (Either(12, 13))
            return 20;
        if (Either(13, 13))
            return 21;
        if (Either(14, 14))
            return 22;
        
        return 1;
        
        bool Either(int o1, int o2) => (n1 == o1 && n2 == o2) || (n1 == o2 && n2 == o1);
    }

    private struct ApprovedPattern
    {
        public Vector2Int coord;
        public MutationSO mutation;

        public ApprovedPattern(Vector2Int c, MutationSO m)
        {
            coord = c;
            mutation = m;
        }
    }
}
