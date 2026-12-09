using UnityEngine;

public class SpawnMeteor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject meteor;
    public float xlimit = 7;
    public float minDelay = 1;
    public float maxDelay = 3;
    void Start()
    {
        Spawn();
        
    }
    void Spawn() {
        Instantiate(meteor, transform.position + new Vector3(Random.Range(-xlimit, xlimit),0,0), Quaternion.identity);
        Invoke("Spawn", Random.Range(minDelay,maxDelay));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
