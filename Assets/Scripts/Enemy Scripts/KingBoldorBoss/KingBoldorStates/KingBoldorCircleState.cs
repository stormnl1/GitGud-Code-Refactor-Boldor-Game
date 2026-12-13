using UnityEngine;

public class KingBoldorCircleState : KingBoldorState
{
    private float stateTimer;

    public KingBoldorCircleState(KingBoldorController boss) : base(boss)
    {
    }

    public override void Enter()
    {
        stateTimer = 0f;
    }

    public override void UpdatePhysics(float deltaTime)
    {
        CircleMovement();
        stateTimer += deltaTime;

        if (stateTimer >= boss.CircleDuration)
        {
            boss.StateMachine.ChangeState(boss.ChaseState);
        }
    }

    private void CircleMovement()
    {
        // Get KingBoldor's position relative to the arena center.
        Vector3 _bossPos = boss.Rigidbody.position - boss.ArenaCenter.position;

        // Calculate its current angle around the center.
        float _currentAngle = Mathf.Atan2(_bossPos.z, _bossPos.x);

        // Calculate a target angle slightly ahead of the boss.
        float _targetAngle =
            _currentAngle + boss.LookAheadAngle * Mathf.Deg2Rad;

        // Convert the target angle to a position along the circle.
        Vector3 _targetPosition = boss.ArenaCenter.position + new Vector3(Mathf.Cos(_targetAngle) * boss.CircleRadius, 0f, Mathf.Sin(_targetAngle) * boss.CircleRadius);

        MoveTowards(_targetPosition);
    }

    private void MoveTowards(Vector3 target)
    {
        Vector3 _direction = target - boss.Rigidbody.position;
        _direction.y = 0f;

        Vector3 _desiredVelocity = _direction * boss.MoveSpeed;

        Vector3 _currentVelocity = boss.Rigidbody.linearVelocity;
        _currentVelocity.y = 0f;

        Vector3 _steering = _desiredVelocity - _currentVelocity;

        boss.Rigidbody.AddForce(_steering * boss.SteeringStrength, ForceMode.Acceleration);
    }
}