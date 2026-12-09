using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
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

    [Header("Power-Ups Shooting")]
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
    private Vector2 rawMovement;
    private bool mustShot = false;
    private float tripleShotUntil;

    private void Awake()
    {
        CurrentLives = defaultLives;
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale > 0f && mustShot)
        {
            Fire();
        }
        
        mustShot = false;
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
            CurrentInvulnerabilityTime = Time.time + invulnerabilityTime;
            CurrentLives = Math.Max(0, CurrentLives - damage);
            OnLivesChanged?.Invoke(CurrentLives);
            if (CurrentLives == 0)
                Die();
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
