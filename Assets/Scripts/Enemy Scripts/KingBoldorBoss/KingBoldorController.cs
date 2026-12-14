using UnityEngine;

public class KingBoldorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private GameObject player;
    [SerializeField] private GameManager gameManager;

    [Header("Health Settings")]
    [SerializeField] private int bossHealth = 100;
    [SerializeField] private int maxHealth = 100;

    [Header("Circular Movement Settings")]
    [SerializeField] private float circleRadius = 15f;
    [SerializeField] private float lookAheadAngle = 30f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float steeringStrength = 3f; // How fast the rb adjusts it's velocity when moving to a new direction

    [Header("State Durations")]
    [SerializeField] private float circleDuration = 5f;
    [SerializeField] private float chaseDuration = 10f;

    public KingBoldorStateMachine StateMachine { get; private set; }
    public KingBoldorCircleState CircleState { get; private set; }
    public KingBoldorChaseState ChaseState { get; private set; }

    // Let states access the references and settings they need
    public Rigidbody Rigidbody => rb;
    public Transform ArenaCenter => arenaCenter;
    public GameObject Player => player;
    public float CircleRadius => circleRadius;
    public float LookAheadAngle => lookAheadAngle;
    public float MoveSpeed => moveSpeed;
    public float SteeringStrength => steeringStrength;

    // state duration 
    public float CircleDuration => circleDuration;
    public float ChaseDuration => chaseDuration;

    // Health 
    public float CurrentHealth => bossHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        // Create the machine and state objects
        StateMachine = new KingBoldorStateMachine();
        CircleState = new KingBoldorCircleState(this);
        ChaseState = new KingBoldorChaseState(this);

        // Enter the first state after both states have been created
        StateMachine.ChangeState(CircleState);
    }

    private void Update()
    {
        OnHealthDepleted();
    }

    private void FixedUpdate()
    {
        StateMachine.UpdatePhysics(Time.fixedDeltaTime);
    }

    public void ReverseCircleDirection()
    {
        lookAheadAngle *= -1;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // When the player collides with too little velocity
        if(collision.gameObject.CompareTag("Player") &&
        player.GetComponent<PlayerController>().IsInvincible == false)
        {
            gameManager.GameOver = true; 
        }

        // When the player collides with enough velocity
        if(collision.gameObject.CompareTag("Player") &&
        player.GetComponent<PlayerController>().IsInvincible)
        {
            bossHealth -= player.GetComponent<PlayerController>().DamageAmount;
        }
    }

    private void OnHealthDepleted()
    {
        if(bossHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}