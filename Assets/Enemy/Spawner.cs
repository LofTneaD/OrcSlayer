using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyObject;
    public Transform spawner;
    private float randomX;
    private float randomZ;
    Vector3 placeForSpawn;
    float spawnDelay = 3f;
    float nextSpawn;

    // Update is called once per frame
    void Update()
    {
        if(Time.time > nextSpawn)
        {
            nextSpawn   = Time.time + spawnDelay;
            randomX = Random.Range(-4, 4);
            randomZ = Random.Range(-4, 4);
            placeForSpawn = spawner.position;
            //placeForSpawn = new Vector3(randomX, transform.position.y, randomZ);
            GameObject enemy = Instantiate(enemyObject, placeForSpawn, Quaternion.identity);
        }
    }
}
