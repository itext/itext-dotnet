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
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Resolver.Resource;
using System.Net;
using System.Reflection;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace iText.IO.Util {
    /// <summary>This file is a helper class for internal usage only.</summary>
    /// <remarks>
    /// This file is a helper class for internal usage only.
    /// Be aware that its API and functionality may be changed in future.
    /// </remarks>
    public static class UrlUtil {
        private static readonly String[] UNSAFE_HEADERS_FOR_REDIRECT = new String[] { "authorization", "cookie", "cookie2"
            , "host", "proxy-authorization", "referer", "origin", "www-authenticate" };

        private static readonly String[] HEADERS_TO_REMOVE_FOR_REDIRECT_TO_GET = new String[] { "content-Encoding"
            , "content-Language", "content-Location", "content-Type" };

        private static readonly ICollection<int> REDIRECTION_STATUSSES = new ReadOnlyCollection<int>(JavaUtil.ArraysAsList(301
            , 302, 303, 307, 308));

        private const int DEFAULT_CONNECT_TIMEOUT = 300000;

        private const int DEFAULT_READ_TIMEOUT = 300000;

        private static readonly string[] RestrictedHeaders = new string[] {
            "Accept",
            "Connection",
            "Content-Length",
            "Content-Type",
            "Date",
            "Expect",
            "Host",
            "If-Modified-Since",
            "Keep-Alive",
            "Referer",
            "Transfer-Encoding",
            "User-Agent"
        };

        private static readonly ReadOnlyDictionary<string, PropertyInfo> HeaderProperties;

        static UrlUtil()
        {
            var tempHeaderProperties = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
            Type type = typeof(HttpWebRequest);
            foreach (string header in RestrictedHeaders)
            {
                string propertyName = header.Replace("-", "");
                PropertyInfo headerProperty = type.GetProperty(propertyName);
                tempHeaderProperties[header] = headerProperty;
            }
            HeaderProperties = new ReadOnlyDictionary<string, PropertyInfo>(tempHeaderProperties);
        }
 

        /// <summary>This method makes a valid URL from a given filename.</summary>
        /// <remarks>
        /// This method makes a valid URL from a given filename.
        /// <para />
        /// This method makes the conversion of this library from the JAVA 2 platform
        /// to a JDK1.1.x-version easier.
        /// </remarks>
        /// <param name="filename">a given filename</param>
        /// <returns>a valid URL</returns>
        public static Uri ToURL(String filename) {                 
            try {
                return new Uri(filename);
            } catch {
                return new Uri(Path.GetFullPath(filename));
            }
        }

      /// <summary>
        /// This method makes a normalized URI from a given filename. 
        /// </summary>
        /// <param name="filename">a given filename</param>
        /// <returns>a valid Uri</returns>
        public static Uri ToNormalizedURI(String filename) {
            return ToNormalizedURI(new FileInfo(filename));
        }

        /// <summary>
        /// This method makes a normalized URI from a given file. 
        /// </summary>
        /// <param name="file">a given file</param>
        /// <returns>a valid Uri</returns>
        public static Uri ToNormalizedURI(FileInfo file) {
            return new Uri(file.FullName);
        }
        
        /// <summary>Get the entire URI string which is properly encoded.</summary>
        /// <param name="uri">URI which convert to encoded string</param>
        /// <returns>URI string representation</returns>
        public static String ToAbsoluteURI(Uri uri) {
            return uri.AbsoluteUri;
        }
        
        /// <summary>
        /// This method gets uri string from a file.
        /// </summary>
        /// <param name="filename">a given filename</param>
        /// <returns>a uri string</returns>
        public static String GetFileUriString(String filename)
        {
            return new FileInfo(filename).FullName;
        }
        
        /// <summary>
        /// This method gets normalized uri string from a file.
        /// </summary>
        /// <param name="filename">a given filename</param>
        /// <returns>a normalized uri string</returns>
        public static String GetNormalizedFileUriString(String filename)
        {
            return "file://" + UrlUtil.ToNormalizedURI(filename).AbsolutePath;
        }

              

        /// <summary>Opens an input stream for the given URL.</summary>
        /// <param name="url">the URL to open</param>
        /// <returns>an input stream of connection related to the last redirected url</returns>
        [System.ObsoleteAttribute(@"in favour of Get(System.Uri)")]
        public static Stream OpenStream(Uri url) {
            return Get(url);
        }

        /// <summary>
        /// Gets the input stream of connection related to last redirected url. You should manually close input stream after
        /// calling this method to not hold any open resources.
        /// </summary>
        /// <param name="url">an initial URL</param>
        /// <returns>an input stream of connection related to the last redirected url</returns>
        [System.ObsoleteAttribute(@"in favour of Get(System.Uri, iText.IO.Resolver.Resource.RequestSettings)")]
        public static Stream GetInputStreamOfFinalConnection(Uri url) {
            return Get(url, new RequestSettings().WithConnectTimeout(DEFAULT_CONNECT_TIMEOUT).WithReadTimeout(DEFAULT_READ_TIMEOUT
                ));
        }

        /// <summary>
        /// Gets the input stream of connection related to last redirected url. You should manually close input stream after
        /// calling this method to not hold any open resources.
        /// </summary>
        /// <param name="url">an initial URL.</param>
        /// 
        /// <returns>an input stream of connection related to the last redirected url.</returns>
        public static Stream Get(Uri url)
        {
            return Get(url, new RequestSettings());
        }


        /// <summary>
        /// Gets the input stream of connection related to last redirected url. You should manually close input stream after
        /// calling this method to not hold any open resources.
        /// </summary>
        /// <param name="url">an initial URL.</param>
        /// 
        /// <returns>an input stream of connection related to the last redirected url.</returns>
        public static Stream Get(Uri url, RequestSettings settings)
        {
            return new LimitedInputStream(GetInputStream(url, settings), settings.GetResourceSizeByteLimit());
        }

        //\cond DO_NOT_DOCUMENT
        /// <summary>Gets the connection related to the last redirected url.</summary>
        /// <remarks>
        /// Gets the connection related to the last redirected url. You should close connection manually after calling
        /// this method, to not hold any open resources.
        /// </remarks>
        /// <param name="initialUrl">an initial URL</param>
        /// <param name="settings">
        /// the
        /// <see cref="RequestSettings"/>
        /// to use
        /// </param>
        /// <returns>connection related to the last redirected url</returns>
        internal static Stream GetInputStream(Uri initialUrl, RequestSettings settings) {
            RequestSettings updatedSettings = new RequestSettings(settings);
            Uri nextUrl = initialUrl;
            int redirectionCount = 0;
            while (nextUrl != null) {
                if (!updatedSettings.GetUrlFilter()(nextUrl)) {
                    String urlToLog = nextUrl.GetLeftPart(UriPartial.Path);
                    throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.RESOURCE_WITH_GIVEN_URL_WAS_FILTERED_OUT
                        ).SetMessageParams(urlToLog);
                }
                if (nextUrl.IsFile)
                {
                    return new FileStream(nextUrl.LocalPath, FileMode.Open, FileAccess.Read);
                }

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(nextUrl);
                try
                {
                    HttpWebResponse response = null;
                    ApplySettingsToConnection(updatedSettings, req);
                    try
                    {
                        response = (HttpWebResponse)req.GetResponse();
                    }
                    catch (WebException e)
                    {
                        response = (HttpWebResponse)e.Response;
                        if (response == null || !REDIRECTION_STATUSSES.Contains((int)response.StatusCode))
                        {
                            throw;
                        }                        
                    }


                        int responseCode = (int)response.StatusCode;
                        if (REDIRECTION_STATUSSES.Contains(responseCode))
                        {
                            String location = response.GetResponseHeader("Location");
                            if (location == null || String.IsNullOrEmpty(location))
                            {
                                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.MISSING_REDIRECT_LOCATION).SetMessageParams
                                    (nextUrl.GetLeftPart(UriPartial.Path));
                            }
                            Uri previous = nextUrl;
                            redirectionCount++;
                            nextUrl = new Uri(nextUrl, location);
                            response.Close();
                            if (redirectionCount > updatedSettings.GetMaxRedirects())
                            {
                                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.REDIRECT_ITERATION_LIMIT_REACHED).SetMessageParams
                                    (updatedSettings.GetMaxRedirects(), initialUrl.GetLeftPart(UriPartial.Path));
                            }
                            if (!updatedSettings.GetRedirectFilter()(previous, nextUrl))
                            {
                                throw new iText.IO.Exceptions.IOException(updatedSettings.GetRedirectMessageFunction()(previous, nextUrl));
                            }
                            HandleSettingsForRedirection(updatedSettings, previous, nextUrl, responseCode);
                        }
                        else
                        {
                            if (responseCode / 100 != 2)
                            {
                                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.INVALID_HTTP_RESPONSE).SetMessageParams
                                    (responseCode);
                            }
                            nextUrl = null;
                            return response.GetResponseStream();
                        }
                    
                }
                catch (Exception e) 
                {
                    req.Abort();
                    throw;
                }
            }
            return null;
        }
//\endcond

        private static bool IsSameSite(Uri previous, Uri nextUrl) {
            // Get hosts - if either is null, they're not the same site
            String previousHost = previous.Host;
            String nextHost = nextUrl.Host;
            if (previousHost == null || nextHost == null || !previousHost.Equals(nextHost)) {
                return false;
            }
            // Get effective ports (handling -1 for default ports)
            int previousPort = previous.Port;
            int nextPort = nextUrl.Port;
            // Normalize default ports based on protocol
            if (previousPort == -1) {
                previousPort = previous.Scheme.EqualsIgnoreCase("https") ? 443 : 80;
            }
            if (nextPort == -1) {
                nextPort = previous.Scheme.EqualsIgnoreCase("https") ? 443 : 80;
            }
            // Ports must match and protocols must match for same site
            return (previousPort == nextPort && previous.Scheme.EqualsIgnoreCase(nextUrl.Scheme));
        }

        private static void HandleSettingsForRedirection(RequestSettings settings, Uri previous, Uri nextUrl,
           int httpStatusCode)
        {
            if (httpStatusCode < 307)
            {
                settings.WithRequestContent(null);
                RemoveHeaders(settings, HEADERS_TO_REMOVE_FOR_REDIRECT_TO_GET);
            }
            if (IsSameSite(previous, nextUrl))
            {
                return;
            }
            RemoveHeaders(settings, UNSAFE_HEADERS_FOR_REDIRECT);
        }

        private static void RemoveHeaders(RequestSettings settings, String[] headersToRemoveForRedirectToGet)
        {
            List<String> toRemove = new List<String>();
            foreach (String header in settings.GetRequestHeaders().Keys)
            {
                foreach (String headerToRemove in headersToRemoveForRedirectToGet)
                {
                    if (header.Equals(headerToRemove, StringComparison.OrdinalIgnoreCase))
                    {
                        toRemove.Add(header);
                    }
                }
            }
            foreach (String header in toRemove)
            {
                settings.GetRequestHeaders().Remove(header);
            }
        }


        private static void ApplySettingsToConnection(RequestSettings settings, HttpWebRequest req) {
            foreach (KeyValuePair<String, String> header in settings.GetRequestHeaders()) {
                SetRawHeader(req, header.Key, header.Value);
            }
            req.Timeout = settings.GetConnectTimeout();
            req.ReadWriteTimeout = settings.GetReadTimeout();
            req.AllowAutoRedirect = false;
            if (settings.GetSslContext() != null) {
                    req.ServerCertificateValidationCallback = settings.GetSslContext();
            }
            if (settings.GetRequestContent() != null && settings.GetRequestContent().Length > 0) {
                req.Method = "POST";
                req.ContentLength = settings.GetRequestContent().Length;
                using (Stream outp = req.GetRequestStream())
                {
                    outp.Write(settings.GetRequestContent(), 0, settings.GetRequestContent().Length);
                    outp.Flush();
                    outp.Close();
                }                
            }
        }

        
        private static void SetRawHeader(HttpWebRequest request, string name, string value)
        {
            if (HeaderProperties.ContainsKey(name))
            {
                PropertyInfo property = HeaderProperties[name];
                if (property.PropertyType == typeof(DateTime)) {
                    property.SetValue(request, DateTime.Parse(value), null);
                } else if (property.PropertyType == typeof(bool)) {
                    property.SetValue(request, Boolean.Parse(value), null);
                } else if (property.PropertyType == typeof(long)) {
                    property.SetValue(request, Int64.Parse(value), null);
                } else {
                    property.SetValue(request, value, null);
                }
            }
            else
            {
                request.Headers[name] = value;
            }
        }
    }
}
