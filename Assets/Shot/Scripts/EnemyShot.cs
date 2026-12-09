using Unity.VisualScripting;
using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] float speed = 4f;
    [SerializeField] int damage = 1;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * Time.deltaTime * this.speed;

        if (transform.position.y < ScreenBounds.Bottom) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponentInParent<Player>();
        if(player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        } 
    }
}
