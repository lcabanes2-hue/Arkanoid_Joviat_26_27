using UnityEngine;

public class Brick : MonoBehaviour
{
    public int maxHits = 1;
    public Color[] colors;
    public Sprite[] crackSprites;
    public SpriteRenderer crackRenderer;

    private int hits = 0;
    private bool destroyed = false;
    private GameManager gm;
    private SpriteRenderer sr;
    private Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    public void Setup(int resistance)
    {
        maxHits = resistance;
        hits = 0;
        col.isTrigger = gm.piercing;
        UpdateLook();
    }

    public void SetPiercing(bool active)
    {
        col.isTrigger = active;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Hit();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Ball>() != null)
        {
            Break();
        }
    }

    void Hit()
    {
        if (destroyed) return;

        hits++;
        if (hits >= maxHits)
        {
            Break();
        }
        else
        {
            gm.PlaySound(gm.brickHitSound, 0.5f);
            UpdateLook();
        }
    }

    void Break()
    {
        if (destroyed) return;

        destroyed = true;
        gm.PlaySound(gm.brickBreakSound, 0.6f);
        gm.BrickDestroyed(transform.position, maxHits);
        Destroy(gameObject);
    }

    void UpdateLook()
    {
        Color c = colors[Mathf.Clamp(maxHits - 1, 0, colors.Length - 1)];
        float damage = (float)hits / maxHits;
        float dark = 1f - damage * 0.45f;
        sr.color = new Color(c.r * dark, c.g * dark, c.b * dark, 1f);

        if (hits == 0)
        {
            crackRenderer.sprite = null;
        }
        else
        {
            crackRenderer.sprite = crackSprites[Mathf.Min(hits - 1, crackSprites.Length - 1)];
        }
    }
}
