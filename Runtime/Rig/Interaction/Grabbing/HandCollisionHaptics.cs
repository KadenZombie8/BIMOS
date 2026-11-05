using KadenZombie8.BIMOS.Core;
using KadenZombie8.BIMOS.Rig.Grips;
using UnityEngine;

namespace KadenZombie8.BIMOS.Rig
{
    public class HandCollisionHaptics : MonoBehaviour, ICollisionReceiver
    {
        [SerializeField]
        private Hand _hand;

        [SerializeField]
        private CollisionSender _upperArmCollisionSender;

        [SerializeField]
        private CollisionSender _lowerArmCollisionSender;

        private ICollisionSender _collisionSender;

        private readonly float _collisionHapticDuration = 0.1f;

        private (float min, float max) _speedRange = (0f, 5f);
        private (float min, float max) _hapticRange = (0.1f, 1f);

        private void OnEnable()
        {
            _hand.GrabHandler.OnGrab += Grabbed;
            _hand.GrabHandler.OnRelease += Released;

            _upperArmCollisionSender.Subscribe(this);
            _lowerArmCollisionSender.Subscribe(this);
        }

        private void OnDisable()
        {
            _hand.GrabHandler.OnGrab -= Grabbed;
            _hand.GrabHandler.OnRelease -= Released;

            _upperArmCollisionSender.Unsubscribe(this);
            _lowerArmCollisionSender.Unsubscribe(this);
        }

        private void OnCollisionEnter(Collision collision) => CollisionToHaptics(collision);

        private void CollisionToHaptics(Collision collision)
        {
            var rigidbody = collision.thisRigidbody;
            var articulationBody = collision.thisArticulationBody;

            float mass;

            if (rigidbody)
                mass = rigidbody.mass;
            else if (articulationBody)
                mass = articulationBody.mass;
            else
                return;

            var deltaVelocity = collision.impulse / mass;
            var projectedDeltaVelocity = Vector3.Project(deltaVelocity, collision.GetContact(0).normal);
            var deltaSpeed = projectedDeltaVelocity.magnitude;

            if (deltaSpeed < _speedRange.min) return;
            var speedPercent = Mathf.InverseLerp(_speedRange.min, _speedRange.max, deltaSpeed);
            var hapticPercent = Mathf.Lerp(_hapticRange.min, _hapticRange.max, speedPercent);
            _hand.SendHapticImpulse(hapticPercent, _collisionHapticDuration);
        }

        private void Grabbed(Grip grip)
        {
            var item = grip.GetComponentInParent<Item>();
            if (item)
            {
                Subscribe(item);
                return;
            }

            var rigidbody = grip.GetComponentInParent<Rigidbody>();
            if (!rigidbody) return;

            if (rigidbody.TryGetComponent<ICollisionSender>(out var sender))
                Subscribe(sender);
            else
                CreateSender(rigidbody);
        }

        private void Released(Grip grip) => Unsubscribe();

        private void Subscribe(ICollisionSender sender)
        {
            _collisionSender = sender;
            sender.Subscribe(this);
        }

        private void Unsubscribe()
        {
            if (_collisionSender == null) return;
            _collisionSender.Unsubscribe(this);
            _collisionSender = null;
        }

        private void CreateSender(Rigidbody prop)
        {
            var handler = prop.gameObject.AddComponent<CollisionSender>();
            Subscribe(handler);
        }

        public void ReceiveCollision(Collision collision) => CollisionToHaptics(collision);
    }
}
