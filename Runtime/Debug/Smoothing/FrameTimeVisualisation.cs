using KadenZombie8.BIMOS.Rig;
using UnityEngine;

namespace KadenZombie8.BIMOS
{
    public class FrameTimeVisualisation : MonoBehaviour
    {
        [SerializeField]
        private Transform _start, _end, _render, _physics;

        private PhysicsSmoothing _smoothing;

        private void Awake()
        {
            _smoothing = BIMOSUtils.LocalRig.PhysicsRig.GetComponent<PhysicsSmoothing>();
        }

        private void LateUpdate()
        {
            var timeSinceFixed = Time.time - Time.fixedTime;
            UpdateVisual(_render, timeSinceFixed);
            UpdateVisual(_physics, 1f / _smoothing.RefreshRate);
        }

        private void UpdateVisual(Transform visual, float rate)
        {
            visual.position = _start.position + rate * 100f * Vector3.forward;
        }
    }
}
