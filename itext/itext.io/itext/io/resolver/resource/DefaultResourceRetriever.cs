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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Util;

namespace iText.IO.Resolver.Resource {
    /// <summary>
    /// Default implementation of the
    /// <see cref="IResourceRetriever"/>
    /// interface, which can set a limit
    /// on the size of retrieved resources using input stream with a limit on the number of bytes read.
    /// </summary>
    public class DefaultResourceRetriever : IAdvancedResourceRetriever {
        private const int DEFAULT_CONNECT_TIMEOUT = 300_000;

        private const int DEFAULT_READ_TIMEOUT = 300_000;

        private RequestSettings requestSettings;

        /// <summary>
        /// Creates a new
        /// <see cref="DefaultResourceRetriever"/>
        /// instance.
        /// </summary>
        public DefaultResourceRetriever() {
            requestSettings = new RequestSettings().WithConnectTimeout(DEFAULT_CONNECT_TIMEOUT).WithReadTimeout(DEFAULT_READ_TIMEOUT
                ).WithUrlFilter((u) => UrlFilter(u));
        }

        /// <summary>Gets the resource size byte limit.</summary>
        /// <remarks>
        /// Gets the resource size byte limit.
        /// <para />
        /// The resourceSizeByteLimit is used to create input stream with a limit on the number of bytes read.
        /// </remarks>
        /// <returns>the resource size byte limit</returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call getResourceSizeByteLimit() instead.")]
        public virtual long GetResourceSizeByteLimit() {
            return requestSettings.GetResourceSizeByteLimit();
        }

        /// <summary>Sets the resource size byte limit.</summary>
        /// <remarks>
        /// Sets the resource size byte limit.
        /// <para />
        /// The resourceSizeByteLimit is used to create input stream with a limit on the number of bytes read.
        /// </remarks>
        /// <param name="resourceSizeByteLimit">the resource size byte limit</param>
        /// <returns>
        /// the
        /// <see cref="IResourceRetriever"/>
        /// instance
        /// </returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call withResourceSizeByteLimit() instead.")]
        public virtual IResourceRetriever SetResourceSizeByteLimit(long resourceSizeByteLimit) {
            requestSettings.WithResourceSizeByteLimit(resourceSizeByteLimit);
            return this;
        }

        /// <summary>Gets the connect timeout.</summary>
        /// <remarks>
        /// Gets the connect timeout.
        /// <para />
        /// The connect timeout is used to create input stream with a limited time to establish connection to resource.
        /// </remarks>
        /// <returns>the connect timeout in milliseconds</returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call getConnectTimeout() instead.")]
        public virtual int GetConnectTimeout() {
            return requestSettings.GetConnectTimeout();
        }

        /// <summary>Sets the connect timeout.</summary>
        /// <remarks>
        /// Sets the connect timeout.
        /// <para />
        /// The connect timeout is used to create input stream with a limited time to establish connection to resource.
        /// </remarks>
        /// <param name="connectTimeout">the connect timeout in milliseconds</param>
        /// <returns>
        /// the
        /// <see cref="IResourceRetriever"/>
        /// instance
        /// </returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call withConnectTimeout() instead.")]
        public virtual IResourceRetriever SetConnectTimeout(int connectTimeout) {
            requestSettings.WithConnectTimeout(connectTimeout);
            return this;
        }

        /// <summary>Gets the request headers to use in the request.</summary>
        /// <returns>the request headers to use in the request</returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call getRequestHeaders() instead.")]
        public virtual IDictionary<String, String> GetRequestHeaders() {
            return requestSettings.GetRequestHeaders();
        }

        /// <summary>Sets the request headers to use in the request.</summary>
        /// <param name="headers">the request headers to use in the request</param>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call withRequestHeaders() or withRequestHeader() instead."
            )]
        public virtual void SetRequestHeaders(IDictionary<String, String> headers) {
            requestSettings.WithRequestHeaders(headers);
        }

        /// <summary>Gets the read timeout.</summary>
        /// <remarks>
        /// Gets the read timeout.
        /// <para />
        /// The read timeout is used to create input stream with a limited time to receive data from resource.
        /// </remarks>
        /// <returns>the read timeout in milliseconds</returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call getReadTimeout() instead.")]
        public virtual int GetReadTimeout() {
            return requestSettings.GetReadTimeout();
        }

        /// <summary>Sets the read timeout.</summary>
        /// <remarks>
        /// Sets the read timeout.
        /// <para />
        /// The read timeout is used to create input stream with a limited time to receive data from resource.
        /// </remarks>
        /// <param name="readTimeout">the read timeout in milliseconds</param>
        /// <returns>
        /// the
        /// <see cref="IResourceRetriever"/>
        /// instance
        /// </returns>
        [System.ObsoleteAttribute(@"Use GetRequestSettings() and then call withReadTimeout() instead.")]
        public virtual IResourceRetriever SetReadTimeout(int readTimeout) {
            requestSettings.WithReadTimeout(readTimeout);
            return this;
        }

        /// <summary>
        /// Gets the
        /// <see cref="RequestSettings"/>
        /// settings to be used in calls.
        /// </summary>
        /// <returns>
        /// the
        /// <see cref="RequestSettings"/>
        /// settings
        /// </returns>
        public virtual RequestSettings GetRequestSettings() {
            return requestSettings;
        }

        /// <summary>
        /// Sets the
        /// <see cref="RequestSettings"/>
        /// settings to be used in calls.
        /// </summary>
        /// <remarks>
        /// Sets the
        /// <see cref="RequestSettings"/>
        /// settings to be used in calls.
        /// Replaces the current settings with the provided ones.
        /// </remarks>
        /// <param name="requestSettings">
        /// the
        /// <see cref="RequestSettings"/>
        /// settings
        /// </param>
        public virtual void SetRequestSettings(RequestSettings requestSettings) {
            Predicate<Uri> requestedUrlFilter = requestSettings.GetUrlFilter();
            this.requestSettings = new RequestSettings(requestSettings).WithUrlFilter((u) => UrlFilter(u) && requestedUrlFilter
                (u));
        }

        /// <summary><inheritDoc/></summary>
        public virtual Stream GetInputStreamByUrl(Uri url) {
            return UrlUtil.Get(url, requestSettings);
        }

        /// <summary><inheritDoc/></summary>
        public virtual byte[] GetByteArrayByUrl(Uri url) {
            try {
                using (Stream stream = GetInputStreamByUrl(url)) {
                    if (stream != null) {
                        return StreamUtil.InputStreamToArray(stream);
                    }
                    return null;
                }
            }
            catch (ReadingByteLimitException ex) {
                throw new System.IO.IOException(MessageFormatUtil.Format(IoExceptionMessageConstant.UNABLE_TO_RETRIEVE_RESOURCE_WITH_GIVEN_RESOURCE_SIZE_BYTE_LIMIT
                    , url, requestSettings.GetResourceSizeByteLimit()), ex);
            }
        }

        /// <summary><inheritDoc/></summary>
        public virtual Stream Get(Uri url, byte[] request, IDictionary<String, String> headers) {
            RequestSettings finalRequestSettings = new RequestSettings(requestSettings).WithRequestContent(request);
            if (headers != null) {
                finalRequestSettings.GetRequestHeaders().AddAll(headers);
            }
            return UrlUtil.Get(url, finalRequestSettings);
        }

        /// <summary>Method for filtering resources by URL.</summary>
        /// <remarks>
        /// Method for filtering resources by URL.
        /// <para />
        /// The default implementation allows for all URLs. Override this method if want to set filtering.
        /// </remarks>
        /// <param name="url">the source URL</param>
        /// <returns>true if the resource can be retrieved and false otherwise</returns>
        protected internal virtual bool UrlFilter(Uri url) {
            return true;
        }
    }
}
