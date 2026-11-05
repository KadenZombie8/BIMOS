namespace KadenZombie8.BIMOS.Core
{
    public interface ICollisionSender
    {
        public void Subscribe(ICollisionReceiver receiver);

        public void Unsubscribe(ICollisionReceiver receiver);
    }
}
