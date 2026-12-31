using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ardat11_Settings
{
    public class VideoSettings : MonoBehaviour
    {
        [Header("UI References")]
        public TMP_Dropdown resDropdown;
        public TMP_Dropdown hzDropdown;
        public Toggle vsyncToggle;
        public Toggle fullscreenToggle;
        public TMP_Dropdown qualityDropdown;

        private readonly List<Resolution> sizes = new List<Resolution>();
        private readonly List<RefreshRate> rates = new List<RefreshRate>();
        private Resolution[] modes;
        private int rateSource = -1;

        private void Start()
        {
            if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
            if (vsyncToggle != null) vsyncToggle.SetIsOnWithoutNotify(QualitySettings.vSyncCount > 0);
            if (qualityDropdown != null)
            {
                qualityDropdown.ClearOptions();
                qualityDropdown.AddOptions(QualitySettings.names.ToList());
                qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
            }
            if (resDropdown == null || hzDropdown == null) return;

            modes = Screen.resolutions;
            sizes.AddRange(modes.GroupBy(r => (r.width, r.height)).Select(g => g.First())
                .OrderByDescending(r => r.width).ThenByDescending(r => r.height));
            resDropdown.ClearOptions();
            resDropdown.interactable = sizes.Count > 0;
            resDropdown.AddOptions(sizes.ConvertAll(r => $"{r.width} x {r.height}"));
            int selected = sizes.FindIndex(r => r.width == Screen.width && r.height == Screen.height);
            if (selected < 0 && sizes.Count > 0) selected = 0;
            if (selected >= 0) resDropdown.SetValueWithoutNotify(selected);
            UpdateRefreshRateList(selected);
        }

        public void UpdateRefreshRateList(int resIndex)
        {
            if (hzDropdown == null) return;
            double preferred = SettingsValues.ValidIndex(hzDropdown.value, rates.Count)
                ? rates[hzDropdown.value].value : Screen.currentResolution.refreshRateRatio.value;
            rateSource = -1;
            rates.Clear();
            hzDropdown.ClearOptions();
            hzDropdown.interactable = false;
            if (!SettingsValues.ValidIndex(resIndex, sizes.Count)) return;

            var size = sizes[resIndex];
            rates.AddRange(modes.Where(r => r.width == size.width && r.height == size.height)
                .Select(r => r.refreshRateRatio).Where(r => r.denominator != 0 && r.numerator != 0)
                .GroupBy(r => r.value).Select(g => g.First()).OrderByDescending(r => r.value));
            if (rates.Count == 0) return;

            rateSource = resIndex;
            hzDropdown.AddOptions(rates.ConvertAll(rate => $"{rate.value:0.###} Hz"));
            hzDropdown.SetValueWithoutNotify(SettingsValues.ClosestRate(rates.ConvertAll(r => r.value), preferred));
            hzDropdown.interactable = true;
        }

        public void ApplySettings()
        {
            if (qualityDropdown != null && SettingsValues.ValidIndex(qualityDropdown.value, QualitySettings.names.Length))
                QualitySettings.SetQualityLevel(qualityDropdown.value);
            if (vsyncToggle != null) QualitySettings.vSyncCount = vsyncToggle.isOn ? 1 : 0;

            if (resDropdown == null || hzDropdown == null || fullscreenToggle == null ||
                resDropdown.value != rateSource || !SettingsValues.ValidIndex(rateSource, sizes.Count) ||
                !SettingsValues.ValidIndex(hzDropdown.value, rates.Count)) return;

            var size = sizes[rateSource];
            var mode = fullscreenToggle.isOn ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
            Screen.SetResolution(size.width, size.height, mode, rates[hzDropdown.value]);
        }
    }
}
