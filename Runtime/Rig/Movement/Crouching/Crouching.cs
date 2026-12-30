using System.Security;
using UnityEngine;

namespace KadenZombie8.BIMOS.Rig.Movement
{
    /// <summary>
    /// Handles crouching
    /// </summary>
    [DefaultExecutionOrder(2)]
    public class Crouching : MonoBehaviour
    {
        public float TargetLegHeight;
        public float RealLegHeight => _pelvis.position.y - _knee.position.y;
        public VirtualCrouching VirtualCrouching { get; private set; }

        [SerializeField]
        private Rigidbody _knee;

        [SerializeField]
        private Transform _headCameraOffset;

        [SerializeField]
        private CapsuleCollider _bodyCollider;

        [SerializeField]
        private ConfigurableJoint _legJoint;

        [SerializeField]
        private Rigidbody _pelvis;

        public float TiptoesLegHeightGain { get; private set; } = 0.2f;
        public float MaxStandingLegHeight => StandingLegHeight + TiptoesLegHeightGain;
        public float StandingLegHeight { get; private set; } = 1.3f;
        public float CrouchingLegHeight { get; private set; } = 0.4f;
        public float MinCrouchingLegHeight => CrouchingLegHeight - TiptoesLegHeightGain;
        public float CrawlingLegHeight { get; private set; } = 0f;
        public float MinLegHeight { get; set; }
        public float MaxLegHeight { get; set; }
        public float LegHeightRange => MaxStandingLegHeight - CrawlingLegHeight;

        private void Start()
        {
            TargetLegHeight = StandingLegHeight;
            VirtualCrouching = GetComponent<VirtualCrouching>();

            MaxLegHeight = MaxStandingLegHeight;
            MinLegHeight = MinCrouchingLegHeight;
        }

        private void Update()
        {
            ApplyCrouch();
            UpdateCollider(_bodyCollider, _knee.position, _headCameraOffset.position);
        }

        private void ApplyCrouch()
        {
            TargetLegHeight = Mathf.Clamp(TargetLegHeight, MinLegHeight, MaxLegHeight);
            _legJoint.targetPosition = new Vector3(0f, TargetLegHeight - LegHeightRange / 2f, 0f);
        }

        private static void UpdateCollider(CapsuleCollider collider, Vector3 to, Vector3 from)
        {
            var lineLength = Vector3.Distance(to, from);
            collider.height = lineLength + collider.radius * 2f;
            collider.center = lineLength / 2f * Vector3.down;
        }
    }
}