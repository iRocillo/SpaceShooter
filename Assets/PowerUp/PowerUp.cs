using UnityEngine;

public enum PowerUpType { TripleShot, ExtraLife};

public class PowerUp : MonoBehaviour
{

    [SerializeField] PowerUpType type;
    [SerializeField] float speed = -2f;
    [SerializeField] float lifeTime = 20f;
    [SerializeField] float tripleShotDuration = 10f;

    [Header("Audio")]
    [SerializeField] AudioClip powerupClip;
    [SerializeField, Range(0f, 1f)] float powerupVolume = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TwinBee player = collision.GetComponentInParent<TwinBee>();
        SfxPlayer.Play(powerupClip, powerupVolume);
        if(player != null)
        {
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
        else if(!collision.GetComponentInParent<Shot>() && !collision.GetComponentInParent<Enemy>())
            Destroy(gameObject);
    }
}
