using TMPro;
using UnityEngine;

public enum PowerUpType
{
    MultiBall,
    ExtraLife,
    BigPaddle,
    Piercing
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float fallSpeed = 3f;
    public SpriteRenderer body;
    public TextMeshPro label;

    private GameManager gm;

    void Awake()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
    }

    public void SetType(PowerUpType newType)
    {
        type = newType;

        if (type == PowerUpType.MultiBall)
        {
            body.color = new Color(0.3f, 0.6f, 1f);
            label.SetText("M");
        }
        else if (type == PowerUpType.ExtraLife)
        {
            body.color = new Color(0.3f, 0.9f, 0.4f);
            label.SetText("+1");
        }
        else if (type == PowerUpType.BigPaddle)
        {
            body.color = new Color(1f, 0.85f, 0.2f);
            label.SetText("W");
        }
        else
        {
            body.color = new Color(1f, 0.45f, 0.2f);
            label.SetText("P");
        }
    }

    void Update()
    {
        if (transform.position.y < -7)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            gm.CollectPowerUp(type);
            Destroy(gameObject);
        }
    }
}
