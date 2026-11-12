// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Diagnostics.CodeAnalysis;

namespace UnityEngine
{
    /// <summary>Models the enabled property used by the sample component.</summary>
    public class MonoBehaviour
    {
        /// <summary>Gets or sets the modeled component state.</summary>
        [SuppressMessage("Naming", "CA1709:Identifiers should be cased correctly", Justification = "Matches the UnityEngine enabled property.")]
        public bool enabled { get; set; } = true;
    }

    /// <summary>Models a serialized field marker for desktop sample compilation.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeFieldAttribute : Attribute { }

    /// <summary>Models the sample's invalid-configuration diagnostic.</summary>
    public static class Debug
    {
        internal static int ErrorCount { get; private set; }

        /// <summary>Records a diagnostic from the modeled sample component.</summary>
        public static void LogError(string message, object context)
        {
            ArgumentException.ThrowIfNullOrEmpty(message);
            ArgumentNullException.ThrowIfNull(context);
            ErrorCount++;
        }
    }
}
