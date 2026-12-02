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
using System.Net.Security;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;

namespace iText.IO.Resolver.Resource {
    /// <summary>
    /// This class is used to configure the request settings
    /// used by the
    /// <see cref="DefaultResourceRetriever"/>
    /// class.
    /// </summary>
    public class RequestSettings {
        // 30 seconds for getting a connection to the server
        private int connectTimeout = 30_000;

        // 1 minute for reading data from the server
        private int readTimeout = 30_000;

        private RemoteCertificateValidationCallback sslContext = null;

        private IDictionary<String, String> requestHeaders = new Dictionary<String, String>();

        private Predicate<Uri> urlFilter = (url) => true;

        private byte[] requestContent;

        // 20 is the default limit of UrlHttpConnection
        private int maxRedirects = 20;

        private long resourceSizeByteLimit = long.MaxValue;

        // The default redirect filter allows redirects from http to https, but not between other protocols.
        private BiPredicate<Uri, Uri> redirectFilter = (o, n) => o.Scheme.EqualsIgnoreCase(n.Scheme) || ("http".EqualsIgnoreCase
            (o.Scheme) && "https".EqualsIgnoreCase(n.Scheme));

        private Func<Uri, Uri, String> redirectMessageFunction = (o, n) => MessageFormatUtil.Format(IoExceptionMessageConstant
            .PROTOCOL_CHANGE_NOT_ALLOWED_REDIRECTION, o.Scheme, n.Scheme);

        /// <summary>
        /// Creates a new
        /// <see cref="RequestSettings"/>
        /// instance.
        /// </summary>
        public RequestSettings() {
        }

        /// <summary>
        /// Creates a new
        /// <see cref="RequestSettings"/>
        /// instance copying all settings from another instance.
        /// </summary>
        /// <param name="settings">
        /// the
        /// <see cref="RequestSettings"/>
        /// instance to copy
        /// </param>
        public RequestSettings(iText.IO.Resolver.Resource.RequestSettings settings) {
            this.connectTimeout = settings.connectTimeout;
            this.readTimeout = settings.readTimeout;
            this.sslContext = settings.sslContext;
            this.requestHeaders = new Dictionary<String, String>(settings.requestHeaders);
            this.urlFilter = settings.urlFilter;
            if (settings.requestContent != null) {
                this.requestContent = JavaUtil.ArraysCopyOf(settings.requestContent, settings.requestContent.Length);
            }
            else {
                this.requestContent = null;
            }
            this.maxRedirects = settings.maxRedirects;
            this.redirectFilter = settings.redirectFilter;
            this.redirectMessageFunction = settings.redirectMessageFunction;
            this.resourceSizeByteLimit = settings.resourceSizeByteLimit;
        }

        /// <summary>Gets the connect timeout.</summary>
        /// <returns>the connect timeout in milliseconds</returns>
        public virtual int GetConnectTimeout() {
            return connectTimeout;
        }

        /// <summary>Sets the connect timeout.</summary>
        /// <remarks>Sets the connect timeout. A value of 0 = no timeout.</remarks>
        /// <param name="connectTimeout">the connect timeout in milliseconds</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithConnectTimeout(int connectTimeout) {
            if (connectTimeout < 0) {
                throw new ArgumentException(IoExceptionMessageConstant.CONNECT_TIMEOUT_MUST_BE_GREATER_THAN_OR_EQUAL_TO_0);
            }
            this.connectTimeout = connectTimeout;
            return this;
        }

        /// <summary>Gets the readTimeout.</summary>
        /// <returns>the read timeout in milliseconds</returns>
        public virtual int GetReadTimeout() {
            return readTimeout;
        }

        /// <summary>Sets the readTimeout.</summary>
        /// <remarks>Sets the readTimeout. A value of 0 = no timeout.</remarks>
        /// <param name="readTimeout">the read timeout in milliseconds</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithReadTimeout(int readTimeout) {
            if (readTimeout < 0) {
                throw new ArgumentException(IoExceptionMessageConstant.READ_TIMEOUT_MUST_BE_GREATER_THAN_OR_EQUAL_TO_0);
            }
            this.readTimeout = readTimeout;
            return this;
        }

        /// <summary>Gets the SSLContext to configure ssl connection.</summary>
        /// <returns>the SSLContext to configure ssl connection</returns>
        public virtual RemoteCertificateValidationCallback GetSslContext() {
            return sslContext;
        }

        /// <summary>Sets the TLS configuration used for secure (HTTPS) connections made with these settings.</summary>
        /// <remarks>
        /// Sets the TLS configuration used for secure (HTTPS) connections made with these settings.
        /// <para />
        /// Be careful when using this method, as it will override the default SSL validation.
        /// This can lead to security vulnerabilities if not used properly.
        /// </remarks>
        /// <param name="sslContext">the TLS configuration to use for secure connections</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithSslContext(RemoteCertificateValidationCallback
             sslContext) {
            this.sslContext = sslContext;
            return this;
        }

        /// <summary>Gets the request headers to use in the request.</summary>
        /// <returns>the request headers to use in the request</returns>
        public virtual IDictionary<String, String> GetRequestHeaders() {
            return requestHeaders;
        }

        /// <summary>Sets the request headers to use in the request.</summary>
        /// <remarks>
        /// Sets the request headers to use in the request.
        /// This will replace any existing headers.
        /// </remarks>
        /// <param name="requestHeaders">the request headers to use in the request</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithRequestHeaders(IDictionary<String, String> requestHeaders
            ) {
            if (requestHeaders == null) {
                this.requestHeaders = new Dictionary<String, String>();
                return this;
            }
            this.requestHeaders = new Dictionary<String, String>(requestHeaders);
            return this;
        }

        /// <summary>Adds a request header to the request headers map.</summary>
        /// <param name="key">the header key</param>
        /// <param name="value">the header  value</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithRequestHeader(String key, String value) {
            this.requestHeaders.Put(key, value);
            return this;
        }

        /// <summary>Gets the URL filter predicate.</summary>
        /// <remarks>
        /// Gets the URL filter predicate.
        /// This is used to filter out URLs, for the initial request as well as during redirection.
        /// </remarks>
        /// <returns>the URL filter predicate</returns>
        public virtual Predicate<Uri> GetUrlFilter() {
            return urlFilter;
        }

        /// <summary>Sets the URL filter predicate.</summary>
        /// <remarks>
        /// Sets the URL filter predicate.
        /// This is used to filter out URLs, for the initial request as well as during redirections.
        /// Passing a null value disables filtering.
        /// </remarks>
        /// <param name="urlFilter">the URL filter predicate</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithUrlFilter(Predicate<Uri> urlFilter) {
            if (urlFilter == null) {
                this.urlFilter = (url) => true;
                return this;
            }
            this.urlFilter = urlFilter;
            return this;
        }

        /// <summary>Gets the request content to send to the URL.</summary>
        /// <returns>the request content to send to the URL</returns>
        public virtual byte[] GetRequestContent() {
            return requestContent;
        }

        /// <summary>Sets the request content to send to the URL.</summary>
        /// <param name="requestContent">the request content to send to the URL</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithRequestContent(byte[] requestContent) {
            this.requestContent = requestContent;
            return this;
        }

        /// <summary>Gets the maximum number of redirects.</summary>
        /// <returns>the maximum number of redirects</returns>
        public virtual int GetMaxRedirects() {
            return maxRedirects;
        }

        /// <summary>Sets the maximum number of redirects.</summary>
        /// <remarks>
        /// Sets the maximum number of redirects.
        /// This is the maximum number of redirects that will be followed before giving up.
        /// Default value is 20
        /// </remarks>
        /// <param name="redirectIterationLimit">the redirect iteration limit</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithRedirectIterationLimit(int redirectIterationLimit
            ) {
            if (redirectIterationLimit < 1) {
                throw new ArgumentException(IoExceptionMessageConstant.THE_MAXIMUM_NUMBER_OF_REDIRECTS_MUST_BE_GREATER_THAN_0
                    );
            }
            this.maxRedirects = redirectIterationLimit;
            return this;
        }

        /// <summary>Gets the redirect filter predicate.</summary>
        /// <remarks>
        /// Gets the redirect filter predicate.
        /// This is used to filter out redirects, based on the original and new URL.
        /// </remarks>
        /// <returns>the redirect filter predicate</returns>
        public virtual BiPredicate<Uri, Uri> GetRedirectFilter() {
            return redirectFilter;
        }

        /// <summary>Gets the redirect filter failure message function.</summary>
        /// <returns>the redirect filter failure message function</returns>
        public virtual Func<Uri, Uri, String> GetRedirectMessageFunction() {
            return redirectMessageFunction;
        }

        /// <summary>Sets the redirect filter predicate.</summary>
        /// <remarks>
        /// Sets the redirect filter predicate.
        /// This is used to filter out redirects, based on the original and new URL.
        /// Default implementation allows redirects from http to https, but not between other protocols.
        /// Passing a null value will allow all redirects
        /// </remarks>
        /// <param name="redirectFilter">
        /// the redirect filter predicate, first parameter is old URL,
        /// second parameter is new URL.
        /// </param>
        /// <param name="redirectMessageFunction">
        /// the redirect filter failure message function, first parameter is old URL,
        /// second parameter is new URL.
        /// This function will be used to generate the exception message.
        /// Use
        /// <see cref="iText.IO.Util.UrlUtil.SanitizeUrl(System.Uri)"/>
        /// for logging complete urls, to remove sensitive data.
        /// </param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithRedirectFilter(BiPredicate<Uri, Uri> redirectFilter
            , Func<Uri, Uri, String> redirectMessageFunction) {
            if (redirectFilter == null) {
                this.redirectFilter = (o, n) => true;
                this.redirectMessageFunction = (o, n) => "";
                return this;
            }
            this.redirectFilter = redirectFilter;
            if (redirectMessageFunction == null) {
                this.redirectMessageFunction = (o, n) => MessageFormatUtil.Format(IoExceptionMessageConstant.REDIRECT_FILTER_FAILED
                    , o, n);
            }
            else {
                this.redirectMessageFunction = redirectMessageFunction;
            }
            return this;
        }

        /// <summary>Gets the resource size byte limit.</summary>
        /// <returns>the resource size byte limit</returns>
        public virtual long GetResourceSizeByteLimit() {
            return resourceSizeByteLimit;
        }

        /// <summary>Sets the resource size byte limit.</summary>
        /// <remarks>
        /// Sets the resource size byte limit.
        /// This limits the number of bytes that can be read from the resource.
        /// If the limit is exceeded, an exception will be thrown.
        /// The default value is Long.MAX_VALUE, which means no limit.
        /// </remarks>
        /// <param name="resourceSizeByteLimit">the resource size byte limit</param>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// instance
        /// </returns>
        public virtual iText.IO.Resolver.Resource.RequestSettings WithResourceSizeByteLimit(long resourceSizeByteLimit
            ) {
            this.resourceSizeByteLimit = resourceSizeByteLimit;
            return this;
        }
    }
}
