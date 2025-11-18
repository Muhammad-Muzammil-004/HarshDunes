public class StateMachine
{
    private State _currentState;

    public State currentState { get { return _currentState; } }

    public void Initialize(State startingState)
    {
        _currentState = startingState;
        _currentState.Enter();
    }

    public void ChangeState(State newState)
    {
        _currentState.Exit();

        _currentState = newState;
        _currentState.Enter();
    }
}