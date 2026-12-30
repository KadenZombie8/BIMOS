using UnityEngine;

namespace KadenZombie8.BIMOS.Rig.Movement
{
    /// <summary>
    /// Falling state
    /// </summary>
    public class FallState : JumpState
    {
        private float _maxCrouch;
        private readonly float _legFallSpeed = 4f;

        protected override void Enter()
        {
            Jumping.SetFeetMassMultiplier(0.5f);
            _maxCrouch = (Crouching.StandingLegHeight - Crouching.CrawlingLegHeight) / 3f;
            Jumping.OnAnticipate += AnticipateJump;
        }

        protected override void Update()
        {
            if (Crouching.VirtualCrouching.IsCrouchChanging)
                StateMachine.ChangeState<StandState>();

            if (Jumping.LocomotionSphere.IsGrounded)
                StateMachine.ChangeState<RecoverState>();

            var crouchRate = Crouching.StandingLegHeight * _legFallSpeed;
            var newLegHeight = Crouching.TargetLegHeight + crouchRate * Time.deltaTime;

            Crouching.TargetLegHeight = Mathf.Clamp(newLegHeight, _maxCrouch, Crouching.StandingLegHeight);
        }

        private void AnticipateJump()
        {
            if (Jumping.CurrentJumpType == Jumping.JumpType.Pressed) return;
            
            StateMachine.ChangeState<CompressState>();
            Crouching.TargetLegHeight += Jumping.AnticipationHeight;
        }

        protected override void Exit()
        {
            Jumping.SetFeetMassMultiplier(1f);
            Jumping.OnAnticipate -= AnticipateJump;
        }
    }
}
