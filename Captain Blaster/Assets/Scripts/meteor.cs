using UnityEngine;

public class meteor : MonoBehaviour
{
    float speed;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = Random.Range(-1, -5);
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(0, speed); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
