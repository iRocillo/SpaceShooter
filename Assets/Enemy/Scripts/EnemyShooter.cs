using UnityEngine;

public class EnemyShooter : MonoBehaviour
{

    [Header("Shooting Stats")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPoint;
    [SerializeField] float minInterval = 1.5f;
    [SerializeField] float maxInterval = 3f;

    [Header("Audio")]
    [SerializeField] AudioClip shotClip;
    [SerializeField, Range(0f, 1f)] float shotVolume = 0.3f;

    float nextShotTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScheduleNext();
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.time >= nextShotTime)
        {
            SfxPlayer.Play(shotClip, shotVolume);
            ScheduleNext();
            if(transform.position.y <= ScreenBounds.Top)
            {
                Vector3 pos = shotPoint != null ? shotPoint.position : transform.position;
                Instantiate(shotPrefab, pos, Quaternion.identity);
            }
        }
    }

    void ScheduleNext()
    {
        nextShotTime = Time.time + Random.Range(minInterval, maxInterval);
    }
}
