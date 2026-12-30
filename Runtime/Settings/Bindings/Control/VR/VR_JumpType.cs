using KadenZombie8.BIMOS.Rig.Movement;
using UnityEngine;

namespace KadenZombie8.BIMOS.Settings.Bindings
{
    public class VR_JumpType : SettingBinding<int>
    {
        [SerializeField]
        private Jumping _jumping;

        protected override void SettingUpdated(int value)
        {
            _jumping.VRJumpType = value == 0
            ? Jumping.JumpType.Released
            : Jumping.JumpType.Pressed;
        }
    }
}
