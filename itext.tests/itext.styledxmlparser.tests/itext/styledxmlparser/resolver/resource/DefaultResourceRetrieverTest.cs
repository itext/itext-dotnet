/*
This file is part of the iText (R) project.
Copyright (c) 1998-2024 Apryse Group NV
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
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.Test;

namespace iText.StyledXmlParser.Resolver.Resource {
    [NUnit.Framework.Category("IntegrationTest")]
    internal class DefaultResourceRetrieverTest : ExtendedITextTest
    {
        [NUnit.Framework.Test]
        public virtual void RetrieveResourceConnectTimeoutTest()
        {
            bool exceptionThrown = false;
            Uri url = new Uri("http://10.255.255.1/");
            DefaultResourceRetriever resourceRetriever = new DefaultResourceRetriever();
            resourceRetriever.SetConnectTimeout(500);

            try {
                // We check 2 possible exceptions
                resourceRetriever.GetInputStreamByUrl(url);
            } catch(WebException e) {
                exceptionThrown = true;
                // Do not check exception message because it is localized
            } catch(OperationCanceledException e) {
                exceptionThrown = true;
                NUnit.Framework.Assert.AreEqual("the operation was canceled.", e.Message.ToLower());
            }

            NUnit.Framework.Assert.True(exceptionThrown);
        }

        [NUnit.Framework.Test]
        public virtual void RedirectToFilteredUrlTest() {
            using (RedirectingServer server = new RedirectingServer()) {
                Uri url = new Uri(server.GetBaseUrl() + "start.html");
                DefaultResourceRetriever resourceRetriever = new DefaultResourceRetrieverTest.FilteredResourceRetriever(
                    (u) => !u.AbsolutePath.EndsWith("blocked.html"));
                Exception ex = NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException), () => resourceRetriever
                    .GetInputStreamByUrl(url));
                NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                    , server.GetBaseUrl() + "blocked.html"), ex.Message);
                NUnit.Framework.Assert.Catch(typeof(iText.IO.Exceptions.IOException), () => resourceRetriever.GetByteArrayByUrl
                    (url));
            }
        }

        [NUnit.Framework.Test]
        public virtual void RedirectToAllowedUrlTest() {
            using (RedirectingServer server = new RedirectingServer()) {
                Uri url = new Uri(server.GetBaseUrl() + "start.html");
                DefaultResourceRetriever resourceRetriever = new DefaultResourceRetrieverTest.FilteredResourceRetriever((u
                    ) => true);
                byte[] bytes = resourceRetriever.GetByteArrayByUrl(url);
                NUnit.Framework.Assert.AreEqual("blocked", Encoding.UTF8.GetString(bytes));
            }
        }

        private class FilteredResourceRetriever : DefaultResourceRetriever {
            private readonly Predicate<Uri> filter;

            internal FilteredResourceRetriever(Predicate<Uri> filter) {
                this.filter = filter;
            }

            protected internal override bool UrlFilter(Uri url) {
                return filter(url);
            }
        }

        /// <summary>
        /// Local HTTP server, which redirects /start.html to /blocked.html and serves /blocked.html.
        /// </summary>
        private sealed class RedirectingServer : IDisposable {
            private readonly HttpListener listener = new HttpListener();
            private readonly String baseUrl;

            internal RedirectingServer() {
                TcpListener portFinder = new TcpListener(IPAddress.Loopback, 0);
                portFinder.Start();
                int port = ((IPEndPoint)portFinder.LocalEndpoint).Port;
                portFinder.Stop();
                baseUrl = "http://127.0.0.1:" + port + "/";
                listener.Prefixes.Add(baseUrl);
                listener.Start();
                Task.Run(() => Serve());
            }

            internal String GetBaseUrl() {
                return baseUrl;
            }

            private void Serve() {
                while (listener.IsListening) {
                    HttpListenerContext context;
                    try {
                        context = listener.GetContext();
                    } catch (Exception) {
                        return;
                    }
                    if (context.Request.Url.AbsolutePath.EndsWith("/start.html")) {
                        context.Response.StatusCode = 302;
                        context.Response.RedirectLocation = "/blocked.html";
                        context.Response.Close();
                    } else {
                        byte[] body = Encoding.UTF8.GetBytes("blocked");
                        context.Response.StatusCode = 200;
                        context.Response.ContentLength64 = body.Length;
                        context.Response.OutputStream.Write(body, 0, body.Length);
                        context.Response.Close();
                    }
                }
            }

            public void Dispose() {
                listener.Stop();
                listener.Close();
            }
        }
    }
}
