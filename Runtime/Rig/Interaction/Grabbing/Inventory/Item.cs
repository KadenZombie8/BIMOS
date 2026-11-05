using KadenZombie8.BIMOS.Core;
using KadenZombie8.BIMOS.Rig.Grips;
using KadenZombie8.BIMOS.Sockets;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KadenZombie8.BIMOS.Rig
{
    /// <summary>
    /// Keeps track of an assembly of rigidbodies
    /// </summary>
    [DefaultExecutionOrder(-1)]
    public class Item : MonoBehaviour, ICollisionSender, ICollisionReceiver
    {
        public event Action<GameObject> OnGameObjectAdded;
        public event Action<GameObject> OnGameObjectRemoved;
        public event Action<Collision> OnCollision;

        public readonly HashSet<GameObject> GameObjects = new();

        private readonly HashSet<Collider> _colliders = new();
        private readonly HashSet<Rigidbody> _rigidbodies = new();
        private readonly HashSet<ArticulationBody> _articulationBodies = new();
        private readonly HashSet<Grip> _grips = new();
        private readonly HashSet<Socket> _sockets = new();
        private readonly HashSet<Hand> _hands = new();
        private readonly Dictionary<GameObject, CollisionSender> _collisionSenders = new();

        private readonly HashSet<ICollisionReceiver> _receivers = new();

        private void Awake()
        {
            var body = BodyUtilities.GetBody(transform, out _, out _);
            GameObjects.Add(body.gameObject);

            foreach (var grip in GetComponentsInChildren<Grip>())
                _grips.Add(grip);

            foreach (var socket in GetComponentsInChildren<Socket>())
                _sockets.Add(socket);
        }

        private void OnEnable()
        {
            foreach (GameObject gameObject in GameObjects)
            {
                foreach (var collider in gameObject.GetComponentsInChildren<Collider>())
                    AddCollider(collider);

                foreach (var rigidbody in gameObject.GetComponentsInChildren<Rigidbody>())
                    AddRigidbody(rigidbody);

                foreach (var articulationBody in gameObject.GetComponentsInChildren<ArticulationBody>())
                    AddArticulationBody(articulationBody);
            }

            OnGameObjectAdded += GameObjectAdded;
            OnGameObjectRemoved += GameObjectRemoved;

            foreach (var grip in _grips)
            {
                grip.OnGrab?.AddListener(OnGrab);
                grip.OnRelease?.AddListener(OnRelease);
            }

            foreach (var socket in _sockets)
            {
                socket.Events.Align.OnStart?.AddListener(OnSocketAttach);
                socket.Events.Detach.OnStart?.AddListener(OnSocketDetach);
            }
        }

        private void OnDisable()
        {
            foreach (var collider in _colliders.ToArray())
                RemoveCollider(collider);

            OnGameObjectAdded -= GameObjectAdded;
            OnGameObjectRemoved -= GameObjectRemoved;

            foreach (var grip in _grips)
            {
                grip.OnGrab?.RemoveListener(OnGrab);
                grip.OnRelease?.RemoveListener(OnRelease);
            }

            foreach (var socket in _sockets)
            {
                socket.Events.Align.OnStart?.RemoveListener(OnSocketAttach);
                socket.Events.Detach.OnStart?.RemoveListener(OnSocketDetach);
            }
        }

        private void GameObjectAdded(GameObject gameObject)
        {
            foreach (var collider in gameObject.GetComponentsInChildren<Collider>())
                AddCollider(collider);

            foreach (var rigidbody in gameObject.GetComponentsInChildren<Rigidbody>())
                AddRigidbody(rigidbody);

            foreach (var articulationBody in gameObject.GetComponentsInChildren<ArticulationBody>())
                AddArticulationBody(articulationBody);
        }

        private void GameObjectRemoved(GameObject gameObject)
        {
            foreach (var collider in gameObject.GetComponentsInChildren<Collider>())
                RemoveCollider(collider);

            foreach (var rigidbody in gameObject.GetComponentsInChildren<Rigidbody>())
                RemoveRigidbody(rigidbody);

            foreach (var articulationBody in gameObject.GetComponentsInChildren<ArticulationBody>())
                RemoveArticulationBody(articulationBody);
        }

        private void AddCollider(Collider collider)
        {
            if (!_colliders.Add(collider)) return;
            foreach (var hand in _hands)
                IgnoreArmCollision(hand, collider, true);
        }

        private void RemoveCollider(Collider collider)
        {
            if (!_colliders.Remove(collider)) return;
            foreach (var hand in _hands)
                IgnoreArmCollision(hand, collider, false);
        }

        private void AddRigidbody(Rigidbody rigidbody)
        {
            _rigidbodies.Add(rigidbody);
            AddCollisionSender(rigidbody.gameObject);
        }

        private void RemoveRigidbody(Rigidbody rigidbody)
        {
            _rigidbodies.Remove(rigidbody);
            RemoveCollisionSender(rigidbody.gameObject);
        }

        private void AddArticulationBody(ArticulationBody articulationBody)
        {
            _articulationBodies.Add(articulationBody);
            AddCollisionSender(articulationBody.gameObject);
        }

        private void RemoveArticulationBody(ArticulationBody articulationBody)
        {
            _articulationBodies.Remove(articulationBody);
            RemoveCollisionSender(articulationBody.gameObject);
        }

        private void AddCollisionSender(GameObject gameObject)
        {
            gameObject.TryGetComponent<CollisionSender>(out var collisionSender);
            if (!collisionSender)
                collisionSender = gameObject.AddComponent<CollisionSender>();

            collisionSender.Subscribe(this);

            _collisionSenders[gameObject] = collisionSender;
        }

        private void RemoveCollisionSender(GameObject gameObject)
        {
            _collisionSenders[gameObject].Unsubscribe(this);
            _collisionSenders.Remove(gameObject);
        }

        private void OnGrab(Hand hand)
        {
            if (!_hands.Add(hand)) return;
            foreach (var collider in _colliders) 
                IgnoreArmCollision(hand, collider, true);
        }

        private void OnRelease(Hand hand)
        {
            if (!_hands.Remove(hand)) return;
            foreach (var collider in _colliders)
                IgnoreArmCollision(hand, collider, false);
        }

        public void IgnoreArmCollision(Hand hand, Collider collider, bool ignore)
        {
            if (!collider) return;
            Physics.IgnoreCollision(collider, hand.ArmColliders.UpperArm, ignore);
            Physics.IgnoreCollision(collider, hand.ArmColliders.LowerArm, ignore);
        }

        private void OnSocketAttach(Plug plug)
        {
            var plugGameObject = GetPlugGameObject(plug);

            if (GameObjects.Add(plugGameObject))
                OnGameObjectAdded?.Invoke(plugGameObject);
        }

        private void OnSocketDetach(Plug plug)
        {
            var plugGameObject = GetPlugGameObject(plug);

            if (GameObjects.Remove(plugGameObject))
                OnGameObjectRemoved?.Invoke(plugGameObject);
        }

        private GameObject GetPlugGameObject(Plug plug)
        {
            var rigidbody = plug.Rigidbody;
            if (!rigidbody) return null;

            return rigidbody.gameObject;
        }

        public void Subscribe(ICollisionReceiver receiver)
        {
            _receivers.Add(receiver);
        }

        public void Unsubscribe(ICollisionReceiver receiver)
        {
            _receivers.Remove(receiver);
        }

        private void OnCollision(Collision collision)
        {
            foreach (var receiver in _receivers)
            {
                receiver.ReceiveCollision(collision);
            }
        }
    }
}
