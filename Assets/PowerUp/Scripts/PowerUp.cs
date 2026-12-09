using UnityEngine;

public enum PowerUpType { TripleShot, ExtraLife};

public class PowerUp : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] PowerUpType type;
    [SerializeField] float speed = -2f;
    [SerializeField] float tripleShotDuration = 10f;

    [Header("Audio")]
    [SerializeField] AudioClip powerupClip;
    [SerializeField, Range(0f, 1f)] float powerupVolume = 0.5f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;

        if (transform.position.y < ScreenBounds.Bottom)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponentInParent<Player>();
        
        if(player != null)
        {
            SfxPlayer.Play(powerupClip, powerupVolume);
            switch (type)
            {
                case PowerUpType.TripleShot:
                    player.ActivateTripleShot(tripleShotDuration);
                    break;
                case PowerUpType.ExtraLife:
                    player.AddLife(1);
                    break;
            }
            Destroy(gameObject);
        }
    }
}
