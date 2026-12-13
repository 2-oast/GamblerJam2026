using UnityEngine;

public class WateringCanObject : DraggableObject
{
    public float time;
    public float coolDown;
    [SerializeField]
    private bool usable;
    public Animator animator;
    public AudioSource source;
    private float currentTime;
    void Update()
    {
        currentTime -= Time.deltaTime;

        if (currentTime < 0)
            usable = true;
        else
            usable = false;
    }

    internal override void OnMouseUp()
    {
        base.OnMouseUp();

        if (!usable)
            return;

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
                plant.AdvanceGrowth(time);
                animator.SetTrigger("Water");
                source.Play();
                currentTime = coolDown;

                break;
            }
        }
    }
}
