using Sandbox.ModAPI;
using System;
using System.Collections.Generic;
using VRage.Game.ModAPI;

namespace ZeoNav
{
    // Relative Top Speed publishes a live, per-physical-group ceiling over this
    // mod-message channel. Bind only the two endpoints Nav needs, by exact type.
    internal static class RelativeSpeedCapAdapter
    {
        private const long Channel = 2772681332;
        private static Action<string> log;
        private static bool registered;
        private static DateTime lastRequest;
        private static Func<IMyCubeGrid, bool> isGoverned;
        private static Func<IMyCubeGrid, float> getEffectiveSpeedCeiling;

        internal static void Init(Action<string> logger)
        {
            if (registered) return;
            log = logger;
            try
            {
                MyAPIGateway.Utilities.RegisterMessageHandler(Channel, Accept);
                registered = true;
                RequestIfNeeded(true);
            }
            catch (Exception ex) { log?.Invoke("RTS API registration unavailable: " + ex.Message); }
        }

        internal static void Dispose()
        {
            if (registered)
            {
                try { MyAPIGateway.Utilities.UnregisterMessageHandler(Channel, Accept); } catch { }
            }
            registered = false;
            isGoverned = null;
            getEffectiveSpeedCeiling = null;
            lastRequest = DateTime.MinValue;
            log = null;
        }

        private static void RequestIfNeeded(bool force = false)
        {
            if (!registered || (!force && (DateTime.UtcNow - lastRequest).TotalSeconds < 5)) return;
            lastRequest = DateTime.UtcNow;
            try { MyAPIGateway.Utilities.SendModMessage(Channel, "ApiEndpointRequest"); } catch { }
        }

        internal static void Accept(object message)
        {
            // SendModMessage echoes our own request to registered consumers.
            var endpoints = message as IReadOnlyDictionary<string, Delegate>;
            if (endpoints == null) return;
            Delegate governed, ceiling;
            if (!endpoints.TryGetValue("IsGoverned", out governed) ||
                !endpoints.TryGetValue("GetEffectiveSpeedCeiling", out ceiling)) return;
            var boundGoverned = governed as Func<IMyCubeGrid, bool>;
            var boundCeiling = ceiling as Func<IMyCubeGrid, float>;
            if (boundGoverned == null || boundCeiling == null) return;
            bool first = isGoverned == null;
            isGoverned = boundGoverned;
            getEffectiveSpeedCeiling = boundCeiling;
            if (first) log?.Invoke("RTS API READY: governed effective speed ceiling");
        }

        internal static bool TryGet(IMyCubeGrid grid, out double speed)
        {
            speed = 0;
            if (grid == null) return false;
            if (isGoverned == null || getEffectiveSpeedCeiling == null)
            {
                RequestIfNeeded();
                return false;
            }
            try
            {
                if (!isGoverned(grid)) return false;
                float value = getEffectiveSpeedCeiling(grid);
                if (value <= 1 || float.IsNaN(value) || float.IsInfinity(value)) return false;
                speed = value;
                return true;
            }
            catch
            {
                // A server/world unload invalidates the old delegate target.
                isGoverned = null;
                getEffectiveSpeedCeiling = null;
                RequestIfNeeded(true);
                return false;
            }
        }
    }
}
