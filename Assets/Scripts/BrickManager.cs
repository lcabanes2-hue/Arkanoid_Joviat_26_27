using UnityEngine;

public class BrickManager : MonoBehaviour
{
    public GameObject brickPrefab;

    [Min(1)] public int columns = 7;
    [Min(1)] public int startRows = 3;
    [Min(1)] public int maxRows = 7;
    [Min(0f)] public float spacing = 0.2f;

    public int CreateBricks(int level)
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        int rows = Mathf.Min(startRows + level - 1, maxRows);

        SpriteRenderer brickRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        Vector3 brickSize = Vector3.Scale(brickRenderer.sprite.bounds.size, brickPrefab.transform.localScale);
        float stepX = Mathf.Abs(brickSize.x) + spacing;
        float stepY = Mathf.Abs(brickSize.y) + spacing;
        float startX = -(columns - 1) * stepX / 2f;

        int count = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject brick = Instantiate(brickPrefab, transform);
                brick.transform.localPosition = new Vector3(startX + column * stepX, -row * stepY, 0f);
                brick.GetComponent<Brick>().Setup(RandomResistance(level));
                count++;
            }
        }
        return count;
    }

    int RandomResistance(int level)
    {
        float chance3 = Mathf.Min(0.1f * (level - 1), 0.4f);
        float chance2 = Mathf.Min(0.2f + 0.1f * (level - 1), 0.4f);
        float r = Random.value;

        if (r < chance3) return 3;
        if (r < chance3 + chance2) return 2;
        return 1;
    }
}
