/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using Org.Jsoup.Internal;
using SharpenRuntime;

namespace Org.Jsoup.Parser {
    public class HtmlTreeBuilderStateTest {
        internal static IList<Object[]> FindConstantArrays(Type aClass) {
            List<Object[]> array = new List<Object[]>();
            // getDeclaredFields: the fields of the class itself, also the non public ones
            System.Reflection.BindingFlags declared = System.Reflection.BindingFlags.DeclaredOnly
                | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic;
            foreach (System.Reflection.FieldInfo field in aClass.GetFields(declared)) {
                if (!field.IsPrivate && field.FieldType.IsArray) {
                    array.Add((Object[])field.GetValue(null));
                }
            }
            return array;
        }


//\cond DO_NOT_DOCUMENT
        internal static void EnsureSorted(IList<Object[]> constants) {
            foreach (Object[] array in constants) {
                Object[] copy = JavaArrays.CopyOf(array, array.Length);
                JavaArrays.Sort(array);
                NUnit.Framework.Assert.AreEqual(array, copy);
            }
        }
//\endcond

        [NUnit.Framework.Test]
        public virtual void EnsureArraysAreSorted() {
            IList<Object[]> constants = HtmlTreeBuilderStateTest.FindConstantArrays(typeof(HtmlTreeBuilderState.Constants
                ));
            EnsureSorted(constants);
            NUnit.Framework.Assert.AreEqual(37, constants.Count);
        }

        [NUnit.Framework.Test]
        public virtual void EnsureTagSearchesAreKnownTags() {
            IList<Object[]> constants = HtmlTreeBuilderStateTest.FindConstantArrays(typeof(HtmlTreeBuilderState.Constants
                ));
            foreach (Object[] constant in constants) {
                String[] tagNames = (String[])constant;
                foreach (String tagName in tagNames) {
                    if (StringUtil.InSorted(tagName, HtmlTreeBuilderState.Constants.InBodyStartInputAttribs)) {
                        continue;
                    }
                    // odd one out in the constant
                    NUnit.Framework.Assert.IsTrue(Org.Jsoup.Parser.Tag.IsKnownTag(tagName), SharpenRuntime.JavaString.Format("Unknown tag name: %s"
                        , tagName));
                }
            }
        }

        [NUnit.Framework.Test]
        public virtual void NestedAnchorElements01() {
            String html = "<html>\n" + "  <body>\n" + "    <a href='#1'>\n" + "        <div>\n" + "          <a href='#2'>child</a>\n"
                 + "        </div>\n" + "    </a>\n" + "  </body>\n" + "</html>";
            String s = Org.Jsoup.Jsoup.Parse(html).ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n" + " <head></head>\n" + " <body>\n" + "  <a href=\"#1\"> </a>\n"
                 + "  <div>\n" + "   <a href=\"#1\"> </a><a href=\"#2\">child</a>\n" + "  </div>\n" + " </body>\n" + "</html>"
                , s, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NestedAnchorElements02() {
            String html = "<html>\n" + "  <body>\n" + "    <a href='#1'>\n" + "      <div>\n" + "        <div>\n" + "          <a href='#2'>child</a>\n"
                 + "        </div>\n" + "      </div>\n" + "    </a>\n" + "  </body>\n" + "</html>";
            String s = Org.Jsoup.Jsoup.Parse(html).ToString();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<html>\n" + " <head></head>\n" + " <body>\n" + "  <a href=\"#1\"> </a>\n"
                 + "  <div>\n" + "   <a href=\"#1\"> </a>\n" + "   <div>\n" + "    <a href=\"#1\"> </a><a href=\"#2\">child</a>\n"
                 + "   </div>\n" + "  </div>\n" + " </body>\n" + "</html>", s, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }
    }
}
