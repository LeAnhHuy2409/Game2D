using UnityEngine;

public class ShipControl : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    AudioSource shoot;
    public GameManager gameManager;
    public GameObject bullet;
    public float speed = 10f;
    public float xLimit = 7f;
    public float yLimit = 5f;
    public float reload = 0.5f;
    public float elapseTime = 0f;
    void Start()
    {
        shoot = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        elapseTime += Time.deltaTime;
        float xInput = Input.GetAxis("Horizontal");
        float yInput = Input.GetAxis("Vertical");

        transform.Translate(xInput * speed * Time.deltaTime, yInput * speed * Time.deltaTime,0);
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -xLimit, xLimit);
        position.y = Mathf.Clamp(position.y, -yLimit, yLimit);
        transform.position = position;

        if (Input.GetButtonDown("Jump") && elapseTime > reload ) {
            shoot.Play();
            Instantiate(bullet, transform.position + new Vector3(0,1.2f,0), Quaternion.identity);
            elapseTime = 0;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameManager.GameOver();
    }
}
