using UnityEngine;

public class KingBoldorChaseState : KingBoldorState
{
    private float stateTimer;

    public KingBoldorChaseState(KingBoldorController boss) : base(boss)
    {
    }

    public override void Enter()
    {
        stateTimer = 0f;
    }

    public override void UpdatePhysics(float deltaTime)
    {
        ChasePlayer();
        stateTimer += deltaTime;

        if (stateTimer >= boss.ChaseDuration)
        {
            boss.ReverseCircleDirection();
            // Enter circle state
            boss.StateMachine.ChangeState(boss.CircleState);
        }
    }

    public void ChasePlayer()
    {
        // Get player position
        Vector3 _lookDirection = boss.Player.transform.position - boss.transform.position;
        // Move towards player
        boss.Rigidbody.AddForce(_lookDirection * boss.MoveSpeed, ForceMode.Acceleration);
    }
}