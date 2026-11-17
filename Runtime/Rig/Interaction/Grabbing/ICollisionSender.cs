using System;
using UnityEngine;

namespace KadenZombie8.BIMOS
{
    public interface ICollisionSender
    {
        public event Action<Collision> OnCollision;
    }
}
