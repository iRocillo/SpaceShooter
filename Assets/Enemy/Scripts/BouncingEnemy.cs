using UnityEngine;

public class BouncingEnemy : Enemy
{

    [Header("Movement")]
    [SerializeField] float lateralSpeed = 3f;
    [SerializeField] float descendSpeed = 0f;
    [SerializeField] float stepDown = 0f;
    [SerializeField] float margin = 0.5f;

    private int direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //50% chance one direction or another
        direction = Random.value < 0.5f ? -1 : 1;
    }

    protected override void Move()
    {
        Vector3 pos = transform.position;
        pos.x += direction * lateralSpeed * Time.deltaTime;
        pos.y -= descendSpeed * Time.deltaTime;

        float left = ScreenBounds.Left + margin;
        float right = ScreenBounds.Right - margin;

        if (pos.x >= right)
        {
            pos.x = right;
            direction = -1;
            pos.y -= stepDown;
        }
        else if (pos.x <= left)
        {
            pos.x = left;
            direction = 1;
            pos.y -= stepDown;
        }

        transform.position = pos;

        if (pos.y < ScreenBounds.Bottom - 1f) Destroy(gameObject);
    }

}
