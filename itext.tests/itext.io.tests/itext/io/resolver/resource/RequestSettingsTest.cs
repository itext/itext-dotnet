/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.Test;

namespace iText.IO.Resolver.Resource {
    [NUnit.Framework.Category("UnitTest")]
    public class RequestSettingsTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void SettingRequestHeadersOverridesExistingTest() {
            RequestSettings settings = new RequestSettings().WithRequestHeader("Header1", "Value1");
            settings.WithRequestHeaders(JavaCollectionsUtil.SingletonMap("Header2", "Value2"));
            NUnit.Framework.Assert.AreEqual(1, settings.GetRequestHeaders().Count);
            NUnit.Framework.Assert.AreEqual("Value2", settings.GetRequestHeaders().Get("Header2"));
        }

        [NUnit.Framework.Test]
        public virtual void SettingRequestHeadersToNullCreatesEmptyMapTest() {
            RequestSettings settings = new RequestSettings().WithRequestHeader("Header1", "Value1");
            settings.WithRequestHeaders(null);
            NUnit.Framework.Assert.AreEqual(0, settings.GetRequestHeaders().Count);
        }

        [NUnit.Framework.Test]
        public virtual void SettingRedirectIterationLimitZeroFailsTest() {
            NUnit.Framework.Assert.Catch(typeof(ArgumentException), () => {
                new RequestSettings().WithRedirectIterationLimit(0);
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void SettingNullUrlFilterAllowsAllTest() {
            RequestSettings settings = new RequestSettings().WithUrlFilter(null);
            NUnit.Framework.Assert.IsTrue(settings.GetUrlFilter()(null));
            NUnit.Framework.Assert.IsTrue(settings.GetUrlFilter()(new Uri("http://example.com/blabla")));
            NUnit.Framework.Assert.IsTrue(settings.GetUrlFilter()(new Uri("http://example.com/test.exe")));
            NUnit.Framework.Assert.IsTrue(settings.GetUrlFilter()(new Uri("http://example.com/test.c")));
            NUnit.Framework.Assert.IsTrue(settings.GetUrlFilter()(new Uri("http://example.com/test.sh")));
        }

        [NUnit.Framework.Test]
        public virtual void SettingNullRedirectFilterAllowsAllTest() {
            RequestSettings settings = new RequestSettings().WithRedirectFilter(null, null);
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(null, null));
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(new Uri("https://example.com/blabla"), new Uri(
                "http://example.com/blabla")));
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(new Uri("http://example.com"), new Uri("file:///test.txt"
                )));
        }

        [NUnit.Framework.Test]
        public virtual void SettingNullRedirectFilterMessageMethodCreatesDefaultMessageTest() {
            RequestSettings settings = new RequestSettings().WithRedirectFilter((o, n) => true, null);
            String uri1 = "https://example.com/blabla";
            String uri2 = "http://example.com/foo";
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.REDIRECT_FILTER_FAILED, settings.GetRedirectMessageFunction
                ()(new Uri(uri1), new Uri(uri2)));
        }

        [NUnit.Framework.Test]
        public virtual void SettingNegateReadTimeoutFailsTest() {
            NUnit.Framework.Assert.Catch(typeof(ArgumentException), () => {
                new RequestSettings().WithReadTimeout(-1);
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void SettingNegativeConnectTimeoutFailsTest() {
            NUnit.Framework.Assert.Catch(typeof(ArgumentException), () => {
                new RequestSettings().WithConnectTimeout(-1);
            }
            );
        }

        [NUnit.Framework.Test]
        public virtual void TestDefaultRedirectFilter() {
            RequestSettings settings = new RequestSettings();
            NUnit.Framework.Assert.IsFalse(settings.GetRedirectFilter()(new Uri("https://example.com/blabla"), new Uri
                ("http://example.com/blabla")));
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(new Uri("http://example.com"), new Uri("Http://example.com"
                )));
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(new Uri("http://example.com"), new Uri("http://other.example.com"
                )));
            NUnit.Framework.Assert.IsTrue(settings.GetRedirectFilter()(new Uri("http://example.com"), new Uri("https://other.example.com"
                )));
        }

        [NUnit.Framework.Test]
        public virtual void TestDefaultRedirectFilterMessageFunctionTest() {
            RequestSettings settings = new RequestSettings();
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.PROTOCOL_CHANGE_NOT_ALLOWED_REDIRECTION, settings.GetRedirectMessageFunction
                ()(new Uri("https://example.com/blabla"), new Uri("http://example.com/blabla")));
        }

        [NUnit.Framework.Test]
        public virtual void CopyConstructorTest() {
            RequestSettings original = new RequestSettings().WithConnectTimeout(1000).WithReadTimeout(2000).WithResourceSizeByteLimit
                (5_000_000).WithRedirectIterationLimit(5).WithUrlFilter((url) => url.Host.Equals("example.com")).WithRedirectFilter
                ((from, to) => from.Host.Equals(to.Host), (from, to) => "Redirect from " + from + " to " + to + " is not allowed"
                ).WithRequestHeader("Header1", "Value1").WithRequestContent(new byte[] { 1, 2, 3 });
            RequestSettings copy = new RequestSettings(original);
            NUnit.Framework.Assert.AreEqual(original.GetConnectTimeout(), copy.GetConnectTimeout());
            NUnit.Framework.Assert.AreEqual(original.GetReadTimeout(), copy.GetReadTimeout());
            NUnit.Framework.Assert.AreEqual(original.GetResourceSizeByteLimit(), copy.GetResourceSizeByteLimit());
            NUnit.Framework.Assert.AreEqual(original.GetMaxRedirects(), copy.GetMaxRedirects());
            NUnit.Framework.Assert.AreEqual(original.GetUrlFilter(), copy.GetUrlFilter());
            NUnit.Framework.Assert.AreEqual(original.GetRedirectFilter(), copy.GetRedirectFilter());
            NUnit.Framework.Assert.AreEqual(original.GetRedirectMessageFunction(), copy.GetRedirectMessageFunction());
            NUnit.Framework.Assert.AreEqual(original.GetRequestHeaders(), copy.GetRequestHeaders());
            NUnit.Framework.Assert.AreEqual(original.GetSslContext(), copy.GetSslContext());
            NUnit.Framework.Assert.AreEqual(original.GetRequestContent(), copy.GetRequestContent());
            copy.WithRequestContent(new byte[] { 4, 5, 6 });
            NUnit.Framework.Assert.AreNotEqual(original.GetRequestContent(), copy.GetRequestContent());
            NUnit.Framework.Assert.AreNotEqual(original, copy);
            NUnit.Framework.Assert.AreNotEqual(original.GetHashCode(), copy.GetHashCode());
            copy.WithRequestHeader("Header1", "Value2");
            NUnit.Framework.Assert.AreNotEqual(original.GetRequestHeaders(), copy.GetRequestHeaders());
            NUnit.Framework.Assert.AreNotEqual(original, copy);
        }
    }
}
