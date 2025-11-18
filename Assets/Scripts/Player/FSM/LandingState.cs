using UnityEngine;

public class LandingState : State
{
    float timePassed;
    float landingTime;
    float gravityValue;

    public LandingState(Character _character, StateMachine _stateMachine) : base(_character, _stateMachine)
    {
        character = _character;
        stateMachine = _stateMachine;
    }

    public override void Enter()
    {
        base.Enter();
        timePassed = 0f;
        character.animator.SetTrigger("land");
        landingTime = 0.5f;
        gravityValue = character.gravityValue;
        character.animator.applyRootMotion = false;
    }

    public override void LogicUpdate()
    {

        base.LogicUpdate();
        if (timePassed > landingTime)
        {
            character.animator.SetTrigger("move");
            stateMachine.ChangeState(character.standing);
        }
        timePassed += Time.deltaTime;
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        // Apply a small downward force to "stick" to the ground
        gravityVelocity.y += gravityValue * Time.deltaTime;
        character.controller.Move(gravityVelocity * Time.deltaTime);
    }

}