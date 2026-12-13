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

    public void Initialize()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        bud = transform.GetChild(0).GetComponent<SpriteRenderer>();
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
        
        if (plantSO.plantData.number == 15)
            DialogueManager.dialogueManager.StartDialogue("Stabby Joker", true);
        if (plantSO.plantData.number == 20)
            DialogueManager.dialogueManager.StartDialogue("Emperex", true);
        
        GameObject go = Instantiate(Resources.Load<GameObject>("Card"));
        PlantObject po = go.GetComponent<PlantObject>();

        po.plant = plantSO;
        go.transform.position = gameObject.transform.position;
        go.name = transform.name;

        DialogueManager.dialogueManager.StartDialogue(plantSO.name, true);

        GridManager.gridManager.grid[coord] = new Empty();
        Destroy(gameObject);
    }
}
