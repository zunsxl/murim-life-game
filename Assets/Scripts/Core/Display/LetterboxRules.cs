using System;

namespace Murim.Core.Display
{
    /// <summary>
    /// Integer-exact 16:9 letterboxing and pillarboxing viewport calculation.
    /// </summary>
    public static class LetterboxRules
    {
        /// <summary>
        /// Computes the centered 16:9 viewport rectangle <c>(x, y, w, h)</c> inside <paramref name="screenW"/> by <paramref name="screenH"/>.
        /// Returns <c>(0, 0, 0, 0)</c> when <paramref name="screenW"/> &lt; 16 or <paramref name="screenH"/> &lt; 9.
        /// </summary>
        public static (int x, int y, int w, int h) Fit(int screenW, int screenH)
        {
            if (screenW < 16 || screenH < 9)
            {
                return (0, 0, 0, 0);
            }

            long sw = screenW;
            long sh = screenH;
            int w;
            int h;

            if (sw * 9L >= sh * 16L)
            {
                h = screenH;
                w = (int)Math.Min(sw, (sh * 32L + 9L) / 18L);
            }
            else
            {
                w = screenW;
                h = (int)Math.Min(sh, (sw * 18L + 16L) / 32L);
            }

            int x = (screenW - w) / 2;
            int y = (screenH - h) / 2;
            return (x, y, w, h);
        }
    }
}
