using UnityEngine;

namespace KadenZombie8.BIMOS.Rig.Movement
{
    /// <summary>
    /// Rising state
    /// </summary>
    public class RiseState : JumpState
    {
        private float _airTime;
        private readonly float _minAirTime = 0.05f;
        private float _maxCrouch;
        private float _legRiseTime;
        private readonly float _legRiseSpeed = 8f;
        private bool _hasOverridenLift;
        private float _initialHeight;

        protected override void Enter()
        {
            _airTime = 0f;
            Jumping.SetFeetMassMultiplier(0.5f);
            _maxCrouch = (Crouching.StandingLegHeight - Crouching.CrawlingLegHeight) / 3f;
            _legRiseTime = 3f / _legRiseSpeed;
            _hasOverridenLift = false;
            _initialHeight = Jumping.PhysicsRig.Rigidbodies.Pelvis.position.y;
            Jumping.OnAnticipate += AnticipateJump;
        }

        protected override void Update()
        {
            _airTime += Time.deltaTime;

            if (Jumping.PhysicsRig.Rigidbodies.Pelvis.linearVelocity.y < -0.1f && _airTime > _minAirTime
                || _airTime > _legRiseTime)
            {
                StateMachine.ChangeState<FallState>();
                var currentHeight = Jumping.PhysicsRig.Rigidbodies.Pelvis.position.y;
                var height = currentHeight - _initialHeight;
                return;
            }

            if (_airTime > _legRiseTime / 2f && _hasOverridenLift)
            {
                StateMachine.ChangeState<StandState>();
                return;
            }

            var crouchRate = Crouching.StandingLegHeight * _legRiseSpeed;
            var newLegHeight = Crouching.TargetLegHeight - crouchRate * Time.deltaTime;

            var crouchInput = Crouching.VirtualCrouching.CrouchInputMagnitude;
            if (crouchInput < 0f && Crouching.VirtualCrouching.IsCrouchChanging)
            {
                newLegHeight -= crouchInput * Crouching.VirtualCrouching.CrouchSpeed * Time.deltaTime;
                _hasOverridenLift = true;
            }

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