using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    private Vector3 offset;

    [SerializeField]
    internal bool isDragging = false;
    [SerializeField]
    private float speed;

    void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPos();
    }

    void OnMouseDrag()
    {
        isDragging = true;

        transform.position = Vector3.Lerp(transform.position, GetMouseWorldPos() + offset, speed);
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
}