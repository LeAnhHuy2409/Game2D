using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GameManager gameManager;
    public float speed = 10;
    Rigidbody2D rb;
    AudioSource boom;
    void Start()
    {
        boom = GetComponent<AudioSource>();
        gameManager = FindAnyObjectByType<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(0, speed);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        boom.Play();
        Destroy(collision.gameObject);
        Destroy(gameObject);
        gameManager.AddScore();
    }
}
