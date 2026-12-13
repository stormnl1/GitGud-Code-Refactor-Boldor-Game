public abstract class KingBoldorState
{
    protected readonly KingBoldorController boss;

    protected KingBoldorState(KingBoldorController boss)
    {
        this.boss = boss;
    }

    // Called when this state becomes active
    public virtual void Enter() { }

    // Called by the state machine every physics step
    public abstract void UpdatePhysics(float deltaTime);

    // Called when this state is left
    public virtual void Exit() { }
}