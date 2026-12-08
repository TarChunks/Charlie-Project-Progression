using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public Rigidbody playerrb;
    public PlayerMovement movement;
    public CoinSpawnerNeo spawner;
    public int coinWinCount = 0;
    int powerupCount = 0;
    float gracePeriodTimer;
    public float gracePeriodTime = 2.0f;

    private void Start()
    {
        movement.gameObject.GetComponent<PlayerMovement>();
        spawner.gameObject.GetComponent<CoinSpawnerNeo>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Star"))
        {
            movement.PlayerDie();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            //int pos = other.gameObject.GetComponent<Coin>().position;
            //spawner.ResetSpawn(pos);
            spawner.coinCount--;
            coinWinCount++;
            powerupCount++;
            Debug.Log("Coins: " + coinWinCount);
            Destroy(other.gameObject);

            if(coinWinCount == 10)
            {
                movement.PlayerWin();
            }

            if (powerupCount >= 5 && spawner.shieldSpawn == false)
            {
                spawner.SpawnShield();
                powerupCount = 0;
            }
        }

        if (other.gameObject.CompareTag("Power Up"))
        {
            movement.PlayerShield();
            spawner.shieldSpawn = false;
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Star"))
        {
            movement.PlayerDie();
        }
    }
}
