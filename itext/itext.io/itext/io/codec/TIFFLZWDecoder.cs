/*
* Copyright 2003-2012 by Paulo Soares.
*
* This code was originally released in 2001 by SUN (see class
* com.sun.media.imageioimpl.plugins.tiff.TIFFLZWDecompressor.java)
* using the BSD license in a specific wording. In a mail dating from
* January 23, 2008, Brian Burkhalter (@sun.com) gave us permission
* to use the code under the following version of the BSD license:
*
* Copyright (c) 2005 Sun Microsystems, Inc. All  Rights Reserved.
*
* Redistribution and use in source and binary forms, with or without
* modification, are permitted provided that the following conditions
* are met:
*
* - Redistribution of source code must retain the above copyright
*   notice, this  list of conditions and the following disclaimer.
*
* - Redistribution in binary form must reproduce the above copyright
*   notice, this list of conditions and the following disclaimer in
*   the documentation and/or other materials provided with the
*   distribution.
*
* Neither the name of Sun Microsystems, Inc. or the names of
* contributors may be used to endorse or promote products derived
* from this software without specific prior written permission.
*
* This software is provided "AS IS," without a warranty of any
* kind. ALL EXPRESS OR IMPLIED CONDITIONS, REPRESENTATIONS AND
* WARRANTIES, INCLUDING ANY IMPLIED WARRANTY OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE OR NON-INFRINGEMENT, ARE HEREBY
* EXCLUDED. SUN MIDROSYSTEMS, INC. ("SUN") AND ITS LICENSORS SHALL
* NOT BE LIABLE FOR ANY DAMAGES SUFFERED BY LICENSEE AS A RESULT OF
* USING, MODIFYING OR DISTRIBUTING THIS SOFTWARE OR ITS
* DERIVATIVES. IN NO EVENT WILL SUN OR ITS LICENSORS BE LIABLE FOR
* ANY LOST REVENUE, PROFIT OR DATA, OR FOR DIRECT, INDIRECT, SPECIAL,
* CONSEQUENTIAL, INCIDENTAL OR PUNITIVE DAMAGES, HOWEVER CAUSED AND
* REGARDLESS OF THE THEORY OF LIABILITY, ARISING OUT OF THE USE OF OR
* INABILITY TO USE THIS SOFTWARE, EVEN IF SUN HAS BEEN ADVISED OF THE
* POSSIBILITY OF SUCH DAMAGES.
*
* You acknowledge that this software is not designed or intended for
* use in the design, construction, operation or maintenance of any
* nuclear facility.
*/
using System;
using iText.IO.Exceptions;
using iText.IO.Image;

namespace iText.IO.Codec {
    /// <summary>A class for performing LZW decoding.</summary>
    public class TIFFLZWDecoder {
        private ImageMemoryQuota imageMemoryQuota;

//\cond DO_NOT_DOCUMENT
        internal byte[][] stringTable;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal byte[] data = null;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal byte[] uncompData;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int tableIndex;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int bitsToGet = 9;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int bytePointer;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int bitPointer;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int dstIndex;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int w;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int h;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int predictor;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int samplesPerPixel;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int nextData = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int nextBits = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int[] andTable = new int[] { 511, 1023, 2047, 4095 };
//\endcond

        /// <summary>Creates a decoder sharing cumulative quota with the containing image.</summary>
        /// <param name="w">width</param>
        /// <param name="predictor">predictor</param>
        /// <param name="samplesPerPixel">samples per pixel</param>
        /// <param name="quota">shared quota</param>
        public TIFFLZWDecoder(int w, int predictor, int samplesPerPixel, ImageMemoryQuota quota) {
            this.w = w;
            this.predictor = predictor;
            this.samplesPerPixel = samplesPerPixel;
            imageMemoryQuota = quota;
        }

        /// <summary>Creates a decoder with an independent default (1 GB) memory quota.</summary>
        /// <param name="w">width</param>
        /// <param name="predictor">predictor</param>
        /// <param name="samplesPerPixel">samples per pixel</param>
        [System.ObsoleteAttribute(@"use TIFFLZWDecoder(int, int, int, iText.IO.Image.ImageMemoryQuota)  instead")]
        public TIFFLZWDecoder(int w, int predictor, int samplesPerPixel)
            : this(w, predictor, samplesPerPixel, new ImageMemoryQuota()) {
        }

        /// <summary>Method to decode LZW compressed data.</summary>
        /// <param name="data">The compressed data</param>
        /// <param name="uncompData">Array to return the uncompressed data in</param>
        /// <param name="h">The number of rows the compressed data contains</param>
        /// <returns>The decoded data</returns>
        public virtual byte[] Decode(byte[] data, byte[] uncompData, int h) {
            if (data[0] == (byte)0x00 && data[1] == (byte)0x01) {
                throw new iText.IO.Exceptions.IOException(IoExceptionMessageConstant.TIFF_50_STYLE_LZW_CODES_ARE_NOT_SUPPORTED
                    );
            }
            InitializeStringTable(false);
            this.data = data;
            this.h = h;
            this.uncompData = uncompData;
            // Initialize pointers
            bytePointer = 0;
            bitPointer = 0;
            dstIndex = 0;
            nextData = 0;
            nextBits = 0;
            int code;
            int oldCode = 0;
            byte[] str;
            while (((code = GetNextCode()) != 257) && dstIndex < uncompData.Length) {
                if (code == 256) {
                    InitializeStringTable(true);
                    code = GetNextCode();
                    if (code == 257) {
                        break;
                    }
                    WriteString(stringTable[code]);
                    oldCode = code;
                }
                else {
                    if (code < tableIndex) {
                        str = stringTable[code];
                        WriteString(str);
                        AddStringToTable(stringTable[oldCode], str[0]);
                        oldCode = code;
                    }
                    else {
                        str = stringTable[oldCode];
                        str = ComposeString(str, str[0]);
                        WriteString(str);
                        AddStringToTable(str);
                        oldCode = code;
                    }
                }
            }
            // Horizontal Differencing Predictor
            if (predictor == 2) {
                int count;
                for (int j = 0; j < h; j++) {
                    count = samplesPerPixel * (j * w + 1);
                    for (int i = samplesPerPixel; i < w * samplesPerPixel; i++) {
                        uncompData[count] += uncompData[count - samplesPerPixel];
                        count++;
                    }
                }
            }
            return uncompData;
        }

        /// <summary>Initialize the string table.</summary>
        [System.ObsoleteAttribute(@"Use InitializeStringTable(bool) instead.")]
        public virtual void InitializeStringTable() {
            InitializeStringTable(false);
        }

        /// <summary>Write out the string just uncompressed.</summary>
        /// <param name="str">the byte string for uncompressed write out</param>
        public virtual void WriteString(byte[] str) {
            // Fix for broken tiff files
            int max = uncompData.Length - dstIndex;
            if (str.Length < max) {
                max = str.Length;
            }
            Array.Copy(str, 0, uncompData, dstIndex, max);
            dstIndex += max;
        }

        /// <summary>Add a new string to the string table.</summary>
        /// <param name="oldString">
        /// the byte string at the end of which the new string
        /// will be written and which will be added to the string table
        /// </param>
        /// <param name="newString">the byte to be written to the end of the old string</param>
        public virtual void AddStringToTable(byte[] oldString, byte newString) {
            int length = oldString.Length;
            imageMemoryQuota.AcquireMemory(length + 1 + TIFFField.ARRAY_HEADER_SIZE);
            byte[] str = new byte[length + 1];
            Array.Copy(oldString, 0, str, 0, length);
            str[length] = newString;
            // Add this new String to the table
            stringTable[tableIndex++] = str;
            if (tableIndex == 511) {
                bitsToGet = 10;
            }
            else {
                if (tableIndex == 1023) {
                    bitsToGet = 11;
                }
                else {
                    if (tableIndex == 2047) {
                        bitsToGet = 12;
                    }
                }
            }
        }

        /// <summary>Add a new string to the string table.</summary>
        /// <param name="str">the byte string which will be added to the string table</param>
        public virtual void AddStringToTable(byte[] str) {
            // Add this new String to the table
            stringTable[tableIndex++] = str;
            if (tableIndex == 511) {
                bitsToGet = 10;
            }
            else {
                if (tableIndex == 1023) {
                    bitsToGet = 11;
                }
                else {
                    if (tableIndex == 2047) {
                        bitsToGet = 12;
                    }
                }
            }
        }

        /// <summary>Append <c>newString</c> to the end of <c>oldString</c>.</summary>
        /// <param name="oldString">the byte string at the end of which the new string will be written</param>
        /// <param name="newString">the byte to be written to the end of the old string</param>
        /// <returns>the byte string which is the sum of the new string and the old string</returns>
        public virtual byte[] ComposeString(byte[] oldString, byte newString) {
            int length = oldString.Length;
            imageMemoryQuota.AcquireMemory(length + 1 + TIFFField.ARRAY_HEADER_SIZE);
            byte[] str = new byte[length + 1];
            Array.Copy(oldString, 0, str, 0, length);
            str[length] = newString;
            return str;
        }

        // Returns the next 9, 10, 11 or 12 bits
        public virtual int GetNextCode() {
            // Attempt to get the next code. The exception is caught to make
            // this robust to cases wherein the EndOfInformation code has been
            // omitted from a strip. Examples of such cases have been observed
            // in practice.
            try {
                nextData = (nextData << 8) | (data[bytePointer++] & 0xff);
                nextBits += 8;
                if (nextBits < bitsToGet) {
                    nextData = (nextData << 8) | (data[bytePointer++] & 0xff);
                    nextBits += 8;
                }
                int code = (nextData >> (nextBits - bitsToGet)) & andTable[bitsToGet - 9];
                nextBits -= bitsToGet;
                return code;
            }
            catch (IndexOutOfRangeException) {
                // Strip not terminated as expected: return EndOfInformation code.
                return 257;
            }
        }

        private void InitializeStringTable(bool onReset) {
            if (!onReset) {
                imageMemoryQuota.AcquireMemory(4096 * 8 + TIFFField.ARRAY_HEADER_SIZE);
                imageMemoryQuota.AcquireMemory(256 * (TIFFField.ARRAY_HEADER_SIZE + 1));
            }
            stringTable = new byte[4096][];
            for (int i = 0; i < 256; i++) {
                stringTable[i] = new byte[1];
                stringTable[i][0] = (byte)i;
            }
            tableIndex = 258;
            bitsToGet = 9;
        }
    }
}
