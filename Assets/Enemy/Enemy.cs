using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private int points = 100;

    [Header("Power-ups")]
    [SerializeField] GameObject[] powerUpPrefabs;
    [SerializeField, Range(0f, 1f)] float dropChance = 0.2f;

    public static event Action<int> OnEnemyKilled;

    bool isDead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, this.lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * this.speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isDead) {

            bool hitByShot = collision.GetComponentInParent<Shot>() != null;
            bool hitPlayer = collision.GetComponentInParent<TwinBee>() != null;
            if(hitByShot || hitPlayer)
            {
                isDead = true;
                if (hitByShot)
                {
                    OnEnemyKilled?.Invoke(points);
                    TryDropPowerUp();
                }
                Destroy(gameObject);
            }
        }
    }

    void TryDropPowerUp()
    {
        if(this.powerUpPrefabs.Length != 0 || UnityEngine.Random.value > this.dropChance)
        {
            GameObject prefab = powerUpPrefabs[UnityEngine.Random.Range(0, this.powerUpPrefabs.Length)];
            Instantiate(prefab, transform.position, Quaternion.identity);
        }
    }
}
