using System;
using BepInEx.Logging;
using UnityEngine;

namespace MissileCamera
{
    internal static class MfdLog
    {
        private sealed class RepeatedMessage
        {
            internal string Text;
            internal float Last;
            internal int Skipped;
            internal bool Allow(string text, out int skipped)
            {
                float now = Time.realtimeSinceStartup;
                if (text != Text || now < Last || now - Last >= 30f)
                {
                    skipped = text == Text ? Skipped : 0;
                    Text = text;
                    Last = now;
                    Skipped = 0;
                    return true;
                }
                if (Skipped < int.MaxValue) Skipped++;
                skipped = 0;
                return false;
            }
        }

        private static readonly RepeatedMessage Discovery = new RepeatedMessage();
        private static readonly RepeatedMessage Missing = new RepeatedMessage();

        internal static void Info(string message)
        {
            RepeatedMessage gate = null;
            if (message != null && message.StartsWith("discoveryRoot=", StringComparison.Ordinal))
            {
                if (Discovery.Text != message) Missing.Text = null;
                gate = Discovery;
            }
            else if (message == "weapons panel not found on cockpit weapon MFD" ||
                     message == "weapons panel not found on MFD root")
                gate = Missing;
            if (gate != null)
            {
                if (!gate.Allow(message, out int skipped)) return;
                if (skipped > 0) message += " (repeated " + skipped + " times; discovery retries retained)";
            }
            MissileCameraPlugin.ModLogger?.LogInfo(message);
        }

        internal static void Warning(string message)
        {
            MissileCameraPlugin.ModLogger?.LogWarning(message);
            UnityEngine.Debug.LogWarning("[MissileCamera] " + message);
        }

        internal static void Error(string message) =>
            MissileCameraPlugin.ModLogger?.LogError(message);
    }
}
