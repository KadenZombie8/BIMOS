using UnityEngine;

namespace KadenZombie8.BIMOS
{
    public class PhysicsSmoothing : MonoBehaviour
    {
        [HideInInspector]
        public int RefreshRate = 240;

        private float FrameTime
            => 1f / RefreshRate;

        [SerializeField]
        private float _correctionStrength = 0.1f;

        [SerializeField]
        private float _maxCorrection = 0.05f;

        private float _lastRenderTime;

        private void Awake() => Time.maximumDeltaTime = 0.05f;

        private void Update() => _lastRenderTime = Time.time;

        private void FixedUpdate()
        {
            var timeSinceRender = Time.time - _lastRenderTime;
            var targetTime = FrameTime / 2f;

            var error = (targetTime - timeSinceRender) / FrameTime;
            var absError = Mathf.Abs(error);
            
            var maxCorrection = _maxCorrection;

            float correction = Mathf.Clamp(
                error * _correctionStrength,
                -maxCorrection,
                maxCorrection
            );

            correction = Mathf.Clamp(correction, -absError, absError);

            Time.fixedDeltaTime = FrameTime * (1f + correction);
        }
    }
}
