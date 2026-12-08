using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private GameManager gm;

    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ball b = other.GetComponent<Ball>();
        if (b != null)
        {
            gm.BallLost(b);
        }
        else if (other.GetComponent<PowerUp>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}
