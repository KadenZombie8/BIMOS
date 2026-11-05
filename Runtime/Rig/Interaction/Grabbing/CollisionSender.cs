using System.Collections.Generic;
using UnityEngine;

namespace KadenZombie8.BIMOS.Core
{
    public class CollisionSender : MonoBehaviour, ICollisionSender
    {
        private readonly HashSet<ICollisionReceiver> _receivers = new();

        private void OnCollisionEnter(Collision collision)
        {
            foreach (var receiver in _receivers)
            {
                receiver.ReceiveCollision(collision);
            }
        }

        public void Subscribe(ICollisionReceiver receiver)
        {
            _receivers.Add(receiver);
        }

        public void Unsubscribe(ICollisionReceiver receiver)
        {
            if (_receivers.Remove(receiver))
            {
                if (_receivers.Count <= 0)
                {
                    Destroy(this);
                }
            }
        }
    }
}
