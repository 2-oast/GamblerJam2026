using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlantObject : DraggableObject
{
    public PlantSO plant;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = plant.sprite;
    }
    internal override void OnMouseUp()
    {
        base.OnMouseUp();

        foreach(var kvp in GridManager.gridManager.grid)
        {
            Vector2Int coord = kvp.Key;
            GridObject gridObject = kvp.Value;

            Vector2 position = GridManager.gridManager.gridWorld[coord];

            if (gridObject.currentType != GridObject.ObjectType.Empty)
                continue;
            
            Vector2 offset = new Vector2(transform.position.x, transform.position.y) - position;
            //offset = new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));

            if (offset.x < 0 || offset.y < 0)
                continue;

            if (offset.x < GridManager.gridManager.cellSize && offset.y < GridManager.gridManager.cellSize)
            {
                transform.position = position;
                GridManager.gridManager.grid[coord] = new GridPlant();
                break;
            }
        }
    }
}
