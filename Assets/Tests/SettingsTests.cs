using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ardat11_Localization;
using ardat11_Settings;
using NUnit.Framework;

public class SettingsTests
{
    private static readonly string[] Codes = { "tr", "en", "es", "fr", "de", "it" };

    [TestCase("it", "en", "it")]
    [TestCase("", "tr", "tr")]
    [TestCase("removed", "es", "es")]
    [TestCase(null, null, "tr")]
    public void PrefersValidSavedLanguage(string saved, string current, string expected)
    {
        Assert.AreEqual(expected, SettingsValues.SelectLanguage(Codes, saved, current));
    }

    [Test]
    public void EmptyLanguageListIsSafe()
    {
        Assert.IsNull(SettingsValues.SelectLanguage(new string[0], "tr", "en"));
        Assert.IsNull(SettingsValues.CycleLanguage(new string[0], "en", -1));
    }

    [TestCase("tr", -1, "it")]
    [TestCase("it", 1, "tr")]
    [TestCase("fr", -7, "es")]
    [TestCase("it", int.MaxValue, "tr")]
    public void LanguageChangesWrap(string current, int change, string expected)
    {
        Assert.AreEqual(expected, SettingsValues.CycleLanguage(Codes, current, change));
    }

    [TestCase(0f, -80f)]
    [TestCase(-1f, -80f)]
    [TestCase(float.NaN, -80f)]
    [TestCase(0.5f, -6.0206f)]
    [TestCase(2f, 0f)]
    public void MixerUsesBoundedDecibels(float value, float expected)
    {
        Assert.AreEqual(expected, SettingsValues.Decibels(value), 0.001);
    }

    [TestCase(59.94, 2)]
    [TestCase(60, 1)]
    [TestCase(120, 0)]
    public void PreservesClosestRefreshRate(double preferred, int expected)
    {
        Assert.AreEqual(expected, SettingsValues.ClosestRate(new[] { 144.0, 60, 59.94 }, preferred));
    }

    [Test]
    public void MissingOrStaleSelectionsCannotBeApplied()
    {
        Assert.AreEqual(-1, SettingsValues.ClosestRate(new double[0], 60));
        Assert.IsFalse(SettingsValues.ValidIndex(0, 0));
        Assert.IsFalse(SettingsValues.ValidIndex(-1, 2));
        Assert.IsFalse(SettingsValues.ValidIndex(2, 2));
        Assert.IsTrue(SettingsValues.ValidIndex(1, 2));
    }

    [Test]
    public void EveryCanvasLabelResolvesInEachBundledLanguage()
    {
#if UNITY_EDITOR
        string package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(SettingsTests).Assembly).resolvedPath;
#else
        string package = Directory.GetCurrentDirectory();
#endif
        string root = Path.Combine(package, "Samples~", "SettingsMenu");
        string csv = File.ReadAllText(Path.Combine(root, "Resources", "LocalizationData.txt"));
        string prefab = File.ReadAllText(Path.Combine(root, "Prefabs", "SettingsCanvas.prefab"));
        var keys = Regex.Matches(prefab, @"propertyPath: localizationKey\s+value: (\S+)")
            .Cast<Match>().Select(m => m.Groups[1].Value).ToList();
        CollectionAssert.Contains(keys, "settings.refreshrate");
        CollectionAssert.Contains(keys, "settings.resolution");
        foreach (string code in Codes)
        {
            // Use each language as its own fallback to catch missing cells.
            var table = new TranslationTable(Codes, code, new[] { csv });
            foreach (string key in keys.Concat(Codes))
                Assert.AreNotEqual("MISSING_" + key, table.Localize(key, code), code + "/" + key);
        }
    }

    [Test]
    public void SavedCodesResolveToConfiguredSpelling()
    {
        Assert.AreEqual("es", SettingsValues.SelectLanguage(Codes, " ES ", "tr"));
        Assert.AreEqual("fr", SettingsValues.SelectLanguage(Codes, null, "FR"));
        Assert.AreEqual("de", SettingsValues.CycleLanguage(Codes, " Fr ", 1));
    }
}
