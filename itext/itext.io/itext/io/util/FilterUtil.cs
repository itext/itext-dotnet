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
using System.IO;
using System.util.zlib;
using iText.IO.Exceptions;
using iText.IO.Image;
using iText.IO.Source;

namespace iText.IO.Util {
    /// <summary>
    /// This file is a helper class for internal usage only.
    /// Be aware that its API and functionality may be changed in future.
    /// </summary>
    public static class FilterUtil {
        /// <summary>A helper to FlateDecode.</summary>
        /// <param name="input">the input data</param>
        /// <param name="strict">
        /// <CODE>true</CODE> to read a correct stream. <CODE>false</CODE>
        /// to try to read a corrupted stream
        /// </param>
        /// <returns>the decoded data</returns>
        [System.ObsoleteAttribute("Use FlateDecode(byte[], bool, ImageMemoryQuota) instead")]
        public static byte[] FlateDecode(byte[] input, bool strict) {
            return FlateDecode(input, strict, new ImageMemoryQuota(input.Length, ImageMemoryLimit.DEFAULT));
        }

        /// <summary>Decodes deflate data using the same cumulative quota as the surrounding image decoder.</summary>
        /// <param name="input">compressed bytes</param>
        /// <param name="strict">whether malformed data should be rejected</param>
        /// <param name="quota">image scoped quota</param>
        /// <returns>decoded bytes, or <see langword="null"/> for malformed data in strict mode</returns>
        public static byte[] FlateDecode(byte[] input, bool strict, ImageMemoryQuota quota) {
            using (MemoryStream stream = new MemoryStream(input))
            using (ZInflaterInputStream zip = new ZInflaterInputStream(stream)) {
                MemoryLimitOutputStream output = new MemoryLimitOutputStream(quota);
                int bufferSize = strict ? 1024 : 1;
                quota.AcquireMemory(bufferSize);
                byte[] b = new byte[bufferSize];
                try {
                    int n;
                    while ((n = zip.Read(b, 0, b.Length)) > 0) {
                        output.Write(b, 0, n);
                    }
                    return output.ToArray();
                }
                catch (iText.IO.Exceptions.IOException) {
                    throw;
                }
                catch (Exception) {
                    return strict ? null : output.ToArray();
                }
            }
        }

        /// <summary>Decodes a stream that has the FlateDecode filter.</summary>
        /// <param name="input">the input data</param>
        /// <returns>the decoded data</returns>
        [System.ObsoleteAttribute("Use FlateDecode(byte[], bool, ImageMemoryQuota) instead")]
        public static byte[] FlateDecode(byte[] input) {
            if (input.Length == 0) {
                return new byte[0];
            }

            ImageMemoryQuota quota = new ImageMemoryQuota(input.Length, ImageMemoryLimit.DEFAULT);
            byte[] b = FlateDecode(input, true, quota);
            if (b == null) {
                return FlateDecode(input, false, quota);
            }
            return b;
        }

        /// <summary>
        /// This method provides support for general purpose decompression using the
        /// popular ZLIB compression library.
        /// </summary>
        /// <param name="deflated">the input data bytes</param>
        /// <param name="inflated">the buffer for the uncompressed data</param>
        public static void InflateData(byte[] deflated, byte[] inflated) {
            byte[] outp = FlateDecode(deflated, true, new ImageMemoryQuota(deflated.Length, ImageMemoryLimit.DEFAULT));
            if (outp == null || outp.Length != inflated.Length) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.CANNOT_INFLATE_TIFF_IMAGE);
            }
            System.Array.Copy(outp, 0, inflated, 0, inflated.Length);
        }

        /// <summary>
        /// Wraps an input stream in an inflater stream.
        /// </summary>
        /// <param name="input">the compressed input stream</param>
        /// <returns>a stream that decompresses data read from <see langword="input"/></returns>
        public static Stream GetInflaterInputStream(Stream input) {
            return new ZInflaterInputStream(input);
        }
    }
}
