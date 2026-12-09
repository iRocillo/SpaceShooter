using UnityEngine;

public class Shot : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float speed = 5f;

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
