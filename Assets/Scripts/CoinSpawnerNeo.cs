using UnityEngine;

public class CoinSpawnerNeo : MonoBehaviour
{

    public GameObject spawner;
    public GameObject coin;
    public int coinCap = 4;
    public int coinCount = 0;
    public float spawnTime = 5.0f;
    float timeTime = 0.0f;
    bool SpawnCoinLoop = false;

    //
    public GameObject shield;
    public bool shieldSpawn = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCoin();
    }

    // Update is called once per frame
    void Update()
    {
        timeTime += Time.deltaTime;
        if (coinCount == 0)
        {
            SpawnCoin();
        }

        if (timeTime > spawnTime && coinCount < coinCap)
        {
            SpawnCoin();
            timeTime = 0.0f;
        }

        else if(timeTime > spawnTime && coinCount >= coinCap)
        {
            timeTime = 0.0f;
        }
    }

    public void SpawnCoin()
    {
        float xpos = Random.Range(-10.0f, 10.0f);
        float zpos = Random.Range(-10.0f, 10.0f);
        Instantiate(coin, new Vector3(xpos, spawner.transform.position.y, zpos), spawner.transform.rotation);
        coinCount++;
    }

    public void SpawnShield()
    {
        float xpos = Random.Range(-10.0f, 10.0f);
        float zpos = Random.Range(-10.0f, 10.0f);
        Instantiate(shield, new Vector3(xpos, spawner.transform.position.y, zpos), spawner.transform.rotation);
        shieldSpawn = true;
    }
}
