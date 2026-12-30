using UnityEngine;

namespace KadenZombie8.BIMOS.Rig.Movement
{
    /// <summary>
    /// Jump released state
    /// </summary>
    public class PushState : JumpState
    {
        private float _pushTime;
        private float _targetSpeed;
        private float _timeToRise;
        private bool _startedGrounded;
        private bool _applyJump;

        protected override void Enter()
        {
            _pushTime = 0f;
            _targetSpeed = 0f;
            _timeToRise = 0f;
            _startedGrounded = Jumping.LocomotionSphere.IsGrounded;
            _applyJump = false;

            // Don't allow jumping midair
            if (!_startedGrounded)
                return;

            // Calculate target jump height
            var minAnticipationHeight = Crouching.CrouchingLegHeight - Jumping.AnticipationHeight;
            var maxAnticipationHeight = Crouching.StandingLegHeight - Jumping.AnticipationHeight;
            var legHeight = Jumping.PhysicsRig.Rigidbodies.Pelvis.position.y - Jumping.PhysicsRig.Rigidbodies.LocomotionSphere.position.y;

            if (Jumping.CurrentJumpType == Jumping.JumpType.Pressed)
                legHeight -= Jumping.AnticipationHeight;

            var crouchingAmount = 1f - (legHeight - minAnticipationHeight) / (maxAnticipationHeight - minAnticipationHeight);
            var jumpHeight = Jumping.JumpHeightCurve.Evaluate(crouchingAmount);

            // Return to full standing height
            var difference = Crouching.StandingLegHeight - Crouching.TargetLegHeight;
            Crouching.TargetLegHeight = Crouching.StandingLegHeight;

            // Calculate required velocity to reach target jump height
            _targetSpeed = Mathf.Sqrt(2f * -Physics.gravity.y * jumpHeight);
            Jumping.PhysicsRig.Joints.Pelvis.targetVelocity = Vector3.up * _targetSpeed;

            var pelvisVelocity = Jumping.PhysicsRig.Rigidbodies.Pelvis.linearVelocity;
            var feetVelocity = Jumping.PhysicsRig.Rigidbodies.LocomotionSphere.linearVelocity;
            var relativeVelocity = pelvisVelocity.y - feetVelocity.y;

            _timeToRise = difference / (_targetSpeed - relativeVelocity);

            // Set position spring to 0 so only controlled by target velocity
            var riseJointDrive = Jumping.PhysicsRig.JointDrives.Pelvis;
            riseJointDrive.positionSpring = 0f;
            Jumping.PhysicsRig.Joints.Pelvis.xDrive
                = Jumping.PhysicsRig.Joints.Pelvis.yDrive
                = Jumping.PhysicsRig.Joints.Pelvis.zDrive
                = riseJointDrive;

            Jumping.SetFeetMassMultiplier(2f);

            var rigidbodies = StateMachine.Jumping.PhysicsRig.Rigidbodies;

            AddJumpVelocity(rigidbodies.LeftArm.UpperArm, _targetSpeed);
            AddJumpVelocity(rigidbodies.LeftArm.LowerArm, _targetSpeed);
            AddJumpVelocity(rigidbodies.LeftArm.Hand, _targetSpeed);

            AddJumpVelocity(rigidbodies.RightArm.UpperArm, _targetSpeed);
            AddJumpVelocity(rigidbodies.RightArm.LowerArm, _targetSpeed);
            AddJumpVelocity(rigidbodies.RightArm.Hand, _targetSpeed);
        }

        protected override void Update()
        {
            // Wait for player to stand up before jumping
            if (!_startedGrounded)
            {
                StateMachine.ChangeState<StandState>();
                return;
            }

            _pushTime += Time.deltaTime;

            if (_pushTime >= _timeToRise)
            {
                _applyJump = true;
                StateMachine.ChangeState<RiseState>();
            }
        }

        protected override void Exit()
        {
            Jumping.PhysicsRig.Joints.Pelvis.targetVelocity = Vector3.zero;

            // Reset position spring so not controlled by target velocity
            Jumping.PhysicsRig.Joints.Pelvis.xDrive
                = Jumping.PhysicsRig.Joints.Pelvis.yDrive
                = Jumping.PhysicsRig.Joints.Pelvis.zDrive
                = Jumping.PhysicsRig.JointDrives.Pelvis;

            Jumping.SetFeetMassMultiplier(1f);
            
            if (!_applyJump) return;

            // Add jump velocity
            var jumpVelocity = Jumping.PhysicsRig.Rigidbodies.LocomotionSphere.linearVelocity;
            jumpVelocity.y += _targetSpeed;

            var rigidbodies = StateMachine.Jumping.PhysicsRig.Rigidbodies;
            SetJumpVelocity(rigidbodies.LocomotionSphere, jumpVelocity);
            SetJumpVelocity(rigidbodies.Knee, jumpVelocity);
            SetJumpVelocity(rigidbodies.Pelvis, jumpVelocity);
            SetJumpVelocity(rigidbodies.Head, jumpVelocity);
        }

        private void SetJumpVelocity(Rigidbody rigidbody, Vector3 jumpVelocity)
        {
            rigidbody.linearVelocity = jumpVelocity;
        }

        private void AddJumpVelocity(Rigidbody rigidbody, float jumpSpeed)
        {
            rigidbody.linearVelocity += Vector3.up * jumpSpeed;
        }
    }
}