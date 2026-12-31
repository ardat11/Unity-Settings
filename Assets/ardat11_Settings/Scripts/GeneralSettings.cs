using ardat11_Localization;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace ardat11_Settings
{
    public class GeneralSettings : MonoBehaviour
    {
        [Header("Feature Toggles")] [SerializeField]
        private bool useLocalization = true;

        [SerializeField] private bool useFOV = true;
        [SerializeField] private bool useSensitivity = true;

        [Header("Localization UI")] [SerializeField]
        private GameObject localizationGroup;

        [SerializeField] private TMP_Text languageText;

        [Header("FOV UI")] [SerializeField] private GameObject fovGroup;
        [SerializeField] private Slider fovSlider;
        [SerializeField] private TextMeshProUGUI fovValueText;
        [SerializeField] private Camera mainCamera;

        [Header("Sensitivity UI")] [SerializeField]
        private GameObject sensitivityGroup;

        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TextMeshProUGUI sensValueText;

        private const string LanguageKey = "ardat11.Settings.Language";

        private void OnValidate()
        {
            if (localizationGroup != null) localizationGroup.SetActive(useLocalization);
            if (fovGroup != null) fovGroup.SetActive(useFOV);
            if (sensitivityGroup != null) sensitivityGroup.SetActive(useSensitivity);
        }

        private void Awake()
        {
            if (!useLocalization) return;
            var selected = SettingsValues.SelectLanguage(LocalizationManager.GetAvailableLanguages(),
                PlayerPrefs.GetString(LanguageKey, ""), LocalizationManager.CurrentLanguage);
            if (selected != null) LocalizationManager.CurrentLanguage = selected;
        }

        private void OnEnable()
        {
            if (!useLocalization) return;
            LocalizationManager.OnLanguageChanged += UpdateLanguageText;
            UpdateLanguageText();
        }

        private void OnDisable()
        {
            LocalizationManager.OnLanguageChanged -= UpdateLanguageText;
        }

        void Start()
        {
            // FOV Yükleme
            if (useFOV)
            {
                if (mainCamera == null) mainCamera = Camera.main;
                float savedFOV = PlayerPrefs.GetFloat("PlayerFOV", 60f);
                savedFOV = Mathf.Clamp(savedFOV, 1f, 179f);
                if (fovSlider != null) fovSlider.SetValueWithoutNotify(savedFOV);
                if (mainCamera != null) mainCamera.fieldOfView = savedFOV;
                UpdateFOVText(savedFOV);
            }

            // Sensitivity Yükleme
            if (useSensitivity)
            {
                float savedSens = PlayerPrefs.GetFloat("MouseSensitivity", 1.000f);
                if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(savedSens);
                UpdateSensText(savedSens);
            }
        }

        // --- Localization ---
        public void ChangeLanguageIndex(int change)
        {
            if (!useLocalization) return;
            string code = SettingsValues.CycleLanguage(LocalizationManager.GetAvailableLanguages(),
                LocalizationManager.CurrentLanguage, change);
            if (code == null) return;
            PlayerPrefs.SetString(LanguageKey, code);
            LocalizationManager.CurrentLanguage = code;
        }

        private void UpdateLanguageText()
        {
            if (languageText == null) return;
            string code = LocalizationManager.CurrentLanguage;
            string label = LocalizationManager.Localize(code);
            languageText.text = label == $"MISSING_{code}" ? code : label;
        }

        // --- FOV ---
        public void SetFOV(float value)
        {
            if (!useFOV) return;
            value = Mathf.Clamp(value, 1f, 179f);
            if (mainCamera != null) mainCamera.fieldOfView = value;
            PlayerPrefs.SetFloat("PlayerFOV", value);
            UpdateFOVText(value);
        }

        void UpdateFOVText(float value)
        {
            if (fovValueText != null)
                fovValueText.text = Mathf.RoundToInt(value).ToString();
        }

        // --- Sensitivity ---
        public void SetSensitivity(float value)
        {
            if (!useSensitivity) return;
            PlayerPrefs.SetFloat("MouseSensitivity", value);
            UpdateSensText(value);
        }

        void UpdateSensText(float value)
        {
            if (sensValueText != null)
                // "F3" virgülden sonra tam 3 basamak (örn: 1.250) gösterir.
                sensValueText.text = value.ToString("F3");
        }
    }
}