using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{

    [Header("Lives")]
    [SerializeField] int defaultLives = 3;
    [SerializeField] float invulnerabilityTime = 1f;

    [Header("Prefabs")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Power-Ups")]
    [SerializeField] float spreadAngle = 15f;

    [Header("Bounds")]
    [SerializeField] float boundsMargin = 0.3f;

    [Header("Audio")]
    [SerializeField] AudioClip shotClip;
    [SerializeField, Range(0f, 1f)] float shotVolume = 0.5f;
    [SerializeField] AudioClip hitClip;
    [SerializeField, Range(0f, 1f)] float hitVolume = 0.6f;


    public int CurrentLives { get; private set; }
    public float CurrentInvulnerabilityTime { get; private set; }
    public event Action<int> OnLivesChanged;
    Vector2 rawMovement;
    bool mustShot = false;
    float tripleShotUntil;

    private void Awake()
    {
        this.CurrentLives = defaultLives;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            mustShot = false;
            return;
        }

        if (mustShot)
        {
            mustShot = false;
            Fire();
        }
    }

    private void FixedUpdate()
    {
        Vector3 newPosition = transform.position + (Vector3)(rawMovement * 10f) * Time.deltaTime;
        transform.position = ScreenBounds.Clamp(newPosition, boundsMargin);
    }

    void Fire()
    {
        SfxPlayer.Play(shotClip, shotVolume);
        Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        if(Time.time < tripleShotUntil)
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, spreadAngle));
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, -spreadAngle));
        }
    }

    public void ActivateTripleShot(float duration)
    {
        tripleShotUntil = Time.time + duration;
    }

    public void AddLife(int amount)
    {
        CurrentLives = CurrentLives + amount;
        OnLivesChanged?.Invoke(CurrentLives);
    }


    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();

    }
    
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<Enemy>() != null) 
            TakeDamage(1);
    }

    public void TakeDamage(int damage)
    {
        if (Time.time >= invulnerabilityTime) {
            SfxPlayer.Play(hitClip, hitVolume);
            this.CurrentInvulnerabilityTime = Time.time + invulnerabilityTime;
            this.CurrentLives = Math.Max(0, this.CurrentLives - damage);
            OnLivesChanged?.Invoke(this.CurrentLives);
            if (this.CurrentLives == 0)
                Die();
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
