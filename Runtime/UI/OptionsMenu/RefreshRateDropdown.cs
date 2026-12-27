using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace KadenZombie8.BIMOS
{
    [DefaultExecutionOrder(-1)]
    [RequireComponent(typeof(TMP_Dropdown))]
    public class PCRefreshRateDropdown : MonoBehaviour
    {
        private readonly int[] _refreshRates = {60, 120, 144, 160, 165, 180, 200, 240};
        private TMP_Dropdown _dropdown;

        private void Awake()
        {
            _dropdown = GetComponent<TMP_Dropdown>();
            _dropdown.ClearOptions();

            var options = new List<string>();

            var autoRefreshRate = (int)Screen.currentResolution.refreshRateRatio.value;
            options.Add($"Auto ({autoRefreshRate} Hz)");

            foreach (var refreshRate in _refreshRates)
            {
                options.Add($"{refreshRate} Hz");
            }

            _dropdown.AddOptions(options);
        }

        private void OnEnable()
        {
            var autoRefreshRate = (int)Screen.currentResolution.refreshRateRatio.value;
            _dropdown.options[0].text = $"Auto ({autoRefreshRate} Hz)";
        }
    }
}
