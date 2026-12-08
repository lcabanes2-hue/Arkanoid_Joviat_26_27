using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 10;
    public KeyCode keyLeft;
    public KeyCode keyRight;
    public float bigScale = 1.6f;

    public GameObject border_right;
    public GameObject border_left;

    [HideInInspector] public float direction = 0;

    private Rigidbody2D rb;
    private Vector3 normalScale;
    private float bigTimer = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        normalScale = transform.localScale;
    }

    void Update()
    {
        if (bigTimer > 0)
        {
            bigTimer -= Time.deltaTime;
            if (bigTimer <= 0)
            {
                ResetSize();
            }
        }
    }

    private void FixedUpdate()
    {
        direction = 0;
        if (Input.GetKey(keyRight) || Input.GetKey(KeyCode.RightArrow))
        {
            direction += 1;
        }
        if (Input.GetKey(keyLeft) || Input.GetKey(KeyCode.LeftArrow))
        {
            direction -= 1;
        }

        float halfWidth = GetComponent<Collider2D>().bounds.extents.x;
        float minX = border_left.GetComponent<Collider2D>().bounds.max.x + halfWidth;
        float maxX = border_right.GetComponent<Collider2D>().bounds.min.x - halfWidth;

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x + direction * speed * Time.fixedDeltaTime, minX, maxX);
        rb.MovePosition(pos);
    }

    public void Expand(float time)
    {
        transform.localScale = new Vector3(normalScale.x * bigScale, normalScale.y, normalScale.z);
        bigTimer = time;
    }

    public void ResetSize()
    {
        if (normalScale == Vector3.zero) return;

        transform.localScale = normalScale;
        bigTimer = 0;
    }
}
