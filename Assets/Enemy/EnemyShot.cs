using Unity.VisualScripting;
using UnityEngine;

public class EnemyShot : MonoBehaviour
{

    [SerializeField] float speed = 4f;
    [SerializeField] float lifeTime = 6f;
    [SerializeField] int damage = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * this.speed;

        if (transform.position.y < ScreenBounds.Bottom) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TwinBee player = collision.GetComponentInParent<TwinBee>();
        if(player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        } 
    }
}
