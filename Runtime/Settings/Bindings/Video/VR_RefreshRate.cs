using KadenZombie8.BIMOS.Rig;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace KadenZombie8.BIMOS.Settings.Bindings
{
    public class VR_RefreshRate : SettingBinding<int>
    {
        private PhysicsSmoothing _smoothing;

        private readonly int[] _refreshRates = {60, 120, 144, 160, 165, 180, 200, 240};

        private void Start()
        {
            _smoothing = BIMOSUtils.LocalRig.PhysicsRig.GetComponent<PhysicsSmoothing>();
            SettingUpdated(Setting.Value);
        }

        private XRDisplaySubsystem GetDisplaySubsystem()
        {
            var instance = XRGeneralSettings.Instance;
            if (!instance) return null;

            var manager = instance.Manager;
            if (!manager) return null;

            var activeLoader = manager.activeLoader;
            if (!activeLoader) return null;

            return activeLoader.GetLoadedSubsystem<XRDisplaySubsystem>();
        }

        protected override void SettingUpdated(int value)
        {
            var refreshRate = UpdateRefreshRate(value);

            if (_smoothing)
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
