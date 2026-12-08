using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] protected float speed = -10f;
    [SerializeField] protected float lifeTime = 10f;
    [SerializeField] private int points = 100;
 
    [Header("Power-ups")]
    [SerializeField] GameObject[] powerUpPrefabs;
    [SerializeField, Range(0f, 1f)] float dropChance = 0.2f;

    [Header("Audio")]
    [SerializeField] AudioClip deathClip;
    [SerializeField, Range(0f, 1f)] float deathVolume = 0.5f;

    public static event Action<int> OnEnemyKilled;

    bool isDead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        if(lifeTime > 0f) Destroy(gameObject, this.lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        if (transform.position.y < ScreenBounds.Bottom)
            Destroy(gameObject);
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
                    SfxPlayer.Play(deathClip, deathVolume);
                    OnEnemyKilled?.Invoke(points);
                    TryDropPowerUp();
                }
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Move()
    {
        transform.position += Vector3.up * Time.deltaTime * this.speed;
    }

    void TryDropPowerUp()
    {
        if (powerUpPrefabs.Length > 0 && UnityEngine.Random.value < dropChance)
        {
            GameObject prefab = powerUpPrefabs[UnityEngine.Random.Range(0, this.powerUpPrefabs.Length)];
            Instantiate(prefab, transform.position, Quaternion.identity);
        }
    }
}
