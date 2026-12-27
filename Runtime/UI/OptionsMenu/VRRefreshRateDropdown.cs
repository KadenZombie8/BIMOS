using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR.Features.Meta;

namespace KadenZombie8.BIMOS
{
    [DefaultExecutionOrder(-1)]
    [RequireComponent(typeof(TMP_Dropdown))]
    public class VRRefreshRateDropdown : MonoBehaviour
    {
        private NativeArray<float> _detectedRefreshRates;
        private int[] _fallbackRefreshRates = {72, 80, 90, 96, 100, 120, 144, 160, 180};
        private TMP_Dropdown _dropdown;
        private int _autoRefreshRate;

        private void Awake()
        {
            _dropdown = GetComponent<TMP_Dropdown>();
        }

        private void UpdateRefreshRates()
        {
            var displaySubsystem = GetDisplaySubsystem();
            if (displaySubsystem == null) return;

            if (displaySubsystem.TryGetDisplayRefreshRate(out var autoRefreshRate))
                _autoRefreshRate = (int)autoRefreshRate;

            displaySubsystem.TryGetSupportedDisplayRefreshRates(Allocator.Temp, out _detectedRefreshRates);
        }

        private void OnEnable()
        {
            UpdateRefreshRates();

            var tempValue = _dropdown.value;

            _dropdown.ClearOptions();

            var options = new List<string>
            {
                $"Auto ({_autoRefreshRate} Hz)"
            };

            foreach (var refreshRate in _detectedRefreshRates)
            {
                options.Add($"{refreshRate} Hz");
            }

            foreach (var refreshRate in _fallbackRefreshRates)
            {
                options.Add($"{refreshRate} Hz");
            }

            _dropdown.AddOptions(options);

            _dropdown.value = tempValue;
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
    }
}
