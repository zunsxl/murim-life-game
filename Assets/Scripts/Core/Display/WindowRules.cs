namespace Murim.Core.Display
{
    /// <summary>
    /// Default 16:9 launch window sizing rules based on active desktop dimensions.
    /// </summary>
    public static class WindowRules
    {
        /// <summary>
        /// Chooses the largest standard 16:9 windowed client size that fits comfortably on the desktop.
        /// </summary>
        public static (int width, int height) DefaultSize(int desktopW, int desktopH)
        {
            if (desktopW >= 2560 && desktopH >= 1440)
            {
                return (1920, 1080);
            }

            if (desktopW >= 1920 && desktopH >= 1080)
            {
                return (1600, 900);
            }

            return (1280, 720);
        }
    }
}
