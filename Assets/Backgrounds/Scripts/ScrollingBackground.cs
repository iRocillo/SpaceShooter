using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{

    [SerializeField] float scrollSpeed = 0.5f;

    private float tileHeight;
    private Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        tileHeight = GetComponent<SpriteRenderer>().sprite.bounds.size.y;
    }

    // Update is called once per frame
    void Update()
    {
        float offset = Mathf.Repeat(Time.time * scrollSpeed, tileHeight);
        transform.position = startPos + Vector3.down * offset;
    }
}
