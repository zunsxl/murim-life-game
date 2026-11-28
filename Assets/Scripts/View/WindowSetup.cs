using Murim.Core.Display;
using UnityEngine;

namespace Murim.View
{
    /// <summary>
    /// Applies the initial windowed client size based on the active monitor's dimensions.
    /// </summary>
    public static class WindowSetup
    {
        /// <summary>
        /// Sets the player window to the spec-defined 16:9 size for the active display.
        /// </summary>
        public static void ApplyDefaultSize()
        {
            DisplayInfo displayInfo = Screen.mainWindowDisplayInfo;
            int desktopW = displayInfo.width;
            int desktopH = displayInfo.height;
            if (desktopW <= 0 || desktopH <= 0)
            {
                Resolution current = Screen.currentResolution;
                desktopW = current.width;
                desktopH = current.height;
            }

            (int width, int height) = WindowRules.DefaultSize(desktopW, desktopH);
            Screen.SetResolution(width, height, FullScreenMode.Windowed);
        }
    }
}
