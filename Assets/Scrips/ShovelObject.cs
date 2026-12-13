using UnityEngine;

public class ShovelObject : DraggableObject
{
    public AudioSource source;
    internal override void OnMouseUp()
    {
        base.OnMouseUp();

        foreach(var kvp in GridManager.gridManager.grid)
        {
            Vector2Int coord = kvp.Key;
            GridObject gridObject = kvp.Value;

            Vector2 position = GridManager.gridManager.gridWorld[coord];

            if (gridObject.currentType != GridObject.ObjectType.Plant)
                continue;
            
            Vector2 offset = new Vector2(transform.position.x, transform.position.y) - position;
            //offset = new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));

            if (offset.x < 0 || offset.y < 0)
                continue;

            if (offset.x < GridManager.gridManager.cellSize && offset.y < GridManager.gridManager.cellSize)
            {
                GridPlant plant = GridManager.gridManager.grid[coord] as GridPlant;
                
                source.Play();
                DialogueManager.dialogueManager.StartDialogue("Shovel", true);
                Destroy(plant.growingPlant.gameObject);
                GridManager.gridManager.grid[coord] = new Empty();
                GameController.gameController.cardCount--;

                break;
            }
        }
    }


}
