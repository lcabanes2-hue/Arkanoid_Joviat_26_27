using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 8f;
    public float maxBounceAngle = 60f;
    public float minAngle = 20f;
    public float paddleInfluence = 15f;
    public Color normalColor = Color.white;
    public Color piercingColor = new Color(1f, 0.45f, 0.2f);

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GameManager gm;
    private bool moving = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    public void Launch()
    {
        float x = Random.Range(-0.35f, 0.35f);
        Launch(new Vector2(x, -1));
    }

    public void Launch(Vector2 direction)
    {
        moving = true;
        rb.linearVelocity = direction.normalized * speed;
    }

    public void Stop()
    {
        moving = false;
        rb.linearVelocity = Vector2.zero;
    }

    public Vector2 GetDirection()
    {
        return rb.linearVelocity.normalized;
    }

    public void SetPiercing(bool active)
    {
        if (active)
        {
            sr.color = piercingColor;
        }
        else
        {
            sr.color = normalColor;
        }
    }

    void FixedUpdate()
    {
        if (!moving) return;

        Vector2 direction = rb.linearVelocity.normalized;
        if (direction == Vector2.zero)
        {
            direction = Vector2.down;
        }

        float minY = Mathf.Sin(minAngle * Mathf.Deg2Rad);
        if (Mathf.Abs(direction.y) < minY)
        {
            float signY = direction.y >= 0 ? 1 : -1;
            float signX = direction.x >= 0 ? 1 : -1;
            direction = new Vector2(signX * Mathf.Sqrt(1 - minY * minY), signY * minY);
        }

        rb.linearVelocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Player player = other.gameObject.GetComponent<Player>();

        if (player != null)
        {
            if (transform.position.y > player.transform.position.y)
            {
                BounceOnPaddle(player);
            }
            gm.PlaySound(gm.paddleSound, 0.6f);
        }
        else if (other.gameObject.GetComponent<Brick>() == null)
        {
            gm.PlaySound(gm.wallSound, 0.4f);
        }
    }

    void BounceOnPaddle(Player player)
    {
        float halfWidth = player.GetComponent<Collider2D>().bounds.extents.x;
        float offset = (transform.position.x - player.transform.position.x) / halfWidth;
        offset = Mathf.Clamp(offset, -1, 1);

        float angle = offset * maxBounceAngle + player.direction * paddleInfluence;
        angle = Mathf.Clamp(angle, -maxBounceAngle, maxBounceAngle);

        Vector2 direction = Quaternion.Euler(0, 0, -angle) * Vector2.up;
        rb.linearVelocity = direction * speed;
    }
}
