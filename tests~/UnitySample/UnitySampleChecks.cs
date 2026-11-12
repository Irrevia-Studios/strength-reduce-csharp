// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Reflection;
using StrengthReduceExamples;

namespace StrengthReduceChecks
{
    /// <summary>Checks sample logic against a minimal desktop API model.</summary>
    public static class UnitySampleChecks
    {
        /// <summary>Checks valid groups, invalid configuration, and counter wrap.</summary>
        public static void Run(Action<bool, string> check)
        {
            ArgumentNullException.ThrowIfNull(check);
            var sample = new DivisionExample();
            Invoke(sample, "Awake");
            for (uint frame = 0; frame < 100; frame++)
            {
                Invoke(sample, "Update");
                check(sample.CurrentGroup == frame / 7 && sample.FrameInGroup == frame % 7, "Unity sample group result");
            }

            Set(sample, "_frame", uint.MaxValue);
            Invoke(sample, "Update");
            check(sample.CurrentGroup == uint.MaxValue / 7 && sample.FrameInGroup == uint.MaxValue % 7, "Unity sample maximum frame");
            Invoke(sample, "Update");
            check(sample.CurrentGroup == 0 && sample.FrameInGroup == 0, "Unity sample explicit counter wrap");

            foreach (int invalid in new[] { 0, -1, int.MinValue })
            {
                var invalidSample = new DivisionExample();
                Set(invalidSample, "framesPerGroup", invalid);
                int errors = UnityEngine.Debug.ErrorCount;
                Invoke(invalidSample, "Awake");
                Invoke(invalidSample, "Update");
                check(!invalidSample.enabled && UnityEngine.Debug.ErrorCount == errors + 1, "Unity sample invalid input disables component");
                check(invalidSample.CurrentGroup == 0 && invalidSample.FrameInGroup == 0, "Unity sample invalid state remains unused");
            }
        }

        private static void Invoke(DivisionExample sample, string method)
        {
            MethodInfo selected = typeof(DivisionExample).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("Sample method is missing.");
            selected.Invoke(sample, null);
        }

        private static void Set(DivisionExample sample, string field, object value)
        {
            FieldInfo selected = typeof(DivisionExample).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("Sample field is missing.");
            selected.SetValue(sample, value);
        }
    }
}
