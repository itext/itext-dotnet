/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
namespace Org.Jsoup {
    [NUnit.Framework.Category("UnitTest")]
    public class MultiLocaleExtension {
        /// <summary>The locales the multi locale tests run with.</summary>
        public static System.Collections.Generic.IEnumerable<object[]> Locales() {
            yield return new object[] { System.Globalization.CultureInfo.InvariantCulture };
            yield return new object[] { new System.Globalization.CultureInfo("tr", false) };
        }

        /// <summary>
        /// Runs the test once for every locale of <see cref="Locales"/>, and restores the culture the test changes
        /// (Locale.setDefault) afterwards.
        /// </summary>
        [System.AttributeUsage(System.AttributeTargets.Method)]
        public sealed class MultiLocaleTestAttribute : NUnit.Framework.TestCaseSourceAttribute,
            NUnit.Framework.ITestAction {
            private System.Globalization.CultureInfo culture;

            public MultiLocaleTestAttribute()
                : base(typeof(MultiLocaleExtension), nameof(Locales)) {
            }

            public NUnit.Framework.ActionTargets Targets {
                get { return NUnit.Framework.ActionTargets.Test; }
            }

            public void BeforeTest(NUnit.Framework.Interfaces.ITest test) {
                culture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            }

            public void AfterTest(NUnit.Framework.Interfaces.ITest test) {
                System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            }
        }

    }
}
