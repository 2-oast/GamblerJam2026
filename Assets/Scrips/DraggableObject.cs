using System;
using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    public Vector2 upperBound;
    public Vector2 lowerBound;
    private Vector3 offset;

    [SerializeField]
    internal bool isDragging = false;
    [SerializeField]
    private float speed;

    virtual internal void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPos();
    }

    void OnMouseDrag()
    {
        isDragging = true;

        Vector3 testPos = Vector3.Lerp(transform.position, GetMouseWorldPos() + offset, speed);

        if (testPos.x > upperBound.x || testPos.y > upperBound.y||
            testPos.x < lowerBound.x || testPos.y < lowerBound.y)
            return;
        else
            transform.position = testPos;
    }
    virtual internal void OnMouseUp()
    {
        isDragging = false;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector2 mousePoint = Input.mousePosition;

        return new Vector3(Camera.main.ScreenToWorldPoint(mousePoint).x, Camera.main.ScreenToWorldPoint(mousePoint).y, 0);
    }

    internal void InteractWithGrid(Action interaction)
    {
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
                interaction();
                break;
            }
        }
    }
}