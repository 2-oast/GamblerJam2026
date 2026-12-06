using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int gridSize;
    public int cellSize;
    public Dictionary<Vector2Int, GridObject> grid = new Dictionary<Vector2Int, GridObject>();
    public Dictionary<Vector2Int, Vector2> gridWorld = new Dictionary<Vector2Int, Vector2>();
    public static GridManager gridManager;
    private Vector3 origin;
    [SerializeField]
    private Transform garden;

    void Awake()
    {
        gridManager = this;

        garden.localPosition = new Vector3((float)gridSize / 2, (float)gridSize / 2, 1);
        garden.localScale = new Vector3(gridSize, gridSize, 1);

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
    void FixedUpdate()
    {
        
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
            Gizmos.DrawCube(new Vector3(coord.x + 0.5f, coord.y + 0.5f), new Vector3(0.5f, 0.5f));
        }
    }
}
