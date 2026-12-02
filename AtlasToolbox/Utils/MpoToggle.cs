using AtlasToolbox.Atlas;
using Microsoft.Win32;
using System;
using System.Threading.Tasks;

namespace AtlasToolbox.Utils
{
    /// <summary>
    /// Multi-plane Overlay (MPO): the DWM registry switch Atlas documents for flickering
    /// during hardware-accelerated video playback. Not an Atlas catalog toggle.
    /// </summary>
    public static class MpoToggle
    {
        private const string KeyPath = @"HKLM\SOFTWARE\Microsoft\Windows\Dwm";
        private const string ValueName = "OverlayTestMode";
        private const int DisabledValue = 5;

        /// <summary>Whether MPO is left on: OverlayTestMode is absent or not the disable value.</summary>
        public static bool IsEnabled() => !RegistryHelper.IsMatch(KeyPath, ValueName, DisabledValue);

        /// <summary>
        /// Turns MPO on (removes OverlayTestMode) or off (sets it to 5), then asks for a
        /// restart, as Atlas's GPU docs require.
        /// </summary>
        public static async Task<bool> SetAsync(bool enabled)
        {
            try
            {
                if (enabled)
                {
                    RegistryHelper.DeleteValue(KeyPath, ValueName);
                }
                else
                {
                    RegistryHelper.SetValue(KeyPath, ValueName, DisabledValue, RegistryValueKind.DWord);
                }

                App.logger.Info($"[MPO] {(enabled ? "Enabled" : "Disabled")} Multi-plane Overlay");
                await ToggleActions.RecommendRestartAsync();
                return true;
            }
            catch (Exception ex)
            {
                App.logger.Error(ex, $"[MPO] Couldn't {(enabled ? "enable" : "disable")} Multi-plane Overlay");
                await ToggleActions.ShowFailureAsync(ex.Message);
                return false;
            }
        }
    }
}
