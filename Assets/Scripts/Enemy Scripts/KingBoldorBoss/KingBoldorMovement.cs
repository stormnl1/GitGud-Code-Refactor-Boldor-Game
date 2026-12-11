using UnityEngine;

public class KingBoldorMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private GameObject player;

    [Header("Circular Movement Settings")]
    [SerializeField] private float circleRadius = 15f;
    [SerializeField] private float lookAheadAngle = 30f;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float steeringStrength = 3f; // How fast the rb adjusts it's velocity when moving to a new direction

    private void FixedUpdate()
    {
        CircleMovement();
        //ChasePlayer();
    }

    private void CircleMovement()
    {
        // Get KingBoldor's position relative to the arena center
        Vector3 _bossPos = rb.position - arenaCenter.position;

        // Calculate its current angle around the center
        float _currentAngle = Mathf.Atan2(_bossPos.z, _bossPos.x);

        // Calculate a target angle slightly ahead of the boss
        float _targetAngle = _currentAngle + lookAheadAngle * Mathf.Deg2Rad;

        // Convert _targetAngle to a position along the circle
        Vector3 _targetPosition = arenaCenter.position + new Vector3(Mathf.Cos(_targetAngle) * circleRadius, 0f, Mathf.Sin(_targetAngle) * circleRadius);

        // Steer towards the target
        MoveTowards(_targetPosition);
    }

    private void MoveTowards(Vector3 target)
    {
        Vector3 _direction = target - rb.position;
        _direction.y = 0f; // Ignore y 

        Vector3 _desiredVelocity = _direction * moveSpeed;

        Vector3 _currentVelocity = rb.linearVelocity;
        _currentVelocity.y = 0f; // Ignore y

        Vector3 _steering = _desiredVelocity - _currentVelocity;

        rb.AddForce(_steering * steeringStrength, ForceMode.Acceleration);
    }

    private void ChasePlayer()
    {
        Vector3 lookDirection = player.transform.position - transform.position; 
        rb.AddForce(lookDirection * moveSpeed, ForceMode.Acceleration); 
    }
}
