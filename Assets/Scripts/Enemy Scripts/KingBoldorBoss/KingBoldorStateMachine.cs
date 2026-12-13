public class KingBoldorStateMachine
{
    public KingBoldorState CurrentState { get; private set; }

    public void ChangeState(KingBoldorState newState)
    {
        if (newState == null || newState == CurrentState)
        {
            return;
        }

        if (CurrentState != null)
        {
            CurrentState.Exit();
        }

        CurrentState = newState;
        CurrentState.Enter();
    }

    public void UpdatePhysics(float deltaTime)
    {
        if (CurrentState != null)
        {
            CurrentState.UpdatePhysics(deltaTime);
        }
    }
}