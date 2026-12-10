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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Util;
using iText.Test;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace iText.IO.Resolver.Resource {
    // Android-Conversion-Skip-Line (TestResourceServer is not supported on Android)
    [NUnit.Framework.Category("IntegrationTest")]
    public class DefaultResourceRetrieverTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/resolver/resource/";

        public const String HEADER_NAME_USER_AGENT = "User-agent";

        public const String HEADER_NAME_TEST_HEADER = "Test-header";

        public const String HEADER_VALUE_DEFAULT_USER_AGENT = "DEFAULT User Agent";

        public const String HEADER_VALUE_TEST_USER_AGENT = "TEST User Agent";

        public const String HEADER_VALUE_DEFAULT_TEST_HEADER = "DEFAULT test header";

        public const String COMPLETE_USER_AGENT = HEADER_NAME_USER_AGENT + ": " + HEADER_VALUE_DEFAULT_USER_AGENT;

        public const String COMPLETE_TEST_USER_AGENT = HEADER_NAME_USER_AGENT + ": " + HEADER_VALUE_TEST_USER_AGENT;

        public const String COMPLETE_TEST_HEADER = HEADER_NAME_TEST_HEADER + ": " + HEADER_VALUE_DEFAULT_TEST_HEADER;

        // Android-Conversion-Skip-Block-Start (DEVSIX-6459 Some different random connect exceptions on Android)
        private TestResourceServer server;

        [NUnit.Framework.TearDown]
        public virtual void TearDown() {
            if (server != null) {
                server.StopServer();
            }
        }

        // Android-Conversion-Skip-Block-End (DEVSIX-6459 Some different random connect exceptions on Android)
        [NUnit.Framework.Test]
        public virtual void ConnectionSettingsSetterAndGetterTest() {
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            RequestSettings requestSettings = new RequestSettings().WithConnectTimeout(1000).WithReadTimeout(2000).WithUrlFilter
                ((url) => url.Scheme.Equals("https"));
            resourceRetriever.SetRequestSettings(requestSettings);
            NUnit.Framework.Assert.AreEqual(1000, resourceRetriever.GetRequestSettings().GetConnectTimeout());
            NUnit.Framework.Assert.AreEqual(2000, resourceRetriever.GetRequestSettings().GetReadTimeout());
            NUnit.Framework.Assert.IsFalse(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("http://example.com"
                )));
            NUnit.Framework.Assert.IsTrue(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("https://example.com"
                )));
            NUnit.Framework.Assert.AreEqual(requestSettings.GetRequestContent(), resourceRetriever.GetRequestSettings(
                ).GetRequestContent());
            NUnit.Framework.Assert.AreEqual(requestSettings.GetRequestHeaders(), resourceRetriever.GetRequestSettings(
                ).GetRequestHeaders());
            NUnit.Framework.Assert.AreEqual(requestSettings.GetResourceSizeByteLimit(), resourceRetriever.GetRequestSettings
                ().GetResourceSizeByteLimit());
            NUnit.Framework.Assert.AreEqual(requestSettings.GetResourceSizeByteLimit(), resourceRetriever.GetRequestSettings
                ().GetResourceSizeByteLimit());
            NUnit.Framework.Assert.AreEqual(requestSettings.GetMaxRedirects(), resourceRetriever.GetRequestSettings().
                GetMaxRedirects());
            NUnit.Framework.Assert.AreEqual(requestSettings.GetSslContext(), resourceRetriever.GetRequestSettings().GetSslContext
                ());
        }

        [NUnit.Framework.Test]
        public virtual void SetRequestSettingsWithUrlFilterHonorsFilterUrlMethodTest() {
            DefaultResourceRetriever resourceRetriever = new FilteredResourceRetriever((url
                ) => "https".Equals(url.Scheme));
            RequestSettings requestSettings = new RequestSettings().WithConnectTimeout(1000).WithReadTimeout(2000).WithUrlFilter
                ((url) => url.Port == 8443);
            resourceRetriever.SetRequestSettings(requestSettings);
            NUnit.Framework.Assert.IsFalse(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("https://example.com"
                )));
            NUnit.Framework.Assert.IsFalse(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("http://example.com"
                )));
            NUnit.Framework.Assert.IsFalse(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("http://example.com:8443"
                )));
            NUnit.Framework.Assert.IsTrue(resourceRetriever.GetRequestSettings().GetUrlFilter()(new Uri("https://example.com:8443"
                )));
        }

        [NUnit.Framework.Test]
        public virtual void ConnectTimeoutTest() {
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetConnectTimeout(500);
            NUnit.Framework.Assert.AreEqual(500, resourceRetriever.GetConnectTimeout());
        }

        [NUnit.Framework.Test]
        public virtual void ReadTimeoutTest() {
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetReadTimeout(500);
            NUnit.Framework.Assert.AreEqual(500, resourceRetriever.GetReadTimeout());
        }

        [NUnit.Framework.Test]
        public virtual void SetResourceByLimitTest() {
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetResourceSizeByteLimit(1000);
            NUnit.Framework.Assert.AreEqual(1000, resourceRetriever.GetResourceSizeByteLimit());
        }

        [NUnit.Framework.Test]
        public virtual void FilterOutFilteredResourcesTest() {
            Uri exampleDomainPage = UrlUtil.ToNormalizedURI(SOURCE_FOLDER + "example-dom-page.html");
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetrieverTest.FilteredResourceRetriever((url
                ) => false);
            NUnit.Framework.Assert.IsFalse(resourceRetriever.UrlFilter(exampleDomainPage));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(Exceptions.IOException), 
                () => resourceRetriever.GetInputStreamByUrl(exampleDomainPage));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                , exampleDomainPage.ToString()), ex.Message);
            ex = NUnit.Framework.Assert.Catch(typeof(Exceptions.IOException), () => resourceRetriever.Get(exampleDomainPage
                , new byte[0], new Dictionary<String, String>(0)));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                , exampleDomainPage.ToString()), ex.Message);
        }

        // Android-Conversion-Skip-Block-Start (DEVSIX-6459 Some different random connect exceptions on Android)
        [NUnit.Framework.Test]
        public virtual void RetrieveResourceReadTimeoutTest() {
            server = new TestResourceServer((cs, r) => {
                    //nothing to return here, just sleep to simulate a read timeout
                    Thread.Sleep(1000);                
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetReadTimeout(500);
            Exception e_1 = NUnit.Framework.Assert.Catch(typeof(WebException), () => resourceRetriever.GetInputStreamByUrl
                (url));            
        }

        [NUnit.Framework.Test]
        public virtual void RetrieveResourceConnectTimeoutTest() {
            Uri url = new Uri("http://10.255.255.1/");
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetConnectTimeout(500);
            Exception e = NUnit.Framework.Assert.Catch(typeof(WebException), () => UrlUtil.Get(url));
            System.Console.WriteLine(e.Message);

            NUnit.Framework.Assert.IsTrue(e.Message.Contains("timed out") || e.Message.Contains("after a period of time") || e.Message.Contains
                ("unreachable") || e.Message.Contains("Unable to connect"));            
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingFilterGetTest() {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", "/redirected4.xhtml"
                , "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetrieverTest.FilteredResourceRetriever((uri
                ) => !uri.PathAndQuery.EndsWith("xhtml"));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(Exceptions.IOException), 
                () => resourceRetriever.Get(url, new byte[0], new Dictionary<String, String>(0)));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                , url.ToString() + "redirected4.xhtml"), ex.Message);
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingFilterGetInputStreamByUrlTest() {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", "/redirected4.xhtml"
                , "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetrieverTest.FilteredResourceRetriever((uri
                ) => !uri.PathAndQuery.EndsWith("xhtml"));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(Exceptions.IOException), 
                () => resourceRetriever.GetInputStreamByUrl(url));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                , url.ToString() + "redirected4.xhtml"), ex.Message);
        }

        [NUnit.Framework.Test]
        public virtual void LoadGetByteArrayByUrl() {
            Uri itextBlogPost = UrlUtil.ToNormalizedURI(SOURCE_FOLDER + "itext-blog-post.html");
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            byte[] data = resourceRetriever.GetByteArrayByUrl(itextBlogPost);
            NUnit.Framework.Assert.IsNotNull(data);
            NUnit.Framework.Assert.IsTrue(data.Length > 0);
        }

        [NUnit.Framework.Test]
        public virtual void LoadWithRequestAndMixedHeadersTest() {
            IDictionary<String, IList<String>> headers = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) => {
                foreach (var header in r.GetHeaders())
                {
                    headers[header.Key] = header.Value;
                }
                
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            IDictionary<String, String> defaultHeaders = new Dictionary<String, String>(3);
            defaultHeaders.Put(HEADER_NAME_USER_AGENT, HEADER_VALUE_DEFAULT_USER_AGENT);
            defaultHeaders.Put(HEADER_NAME_TEST_HEADER, HEADER_VALUE_DEFAULT_TEST_HEADER);
            resourceRetriever.SetRequestHeaders(defaultHeaders);
            IDictionary<String, String> getHeaders = JavaCollectionsUtil.SingletonMap(HEADER_NAME_USER_AGENT, HEADER_VALUE_TEST_USER_AGENT
                );
            try {
                resourceRetriever.Get(url, new byte[0], getHeaders);
            }
            catch (Exception) {
            }

            StringBuilder logMessage = new StringBuilder("Headers received by the server (").Append(headers.Count).Append("):\n");
            foreach (var header in headers)
            {
                logMessage.AppendLine(header.Key + ": " + String.Join(", ", header.Value));
            }
            // exception is expected here, but we do not care
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT)), logMessage.ToString());
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(TestResourceServer.Normalize(HEADER_NAME_TEST_HEADER)), logMessage.ToString());
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_TEST_USER_AGENT, headers.Get(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT))[0],logMessage.ToString());
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_DEFAULT_TEST_HEADER, headers.Get(TestResourceServer.Normalize(HEADER_NAME_TEST_HEADER))[0], logMessage.ToString());
        }

        [NUnit.Framework.Test]
        public virtual void LoadWithRequestGetHeadersTest() {
            IDictionary<String, IList<String>> headers = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) => {
                foreach (var header in r.GetHeaders())
                {
                    headers[header.Key] = header.Value;
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            IDictionary<String, String> getHeaders = JavaCollectionsUtil.SingletonMap(HEADER_NAME_USER_AGENT, HEADER_VALUE_TEST_USER_AGENT
                );
            try {
                resourceRetriever.Get(url, new byte[0], getHeaders);
            }
            catch (Exception) {
            }
            // exception is expected here, but we do not care
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT)));
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_TEST_USER_AGENT, headers.Get(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT))[0]);
        }

        [NUnit.Framework.Test]
        public virtual void LoadWithPresetHeaderTest() {
            IDictionary<String, IList<String>> headers = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) => {
                foreach (var header in r.GetHeaders())
                {
                    headers[header.Key] = header.Value;
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            IDictionary<String, String> defaultHeaders = new Dictionary<String, String>(3);
            defaultHeaders.Put(HEADER_NAME_USER_AGENT, HEADER_VALUE_DEFAULT_USER_AGENT);
            defaultHeaders.Put(HEADER_NAME_TEST_HEADER, HEADER_VALUE_DEFAULT_TEST_HEADER);
            resourceRetriever.SetRequestHeaders(defaultHeaders);
            try {
                resourceRetriever.Get(url, new byte[0], null);
            }
            catch (Exception) {
            }
            // exception is expected here, but we do not care
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT)));
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(TestResourceServer.Normalize(HEADER_NAME_TEST_HEADER)));
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_DEFAULT_USER_AGENT, headers.Get(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT))[0]);
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_DEFAULT_TEST_HEADER, headers.Get(TestResourceServer.Normalize(HEADER_NAME_TEST_HEADER))[0]);
        }

        [NUnit.Framework.Test]
        public virtual void UserAgentTest() {
            IDictionary<String, IList<String>> capturedHeaders = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) => {
                foreach (var header in r.GetHeaders())
                {
                    capturedHeaders[header.Key] = header.Value;
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            IDictionary<String, String> headers = JavaCollectionsUtil.SingletonMap(HEADER_NAME_USER_AGENT, HEADER_VALUE_TEST_USER_AGENT
                );
            resourceRetriever.SetRequestHeaders(headers);
            try {
                resourceRetriever.GetInputStreamByUrl(url);
            }
            catch (Exception) {
                // exception is expected here, but we do not care
            }
            // exception is expected here, but we do not care
            NUnit.Framework.Assert.IsTrue(headers.ContainsKey(HEADER_NAME_USER_AGENT));
            NUnit.Framework.Assert.AreEqual(HEADER_VALUE_TEST_USER_AGENT, capturedHeaders.Get(TestResourceServer.Normalize(HEADER_NAME_USER_AGENT))[
                0]);
        }

        // Android-Conversion-Skip-Block-End (DEVSIX-6459 Some different random connect exceptions on Android)
        private class FilteredResourceRetriever : DefaultResourceRetriever {
            private Func<Uri, bool> filter;

            public FilteredResourceRetriever(Func<Uri, bool> value)
            {
                this.filter = value;
            }

            protected internal override bool UrlFilter(Uri url) {
                return filter(url);
            }
            // Filter all resources
        }
      
    }
}
