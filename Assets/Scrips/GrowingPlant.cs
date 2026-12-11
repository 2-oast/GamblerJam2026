using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GrowingPlant : MonoBehaviour
{
    public Sprite[] growthSprites;
    public PlantSO plantSO;
    public Vector2Int coord;
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private SpriteRenderer bud;
    public bool isMature = false;
    private int stage = 0;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        bud = transform.GetChild(0).GetComponent<SpriteRenderer>();
        StartCoroutine(Initialize());
    }

    IEnumerator Initialize()
    {
        yield return null;

        spriteRenderer.sprite = growthSprites[0];

    }

    public void Grow()
    {
        stage++;

        spriteRenderer.sprite = growthSprites[stage];
    }

    public void Mature()
    {
        isMature = true;
        CircleCollider2D collider = gameObject.AddComponent<CircleCollider2D>();
        spriteRenderer.sprite = growthSprites[growthSprites.Length - 1];
        bud.sprite = plantSO.sprite;
        collider.radius = (GridManager.gridManager.cellSize / 2) - 0.2f;
    }

    public void OnMouseDown()
    {
        if (!isMature)
            return;
        
        GameObject go = Instantiate(Resources.Load<GameObject>("Card"));
        PlantObject po = go.GetComponent<PlantObject>();

        po.plant = plantSO;
        go.transform.position = gameObject.transform.position;
        go.name = transform.name;

        GridManager.gridManager.grid[coord] = new Empty();
        Destroy(gameObject);
    }
}
