using Murim.Core.Display;
using NUnit.Framework;

namespace Murim.Core.Tests
{
    public sealed class DisplayTests
    {
        [TestCase(1920, 1080, 0, 0, 1920, 1080, TestName = "T-CORE-16_Fit_1920x1080")]
        [TestCase(1280, 720, 0, 0, 1280, 720, TestName = "T-CORE-16_Fit_1280x720")]
        [TestCase(1920, 1200, 0, 60, 1920, 1080, TestName = "T-CORE-16_Fit_1920x1200")]
        [TestCase(2560, 1080, 320, 0, 1920, 1080, TestName = "T-CORE-16_Fit_2560x1080")]
        [TestCase(1000, 1000, 0, 218, 1000, 563, TestName = "T-CORE-16_Fit_1000x1000")]
        [TestCase(1366, 768, 0, 0, 1365, 768, TestName = "T-CORE-16_Fit_1366x768")]
        [TestCase(15, 100, 0, 0, 0, 0, TestName = "T-CORE-16_Fit_BelowMinWidth")]
        [TestCase(100, 8, 0, 0, 0, 0, TestName = "T-CORE-16_Fit_BelowMinHeight")]
        public void T_CORE_16_LetterboxRulesFitMatchesSpec(
            int screenW,
            int screenH,
            int expectedX,
            int expectedY,
            int expectedW,
            int expectedH)
        {
            // T-CORE-16 (EC-1, F-06, RC-8)
            (int x, int y, int w, int h) rect = LetterboxRules.Fit(screenW, screenH);
            Assert.That(rect, Is.EqualTo((expectedX, expectedY, expectedW, expectedH)));
        }

        [TestCase(3840, 2160, 1920, 1080, TestName = "T-CORE-17_DefaultSize_3840x2160")]
        [TestCase(2560, 1440, 1920, 1080, TestName = "T-CORE-17_DefaultSize_2560x1440")]
        [TestCase(2559, 1440, 1600, 900, TestName = "T-CORE-17_DefaultSize_2559x1440")]
        [TestCase(2560, 1080, 1600, 900, TestName = "T-CORE-17_DefaultSize_2560x1080")]
        [TestCase(1920, 1080, 1600, 900, TestName = "T-CORE-17_DefaultSize_1920x1080")]
        [TestCase(1366, 768, 1280, 720, TestName = "T-CORE-17_DefaultSize_1366x768")]
        public void T_CORE_17_WindowRulesDefaultSizeMatchesSpec(
            int desktopW,
            int desktopH,
            int expectedW,
            int expectedH)
        {
            // T-CORE-17 (F-06, RC-8)
            (int width, int height) size = WindowRules.DefaultSize(desktopW, desktopH);
            Assert.That(size, Is.EqualTo((expectedW, expectedH)));
        }
    }
}
