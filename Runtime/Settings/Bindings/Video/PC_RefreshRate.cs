using UnityEngine;

namespace KadenZombie8.BIMOS.Settings.Bindings
{
    public class PC_RefreshRate : SettingBinding<int>
    {
        [SerializeField]
        private PhysicsSmoothing _smoothing;

        private readonly int[] _refreshRates = {60, 120, 144, 160, 165, 180, 200, 240};

        protected override void SettingUpdated(int value)
        {
            var refreshRate = UpdateRefreshRate(value);
            _smoothing.RefreshRate = refreshRate;
        }

        private int UpdateRefreshRate(int value)
        {
            // Auto
            if (value == 0)
            {
                QualitySettings.vSyncCount = 1;
                var autoRefreshRate = (int)Screen.currentResolution.refreshRateRatio.value;
                Application.targetFrameRate = autoRefreshRate;
                return autoRefreshRate;
            }

            QualitySettings.vSyncCount = 0;

            var refreshRate = _refreshRates[value - 1];
            Application.targetFrameRate = refreshRate;
            return refreshRate;
        }
    }
}
