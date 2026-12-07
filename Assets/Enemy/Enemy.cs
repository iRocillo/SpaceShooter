using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private int points = 100;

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
            isDead = true;

            if (collision.GetComponentInParent<Shot>() != null)
                OnEnemyKilled?.Invoke(this.points);

            Destroy(gameObject);
        }
    }
}
