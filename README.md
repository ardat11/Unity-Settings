# Unity Advanced Settings Menu Asset

[![Tests](https://github.com/ardat11/Unity-Settings/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ardat11/Unity-Settings/actions/workflows/ci.yml)

A modular, high-performance, and developer-friendly **Settings Menu System** for Unity. This asset provides a comprehensive solution for Video, Audio, and General settings with a focus on mathematical accuracy and clean code principles.

## 🚀 Key Features

### 🖥️ Video Settings
- **Smart Resolution Management:** Automatically fetches supported resolutions and groups them to avoid duplicates.
- **Refresh Rate Control:** Keeps fractional rates distinct and selects the closest supported rate when resolution changes.
- **Dynamic Display Modes:** Supports Fullscreen, Windowed, and VSync toggles.

### 🔊 Audio Settings (Logarithmic Control)
- **Natural Scaling:** Implements $dB = \log_{10}(\text{value}) \times 20$ to match human auditory perception instead of linear scaling.
- **Mixer Integration:** Ready-to-use integration with Unity Audio Mixer (Master, Music, SFX).
- **Persistent Data:** Automatic saving and loading of volume levels via PlayerPrefs.

### ⚙️ General Settings
- **Cycle-based Localization:** Restores the saved language code when available and otherwise keeps the current language. Check [Unity-Localization](https://github.com/ardat11/Unity-Localization) for usage to add other elements of your game into localization .
- **Precision FOV & Sensitivity:** Shows field of view in degrees and sensitivity to three decimal places.
- **OnValidate Integration:** Instant UI feedback in the Inspector; UI elements enable/disable based on developer toggles.

### 🛠️ Developer Tools (Custom Editor)
- **Conditional Inspector:** Includes a custom `Editor` script that dynamically hides/shows UI references based on feature toggles, keeping the Inspector clean.
- **Extensible Architecture:** Easy to add new categories or settings without breaking the existing flow.

## 📐 Mathematical Approaches Used
- **Logarithmic Mapping:** Ensuring volume sliders feel "correct" to the player's ear.
- **Equivalence Relations:** Grouping system resolutions by dimensions while preserving unique hardware refresh rates.
- **Robust Modulo Arithmetic:** Used $(index \pmod n + n) \pmod n$ logic for the language cycler to handle negative index shifts flawlessly.

## Install with Unity Package Manager

Requires Unity 6 and Arda Localization 1.0.1. Merge both entries into the existing `dependencies` object in your project's `Packages/manifest.json`. Keep the rest of the manifest intact.

```json
{
  "dependencies": {
    "com.ardat11.localization": "https://github.com/ardat11/Unity-Localization.git#9a762dfa9999b560c6125e6595b603316c9045d5",
    "com.ardat11.settings": "https://github.com/ardat11/Unity-Settings.git#v1.0.1"
  }
}
```

Unity resolves Git URLs at the project level. If you use the Package Manager window, install the Localization URL first and the Settings URL second. No Python step is required. For custom assembly definitions, reference `Ardat11.Settings`.

### Try the menu

1. Import TMP Essential Resources if prompted. Open **Package Manager > Arda Settings > Samples** and import **Settings Menu**.
2. In the imported sample, drag `Prefabs/SettingsCanvas.prefab` into the scene. Assign your camera or tag it MainCamera. Use the included mixer for audio and ensure the scene has an EventSystem.
3. The sample includes six languages and works offline. Edit `Resources/LocalizationSettings.asset` to set the default language or add your own sheet URLs. Saved preferences take priority.

### Upgrading

Back up your translations and custom prefab changes before removing old copies of Settings and Localization from Assets. Keep only one LocalizationSettings asset and one LocalizationData file. If you already have translations, merge the sample keys into your data and keep your own configuration.

## Tests

With Unity Test Framework installed, add `com.ardat11.settings` to the top-level `testables` array in `Packages/manifest.json`. Run `Ardat11.Settings.Tests` in the Edit Mode tab of Test Runner.

## 📄 License
This project is licensed under the MIT License - feel free to use it in your personal or commercial projects.

---

## Continuous integration and releases

Every branch push and pull request runs the Unity-independent NUnit tests on .NET 8 and checks the UPM archive. Run the Unity Test Runner separately for engine and scene behaviour.

Use stable Semantic Versioning. Increment PATCH for compatible fixes, MINOR for compatible features and MAJOR for breaking changes. Commit the new version in `package.json`, then push the matching tag (for example, `v1.2.3`). Only a passing tag build publishes a GitHub Release with generated notes and an installable `.tgz` file. To pin a Git installation, append the published tag as `#v1.2.3` to the package URL.

Keep the Localization checkout revision in the workflow in sync with the installation URL and the dependency version in `package.json`.
