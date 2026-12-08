using UnityEngine;

public class Shot : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * Time.deltaTime * speed;

        if (transform.position.y > ScreenBounds.Top)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Enemy>() != null)
            Destroy(gameObject);
    }
}
