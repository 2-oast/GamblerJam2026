using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int gridSize;
    public float cellSize;
    public float mutationFrequency;
    private float mutationTimer;
    public Dictionary<Vector2Int, GridObject> grid = new Dictionary<Vector2Int, GridObject>();
    public Dictionary<Vector2Int, Vector2> gridWorld = new Dictionary<Vector2Int, Vector2>();
    public static GridManager gridManager;
    private Vector3 origin;
    [SerializeField]
    private Transform garden;
    [SerializeField]
    private SpriteRenderer gardenRenderer;


    void Awake()
    {
        mutationTimer = mutationFrequency;

        gridManager = this;

        transform.position = new Vector3(-(float)gridSize * cellSize / 2, -(float)gridSize * cellSize / 2, 1);
        garden.localPosition = new Vector3((float)gridSize * cellSize / 2, (float)gridSize * cellSize / 2, 1);
        garden.localScale = new Vector3(cellSize, cellSize);
        gardenRenderer.size = new Vector2Int(gridSize, gridSize);

        origin = transform.position;
    }
    void Start()
    {
        for(int x = 0; x < gridSize; x++)
        {
            for(int y = 0; y < gridSize; y++)
            {
                grid.Add(new Vector2Int(x, y), new Empty());
                gridWorld.Add(new Vector2Int(x, y), new Vector2(origin.x + (x * cellSize), origin.y + (y * cellSize)));
            }
        }
    }
    void Update()
    {
        AdvancePlants();

        mutationTimer -= Time.deltaTime;

        if (mutationTimer < 0)
        {
            MutationManager.mutationManager.AdvanceGeneration();
            mutationTimer = mutationFrequency;
        }
    }
    public void CreatePlant(Vector2Int coord, PlantSO plant)
    {
        GridPlant gridPlant = new GridPlant(plant, coord);

        grid[coord] = gridPlant;

        Vector3 worldPos = new Vector3(gridWorld[coord].x + (cellSize / 2), gridWorld[coord].y + (cellSize / 2), 0.5f);

        gridPlant.growingPlant.transform.position = worldPos;

        GameController.gameController.cardCount++;
    }

    void AdvancePlants()
    {
        GridObject[] gridArray = new GridObject[grid.Count];

        int i = 0;

        foreach (var kvp in grid)
        {
            gridArray[i] = kvp.Value;
            i++;
        }
    
        foreach(GridObject gridObject in gridArray)
        {
            if (gridObject.currentType != GridObject.ObjectType.Plant)
                continue;

            GridPlant plant = gridObject as GridPlant;

            plant.AdvanceGrowth(Time.deltaTime);
        }
    }

    void OnDrawGizmos()
    {
        foreach(var kvp in grid)
        {
            Vector2 coord = gridWorld[kvp.Key];
            GridObject gridObject = kvp.Value;
            GridObject.ObjectType type = gridObject.currentType;

            Color color;
            
            switch (type)
            {
                case GridObject.ObjectType.Empty:
                    color = Color.red;
                    break;
                case GridObject.ObjectType.Plant:
                    color = Color.blue;
                    break;
                default:
                    color = Color.black;
                    break;
            }

            Gizmos.color = color;
            Gizmos.DrawCube(new Vector3(coord.x + (cellSize / 2), coord.y + (cellSize / 2)), new Vector3(0.5f, 0.5f));
        }
    }
}
