using System;
using System.Collections.Generic;

namespace ardat11_Settings
{
    public static class SettingsValues
    {
        private static int LanguageIndex(IList<string> codes, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return -1;
            string normalized = value.Trim();
            for (int i = 0; i < codes.Count; i++)
                if (string.Equals(codes[i], normalized, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        public static string SelectLanguage(IList<string> codes, string saved, string current)
        {
            if (codes == null || codes.Count == 0) return null;
            int index = LanguageIndex(codes, saved);
            if (index < 0) index = LanguageIndex(codes, current);
            return codes[Math.Max(0, index)];
        }

        public static string CycleLanguage(IList<string> codes, string current, int change)
        {
            if (codes == null || codes.Count == 0) return null;
            int start = Math.Max(0, LanguageIndex(codes, current));
            int index = (int)(((long)start + change) % codes.Count);
            return codes[index < 0 ? index + codes.Count : index];
        }

        public static float Volume(float value) =>
            float.IsNaN(value) ? 0f : Math.Max(0f, Math.Min(1f, value));

        public static float Decibels(float value) =>
            (float)(20 * Math.Log10(Math.Max(0.0001, Volume(value))));

        public static bool ValidIndex(int index, int count) => index >= 0 && index < count;

        public static int ClosestRate(IList<double> rates, double preferred)
        {
            if (rates == null || rates.Count == 0) return -1;
            int best = 0;
            for (int i = 1; i < rates.Count; i++)
                if (Math.Abs(rates[i] - preferred) < Math.Abs(rates[best] - preferred))
                    best = i;
            return best;
        }
    }
}
