using UnityEngine;

namespace KadenZombie8.BIMOS.Core
{
    public interface ICollisionReceiver
    {
        public void ReceiveCollision(Collision collision);
    }
}
