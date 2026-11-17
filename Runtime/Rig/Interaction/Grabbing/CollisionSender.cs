using System;
using UnityEngine;

namespace KadenZombie8.BIMOS.Core
{
    public class CollisionSender : MonoBehaviour, ICollisionSender
    {
        public ICollisionReceiver CollisionReceiver;

        public event Action<Collision> OnCollision;

        private void OnCollisionEnter(Collision collision)
        {
            OnCollision?.Invoke(collision);
            CollisionReceiver?.ReceiveCollision(collision);
        }
    }
}
