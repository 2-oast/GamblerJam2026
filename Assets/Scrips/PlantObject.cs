using System.Collections;
using UnityEngine;

public class PlantObject : DraggableObject
{
    public AudioSource source;
    public PlantSO plant;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        if (!TryGetComponent<SpriteRenderer>(out spriteRenderer))
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

        StartCoroutine(Initialize());
    }

    internal override void OnMouseDown()
    {
        base.OnMouseDown();

        spriteRenderer.sortingOrder =  GameController.gameController.highestLayer++;
    }

    IEnumerator Initialize()
    {
        yield return null;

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
                source.Play();
                transform.position = position;
                GridManager.gridManager.CreatePlant(coord, plant);
                GameController.gameController.cardCount--;
                Destroy(gameObject);
                break;
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDragging)
            return;

        if (collision.transform.CompareTag("Destroy Card"))
        {
            IInteractCard interactCard = collision.transform.GetComponent<IInteractCard>();
            interactCard.OnInteract(plant);

            Destroy(gameObject);
        }
    }
}
