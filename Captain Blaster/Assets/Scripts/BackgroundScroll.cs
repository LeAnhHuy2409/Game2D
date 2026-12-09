using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float speed = -2;
    public float lower = -20;
    public float upper = 40;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, speed * Time.deltaTime,0);
        if (transform.position.y < lower)
        {
            transform.Translate(0, upper, 0);
        }
        
    }
}
