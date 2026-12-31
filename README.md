# Unity Advanced Settings Menu Asset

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

## 🛠️ Installation & Setup

### Import into Unity 6

1. Import [ardat11_Settings.unitypackage](Package/ardat11_Settings.unitypackage) with TextMesh Pro and Unity UI available. The package includes the localization runtime, editor tools and six-language sample. Keep only one copy of Unity-Localization and one LocalizationSettings asset. Back up custom translations before upgrading.
2. Add `Assets/ardat11_Settings/Prefabs/SettingsCanvas.prefab` to the scene. Assign the camera for FOV or tag it MainCamera.
3. Configure `ardat11_Localization/Resources/LocalizationSettings.asset` to change the default language. A valid preference stored under `ardat11.Settings.Language` takes priority. When syncing a sheet, remove blank separator rows and spreadsheet errors first.

### Working from source

Run `python Tools/restore_localization.py` from the repository root before opening the source in Unity. This restores Scripts and Editor from [Unity-Localization 4755dcd](https://github.com/ardat11/Unity-Localization/tree/4755dcd9f4be64ef328b892e03712ccc485066c4) after verifying the package checksum. It leaves the Settings prefabs and translation resources intact. For offline setup pass the matching upstream .unitypackage path as the first argument.

Copy the restored Assets tree to the project root. With Unity Test Framework installed, run Ardat11.Settings.Tests in Edit Mode. The tests use the bundled canvas and translation data under Assets/ardat11_Settings.

## 📄 License
This project is licensed under the MIT License - feel free to use it in your personal or commercial projects.

---
