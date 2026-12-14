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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Resolver.Resource;
using iText.Test;

namespace iText.IO.Util
{
    // Android-Conversion-Skip-Line (TestResourceServer is not supported on Android)
    // Android-Conversion-Skip-Line (Security provider is required for working getFinalConnection through SSL on Android)
    // Android-Conversion-Replace import java.security.Security;
    // Android-Conversion-Replace import org.bouncycastle.jce.provider.BouncyCastleProvider;
    [NUnit.Framework.Category("UnitTest")]
    public class UrlUtilTest : ExtendedITextTest
    {
        private static readonly String destinationFolder = NUnit.Framework.TestContext.CurrentContext.TestDirectory
             + "/test/itext/io/UrlUtilTest/";

        private TestResourceServer server = null;

        // Android-Conversion-Skip-Line (TestResourceServer is not supported on Android)
        [NUnit.Framework.OneTimeSetUp]
        public static void BeforeClass()
        {
            // Android-Conversion-Skip-Line (Security provider is required for working getFinalConnection through SSL on Android)
            // Android-Conversion-Replace Security.addProvider(new BouncyCastleProvider());
            CreateDestinationFolder(destinationFolder);
        }

        // Android-Conversion-Skip-Block-Start (DEVSIX-6459 Some different random connect exceptions on Android)
        [NUnit.Framework.TearDown]
        public virtual void AfterEach()
        {
            if (server != null)
            {
                server.StopServer();
            }
        }

        // Android-Conversion-Skip-Block-Start (DEVSIX-6459 Some different random connect exceptions on Android)
        [NUnit.Framework.Test]
        public virtual void ToURLBasicTest()
        {
            Uri url = UrlUtil.ToURL("c:\\temp\\file.txt");
            NUnit.Framework.Assert.IsNotNull(url);
            AssertRegexMatch("file:/.*?c:.+?temp.+?file.txt", url.ToString());
        }

        [NUnit.Framework.Test]
        public virtual void ToURLInvalidUrlTest()
        {
            Uri url = UrlUtil.ToURL("\\temp\\file 1.txt");
            NUnit.Framework.Assert.IsNotNull(url);
            AssertRegexMatch("file:/.*?temp.+?file.+.txt", url.ToString());
        }

        [NUnit.Framework.Test]
        public virtual void ToNormalizedURITest()
        {
            Uri url = UrlUtil.ToNormalizedURI("c:\\temp\\file 1.txt");
            NUnit.Framework.Assert.IsNotNull(url);
            AssertRegexMatch("file:/.*?c:.+?temp.+?file.+.txt", url.ToString());
        }

        
        [NUnit.Framework.Test]
        public virtual void GetNormalizedFileUriStringTest()
        {
            String fileUriString = UrlUtil.GetNormalizedFileUriString("c:\\temp\\file 1.txt");
            NUnit.Framework.Assert.IsNotNull(fileUriString);
            AssertRegexMatch("file:/.*?c:.+?temp.+?file.+.txt", fileUriString);
        }

        // Tests, that getFinalConnection will be redirected some times for other urls, and initialUrl will be different
        // from final url.
        [NUnit.Framework.Test]
        public virtual void GetFinalConnectionWhileRedirectingTest()
        {
            Uri initialUrl = new Uri("http://itextpdf.com");
            Uri expectedURL = new Uri("https://itextpdf.com/");
            Stream finalConnection = null;
            try
            {
                RequestSettings settings = new RequestSettings();
                finalConnection = UrlUtil.Get(initialUrl, settings);
                NUnit.Framework.Assert.IsNotNull(finalConnection);
            }
            finally
            {
                finalConnection.Close();
            }
        }

        // This test checks that when we pass invalid url and trying get stream related to final redirected url,exception
        // would be thrown.
        [NUnit.Framework.Test]
        public virtual void GetThrowExceptionTest() {
            Uri invalidUrl = new Uri("http://itextpdf");
            
            NUnit.Framework.Assert.That(() => {
                    UrlUtil.Get(invalidUrl);
                }, NUnit.Framework.Throws.InstanceOf<WebException>());
        }

        [NUnit.Framework.Test]
        public virtual void GetSSLTest()
        {
            Uri initialUrl = new Uri("https://itextpdf.com");
            Stream streamOfFinalConnectionOfInvalidUrl = UrlUtil.Get(initialUrl, new RequestSettings()
                .WithSslContext((object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true));
            NUnit.Framework.Assert.IsNotNull(streamOfFinalConnectionOfInvalidUrl);
        }

        [NUnit.Framework.Test]
        public virtual void NullBaseUriTest()
        {
            String expected = "";
            FileInfo tempFile = null;
            NUnit.Framework.Assert.AreEqual(expected, FileUtil.GetParentDirectoryUri(tempFile));
        }

        [NUnit.Framework.Test]
        public void OpenStreamTest()
        {
            String projectFolder = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
                .CurrentContext.TestDirectory);
            string resPath = projectFolder + "/resources/itext/io/util/textFile.dat";
            Stream openStream = UrlUtil.Get(new Uri(resPath));
        }

        [NUnit.Framework.Test]
        public virtual void GetFromFileUriTest()
        {
            String resPath = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext.CurrentContext.
                TestDirectory) + "/resources/itext/io/util/textFile.dat";
            Stream openStream = UrlUtil.Get(UrlUtil.ToNormalizedURI(new FileInfo(resPath)));
            String actual = iText.Commons.Utils.JavaUtil.GetStringForBytes(StreamUtil.InputStreamToArray(openStream),
                System.Text.Encoding.UTF8);
            NUnit.Framework.Assert.AreEqual("Hello world from text file!", actual);
        }

        // Android-Conversion-Skip-Block-Start (DEVSIX-6459 Some different random connect exceptions on Android)
        // This test checks that when we pass valid url and trying get stream related to final redirected url, it would
        // not be null.
        [NUnit.Framework.Test]
        public virtual void GetTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri initialUrl = new Uri(server.GetBaseUrl().ToString() + "test.html");
            Stream streamOfFinalConnectionOfInvalidUrl = UrlUtil.Get(initialUrl);
            NUnit.Framework.Assert.IsNotNull(streamOfFinalConnectionOfInvalidUrl);
        }

        [NUnit.Framework.Test]
        public virtual void GetWithTimeoutsTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri initialUrl = new Uri(server.GetBaseUrl().ToString() + "test.html");
            RequestSettings settings = new RequestSettings().WithConnectTimeout(5000).WithReadTimeout(5000);
            Stream streamOfFinalConnectionOfInvalidUrl = UrlUtil.Get(initialUrl, settings);
            NUnit.Framework.Assert.IsNotNull(streamOfFinalConnectionOfInvalidUrl);
        }

        [NUnit.Framework.Test]
        public virtual void GetBaseUriTest()
        {
            String absolutePathRoot = Path.GetFullPath(".");
            
            String expected = "file://.+" + absolutePathRoot.Split(Path.DirectorySeparatorChar).Last() + "/";
            // Android-Conversion-Replace String expected = absolutePathRoot + destinationFolder.substring(1);
            FileInfo tempFile = FileUtil.CreateTempFile(destinationFolder);
            string result = FileUtil.GetParentDirectoryUri(tempFile);
            NUnit.Framework.Assert.IsTrue(Regex.IsMatch(result, expected), result);
        }

        [NUnit.Framework.Test]
        public virtual void openStreamConnectTimeoutTest()
        {
            server = new TestResourceServer((cs, r) =>
            {
                //nothing to return here, just sleep to simulate a read timeout
                Thread.Sleep(1000);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithConnectTimeout(500).WithReadTimeout(10);
            Exception e_1 = NUnit.Framework.Assert.Catch(typeof(WebException), () => UrlUtil.Get(url, settings
                ));            
        }

        [NUnit.Framework.Test]
        public virtual void GetHttpWithSllContextTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings()
                .WithSslContext((object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true);
            NUnit.Framework.Assert.IsNotNull(UrlUtil.Get(url, settings));
        }

        [NUnit.Framework.Test]
        public virtual void OpenStreamConnectTimeoutTest()
        {
            Uri url = new Uri("http://10.255.255.1/");
            RequestSettings settings = new RequestSettings().WithConnectTimeout(500);
#if NET5_0_OR_GREATER || NETFRAMEWORK
            Exception e = NUnit.Framework.Assert.Catch(typeof(WebException), () => UrlUtil.Get(url, settings));
#else
            Exception e = NUnit.Framework.Assert.Catch(typeof(OperationCanceledException), () => UrlUtil.Get(url, settings));            
#endif

        }

        [NUnit.Framework.Test]
        public virtual void GetWithContentTest()
        {
            List<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer((cs, r) =>
            {
                requests.Add(r);
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            byte[] payload = JavaUtil.IntegerToString(Convert.ToInt32(new Random().Next(123456))).GetBytes( System.Text.Encoding
                .UTF8);
            RequestSettings settings = new RequestSettings().WithRequestContent(payload);
            UrlUtil.Get(server.GetBaseUrl(), settings);
            NUnit.Framework.Assert.AreEqual(payload, requests[0].GetPayload());
        }

        [NUnit.Framework.Test]
        public virtual void GetWithEmptyContentTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer((cs, r) =>
            {
                requests.Add(r);
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            byte[] payload = new byte[0];
            RequestSettings settings = new RequestSettings().WithRequestContent(payload);
            UrlUtil.Get(server.GetBaseUrl(), settings);
            NUnit.Framework.Assert.AreEqual(payload, requests[0].GetPayload());
        }

        [NUnit.Framework.Test]
        public virtual void GetWithNon200ResponseTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(418, " Request did not meet expections"
                , "Content-Type", "text/html; charset=UTF-8"));
            server.Start();
            byte[] payload = new byte[0];
            RequestSettings settings = new RequestSettings().WithRequestContent(payload);
            Exception ex = NUnit.Framework.Assert.Catch(typeof(WebException),
                () => UrlUtil.Get(server.GetBaseUrl(), settings));
            NUnit.Framework.Assert.IsTrue(ex.Message.Contains("418"));
        }

        [NUnit.Framework.Test]
        public virtual void GetWithEmptyContentAndHeadersTest()
        {
            IDictionary<String, IList<String>> capturedHeaders = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) =>
            {
                foreach (var header in r.GetHeaders())
                {
                    capturedHeaders.Put(header.Key, header.Value);
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            byte[] payload = new byte[0];
            Dictionary<String, String> headers = new Dictionary<String, String>();
            headers.Add("Testheader", "TestValue");
            headers.Add("Testheader2", "TestValue2");
            RequestSettings settings = new RequestSettings().WithRequestContent(payload).WithRequestHeaders(headers);
            UrlUtil.Get(server.GetBaseUrl(), settings);
            NUnit.Framework.Assert.IsTrue(capturedHeaders.ContainsKey(TestResourceServer.Normalize(headers.Keys.First())));
            NUnit.Framework.Assert.AreEqual(headers.Get(headers.Keys.First()), capturedHeaders.Get(TestResourceServer.Normalize(headers.Keys
                .First()))[0]);
        }

        [NUnit.Framework.Test]
        public virtual void GetWithNullHeadersTest()
        {
            IDictionary<String, IList<String>> capturedHeaders = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) =>
            {
                foreach (var header in r.GetHeaders())
                {
                    capturedHeaders.Put(header.Key, header.Value);
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            RequestSettings settings = new RequestSettings().WithRequestHeaders(null);
            UrlUtil.Get(server.GetBaseUrl(), settings);
            NUnit.Framework.Assert.IsTrue(capturedHeaders.Count > 0);            
        }

        public virtual void RedirectingFilterGetTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", "/redirected4.xhtml"
                , "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithUrlFilter((u) => !u.PathAndQuery.EndsWith("xhtml"));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url, settings));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT, ex.Message
                , new Uri(url, "/redirected4.xhtml").ToString());
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingDefaultRedirectFilterFailureTest()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", 
                    "Location" , "/redirected1.html", 
                    "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateCustomResponseHandler (301, "redirected 2", 
                    "Location", "/redirected2.html", 
                    "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateCustomResponseHandler(301, "redirected 3", 
                    "Location", "/redirected3.html", 
                    "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", 
                    "Location", "file:///redirected4.xhtml", 
                    "Content-Type", "text/html; charset=UTF-8"),
                TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings();
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url, settings));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.PROTOCOL_CHANGE_NOT_ALLOWED_REDIRECTION, ex.Message
                , "http", "file");
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingDefaultRedirectFilterSuccessTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", "https://itextpdf.com/"
                , "Content-Type", "text/html; charset=UTF-8"));
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings();
            NUnit.Framework.Assert.IsNotNull(UrlUtil.Get(url, settings));
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingCustomRedirectFilterSuccessTest()
        {
            String resPath = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext.CurrentContext.
                TestDirectory) + "/resources/itext/io/util/textFile.dat";
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", UrlUtil.ToNormalizedURI(resPath).ToString(), "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateSimpleResponseHandler
                ());
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithRedirectFilter((o, n) => true, (o, n) => "");
            NUnit.Framework.Assert.AreEqual("Hello world from text file!", iText.Commons.Utils.JavaUtil.GetStringForBytes
                (StreamUtil.InputStreamToArray(UrlUtil.Get(url, settings)), System.Text.Encoding.UTF8));
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingCustomRedirectFilterFailureTest()
        {
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateCustomResponseHandler
                (301, "redirected 2", "Location", "/redirected2.html", "Content-Type", "text/html; charset=UTF-8"), TestResourceServer
                .CreateCustomResponseHandler(301, "redirected 3", "Location", "/redirected3.html", "Content-Type", "text/html; charset=UTF-8"
                ), TestResourceServer.CreateCustomResponseHandler(301, "redirected 4", "Location", "/redirected4.xhtml"
                , "Content-Type", "text/html; charset=UTF-8"), TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithRedirectFilter((o, n) => n.PathAndQuery.EndsWith(".html"
                ), (o, n) => "Not a html file");
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url, settings));
            NUnit.Framework.Assert.AreEqual("Not a html file", ex.Message);
        }

        [NUnit.Framework.Test]
        public virtual void Redirecting301MethodChangeTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), (e, r) =>
                {
                    requests.Add(r);
                    TestResourceServer.CreateSimpleResponseHandler()(e, r);
                }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithRequestContent("Test payload".GetBytes(System.Text.Encoding
                .UTF8));
            UrlUtil.Get(url, settings);
            NUnit.Framework.Assert.AreEqual(0, requests[0].GetPayload().Length);
            NUnit.Framework.Assert.AreEqual("GET", requests[0].GetMethod());
            NUnit.Framework.Assert.IsFalse(requests[0].GetHeaders().ContainsKey("Content-Length"));
        }

        [NUnit.Framework.Test]
        public virtual void Redirecting302MethodChangeTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(302, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), (e, r) =>
                {
                    requests.Add(r);
                    TestResourceServer.CreateSimpleResponseHandler()(e, r);
                }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithRequestContent("Test payload".GetBytes(System.Text.Encoding
                .UTF8));
            UrlUtil.Get(url, settings);
            NUnit.Framework.Assert.AreEqual(0, requests[0].GetPayload().Length);
            NUnit.Framework.Assert.AreEqual("GET", requests[0].GetMethod());
            NUnit.Framework.Assert.IsFalse(requests[0].GetHeaders().ContainsKey("Content-Length"));
        }

        [NUnit.Framework.Test]
        public virtual void Redirecting307MethodAndHeadersStayTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(307, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), (e, r) =>
                {
                    requests.Add(r);
                    TestResourceServer.CreateSimpleResponseHandler()(e, r);
                }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings()
                .WithRequestContent("Test payload".GetBytes(System.Text.Encoding.UTF8))
                .WithRequestHeader("TestHeader", "TestValue")
                .WithRequestHeader("Cookie", "TestCookie=123;")
                .WithRequestHeader("Cookie2", "TestCookie=456;")
                .WithRequestHeader("Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Proxy-Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Referer", "https://itextpdf.com/")
                // origin is stripped by UtlHttpConnection
                //.withRequestHeader("Origin", "https://itextpdf.com")
                .WithRequestHeader("WWW-Authenticate", "Basic realm=\"Access to the staging site\"")
                .WithRequestHeader("Content-Encoding", "gzip")
                .WithRequestHeader("Content-Language", "en-US")
                .WithRequestHeader("Content-Location", "/redirected1.html")
                .WithRequestHeader("Content-Type", "text/html; charset=UTF-8");
            UrlUtil.Get(url, settings);
            NUnit.Framework.Assert.AreEqual("POST", requests[0].GetMethod());
            NUnit.Framework.Assert.AreEqual(settings.GetRequestContent(), requests[0].GetPayload());
            foreach (String key in settings.GetRequestHeaders().Keys)
            {
                String serverKey = TestResourceServer.Normalize(key);
                NUnit.Framework.Assert.IsTrue(requests[0].GetHeaders().ContainsKey(serverKey), "Header " + key + " is missing in the redirected request"
                    );
                NUnit.Framework.Assert.AreEqual(settings.GetRequestHeaders()[key], requests[0].GetHeaders()[serverKey]
                    [0], "Header " + key + " value is not preserved in the redirected request: " + settings.GetRequestHeaders
                    ()[key] + " != " + requests[0].GetHeaders()[serverKey][0]);
            }
        }

        [NUnit.Framework.Test]
        public virtual void Redirecting308MethodAndHeadersStayTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(308, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), (e, r) =>
                {
                    requests.Add(r);
                    TestResourceServer.CreateSimpleResponseHandler()(e, r);
                }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings()
                .WithRequestContent("Test payload".GetBytes(System.Text.Encoding
                .UTF8))
                .WithRequestHeader("TestHeader", "TestValue")
                .WithRequestHeader("Cookie", "TestCookie=123;")
                .WithRequestHeader("Cookie2", "TestCookie=456;")
                .WithRequestHeader("Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Proxy-Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Referer", "https://itextpdf.com/")
                //origin is stripped by UtlHttpConnection
                //.withRequestHeader("Origin", "https://itextpdf.com")                        
                .WithRequestHeader("WWW-Authenticate", "Basic realm=\"Access to the staging site\"")
                .WithRequestHeader("Content-Encoding", "gzip")
                .WithRequestHeader("Content-Language", "en-US")
                .WithRequestHeader("Content-Location", "/redirected1.html")
                .WithRequestHeader("Content-Type", "text/html; charset=UTF-8");
            UrlUtil.Get(url, settings);
            NUnit.Framework.Assert.AreEqual("POST", requests[0].GetMethod());
            NUnit.Framework.Assert.AreEqual(settings.GetRequestContent(), requests[0].GetPayload());
            foreach (String key in settings.GetRequestHeaders().Keys)
            {
                String serverKey = TestResourceServer.Normalize(key);
                NUnit.Framework.Assert.IsTrue(requests[0].GetHeaders().ContainsKey(serverKey), "Header " + key + " is missing in the redirected request"
                    );
                NUnit.Framework.Assert.AreEqual(settings.GetRequestHeaders()[key], requests[0].GetHeaders()[serverKey][0], "Header " + key + " value is not preserved in the redirected request: " + settings.GetRequestHeaders()[key] + " != " + requests[0].GetHeaders()[serverKey][0]);
            }
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingSameServerKeepsHeadersTest()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer(TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", "Location"
                , "/redirected1.html", "Content-Type", "text/html; charset=UTF-8"), (e, r) =>
                {
                    requests.Add(r);
                    TestResourceServer.CreateSimpleResponseHandler()(e, r);
                }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings()
                .WithRequestHeader("TestHeader", "TestValue")
                .WithRequestHeader("Cookie", "TestCookie=123;")
                .WithRequestHeader("Cookie2", "TestCookie=456;")
                .WithRequestHeader("Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Proxy-Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Referer", "https://itextpdf.com/")
                // origin is stripped by UtlHttpConnection
                //.withRequestHeader("Origin", "https://itextpdf.com")
                .WithRequestHeader("WWW-Authenticate", "Basic realm=\"Access to the staging site\"");
            UrlUtil.Get(url, new RequestSettings(settings));
            foreach (String key in settings.GetRequestHeaders().Keys)
            {
                String serverKey = TestResourceServer.Normalize(key);
                NUnit.Framework.Assert.IsTrue(requests[0].GetHeaders().ContainsKey(serverKey), "Header " + key + " is missing in the redirected request"
                    );
                NUnit.Framework.Assert.AreEqual(settings.GetRequestHeaders()[key], requests[0].GetHeaders()[serverKey][0], "Header " + key + " value is not preserved in the redirected request: " + settings.GetRequestHeaders()[key] + " != " + requests[0].GetHeaders()[serverKey][0]);
            }
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingOtherServerHeadersHandlingTest()
        {
            IList<String> headerToFilter = new List<String>();
            headerToFilter.Add("Authorization");
            headerToFilter.Add("Proxy-Authorization");
            headerToFilter.Add("Cookie");
            headerToFilter.Add("Cookie2");
            headerToFilter.Add("WWW-Authenticate");
            headerToFilter.Add("Referer");
            RequestSettings settings = new RequestSettings()
                .WithRequestHeader("TestHeader", "TestValue")
                .WithRequestHeader("Cookie", "TestCookie=123;")
                .WithRequestHeader("Cookie2", "TestCookie=456;")
                .WithRequestHeader("Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Proxy-Authorization", "Basic QWxhZGRpbj")
                .WithRequestHeader("Referer", "https://itextpdf.com")
                // origin is stripped by UtlHttpConnection
                //.withRequestHeader("Origin", "https://itextpdf.com")
                .WithRequestHeader("WWW-Authenticate", "Basic realm=\"Access to the staging site\"");
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            TestResourceServer otherServer = new TestResourceServer((e, r) =>
            {
                requests.Add(r);
                TestResourceServer.CreateSimpleResponseHandler()(e, r);
            }
            );
            try
            {
                otherServer.Start();
                server = new TestResourceServer(
                    TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", 
                    "Location" , otherServer.GetBaseUrl() + "redirected1.html", 
                    "Content-Type", "text/html; charset=UTF-8"));
                server.Start();                
                Uri url = server.GetBaseUrl();
                UrlUtil.Get(url, settings);
            }
            finally
            {
                otherServer.StopServer();
            }
            foreach (String key in settings.GetRequestHeaders().Keys)
            {
                if (headerToFilter.Contains(key))
                {
                    NUnit.Framework.Assert.IsFalse(requests[0].GetHeaders().ContainsKey(TestResourceServer.Normalize(key)), "Header "
                         + key + " should not be present in the redirected request");
                    continue;
                }
                String serverKey = TestResourceServer.Normalize(key);
                NUnit.Framework.Assert.IsTrue(requests[0].GetHeaders().ContainsKey(serverKey), "Header " + key + " is missing in the redirected request"
                    );
                NUnit.Framework.Assert.AreEqual(settings.GetRequestHeaders()[key], 
                    requests[0].GetHeaders()[serverKey][0], "Header " + key +
                    " value is not preserved in the redirected request: " + settings.GetRequestHeaders()[key] + " != " + requests[0].GetHeaders()[serverKey][0]);
            }
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingLimitTest()
        {
            // infinite redirecting loop
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(301, "redirect", 
                "Location" , "/redirected.html", 
                "Content-Type", "text/html; charset=UTF-8"));
            server.Start();
            Uri url = server.GetBaseUrl();
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url, new RequestSettings().WithRedirectIterationLimit(3)));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.REDIRECT_ITERATION_LIMIT_REACHED, ex.Message, 3, url
                .ToString());
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingInvalidDestinationTest()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(301, "redirect", 
                "Location" , "//http:tst:tst/test", 
                "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            NUnit.Framework.Assert.Catch(typeof(UriFormatException), () => UrlUtil.Get(url));
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingEmptyDestinationTest()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(301, "redirect", 
                "Location" , "", 
                "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.MISSING_REDIRECT_LOCATION, ex.Message, url.ToString
                ());
        }

        [NUnit.Framework.Test]
        public virtual void RedirectingMissingDestinationTest()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(301, "redirect", 
                    "Content-Type", "text/html; charset=UTF-8"), 
                TestResourceServer.CreateSimpleResponseHandler());
            server.Start();
            Uri url = server.GetBaseUrl();
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(url));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.MISSING_REDIRECT_LOCATION, ex.Message, url.ToString
                ());
        }

        [NUnit.Framework.Test]
        public virtual void TestNon200Response()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateCustomResponseHandler(417, " Request did not meet expections", 
                "Content-Type", "text/html; charset=UTF-8"));
            server.Start();
            Uri url = server.GetBaseUrl();
            RequestSettings settings = new RequestSettings().WithUrlFilter((u) => !u.PathAndQuery.EndsWith("xhtml"));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(WebException),
                () => UrlUtil.Get(url, settings));
            NUnit.Framework.Assert.IsTrue(ex.Message.Contains("417"));
        }

        [NUnit.Framework.Test]
        public virtual void TestGetWithCustomHeaders()
        {
            IDictionary<String, IList<String>> capturedHeaders = new Dictionary<String, IList<String>>();
            server = new TestResourceServer((cs, r) =>
            {
                foreach (var header in r.GetHeaders())
                {
                    capturedHeaders[header.Key] = header.Value;
                }
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            IDictionary<String, String> headers = JavaCollectionsUtil.SingletonMap("If-modified-since", "Mon, 18 Jul 2016 02:36:04 GMT"
                );
            UrlUtil.Get(url, new RequestSettings().WithRequestHeaders(headers));
            NUnit.Framework.Assert.IsTrue(capturedHeaders.ContainsKey(TestResourceServer.Normalize(headers.Keys.First())));
            NUnit.Framework.Assert.AreEqual(headers.Get(headers.Keys.First()), capturedHeaders.Get(TestResourceServer.Normalize(headers.Keys.First()))[0]);
        }

        [NUnit.Framework.Test]
        public virtual void TestGetWithCustomPayload()
        {
            IList<TestResourceServer.Request> requests = new List<TestResourceServer.Request>();
            server = new TestResourceServer((cs, r) =>
            {
                requests.Add(r);
                TestResourceServer.CreateSimpleResponseHandler()(cs, r);
            }
            );
            server.Start();
            Uri url = server.GetBaseUrl();
            IDictionary<String, String> headers = JavaCollectionsUtil.SingletonMap("If-Modified-Since", "Mon, 18 Jul 2016 02:36:04 GMT"
                );
            byte[] payload = "lump of test data".GetBytes(System.Text.Encoding.UTF8);
            UrlUtil.Get(url, new RequestSettings().WithRequestContent(payload).WithRequestHeaders(headers).WithRequestContent
                (payload));
            NUnit.Framework.Assert.AreEqual(payload, requests[0].GetPayload());
        }

        [NUnit.Framework.Test]
        public virtual void TestGetWithCustomHeadersAndFilter()
        {
            server = new TestResourceServer(
                TestResourceServer.CreateSimpleResponseHandler(), 
                TestResourceServer.CreateCustomResponseHandler(301, "redirected 1", 
                "Location", "/redirected1.asp", 
                "Content-Type", "text/html; charset=UTF-8"));
            server.Start();
            RequestSettings settings = new RequestSettings().WithUrlFilter((u) => !u.PathAndQuery.EndsWith("asp"));
            NUnit.Framework.Assert.IsNotNull(UrlUtil.Get(server.GetBaseUrl(), settings));
            Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException),
                () => UrlUtil.Get(server.GetBaseUrl(), settings));
            AssertUtil.AssertLogMessage(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT, ex.Message
                , new Uri(server.GetBaseUrl(), "/redirected1.asp").ToString());
        }

        // Android-Conversion-Skip-Block-End (DEVSIX-6459 Some different random connect exceptions on Android)
        private void AssertRegexMatch(String regex, String @string)
        {
            Regex pattern = iText.Commons.Utils.StringUtil.RegexCompile(regex);
            NUnit.Framework.Assert.IsTrue(iText.Commons.Utils.Matcher.Match(pattern, @string).Matches(), "Expected string to match regex: "
                 + regex + ", but got: " + @string);
        }
    }
}
