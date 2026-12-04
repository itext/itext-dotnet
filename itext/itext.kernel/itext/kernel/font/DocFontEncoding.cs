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
using iText.Commons.Logs;
using iText.Commons.Utils;
using iText.IO.Font;
using iText.IO.Font.Cmap;
using iText.IO.Util;
using iText.Kernel.Pdf;

namespace iText.Kernel.Font {
//\cond DO_NOT_DOCUMENT
    /// <summary>This class allow to parse document font's encoding.</summary>
    internal class DocFontEncoding : FontEncoding {
        private static readonly LazyLogger LOGGER = new LazyLogger(typeof(iText.Kernel.Font.DocFontEncoding));

        protected internal DocFontEncoding() {
        }

//\cond DO_NOT_DOCUMENT
        internal static FontEncoding CreateDocFontEncoding(PdfObject encoding, CMapToUnicode toUnicode) {
            if (encoding != null) {
                if (encoding.IsName()) {
                    return FontEncoding.CreateFontEncoding(((PdfName)encoding).GetValue());
                }
                else {
                    if (encoding.IsDictionary()) {
                        iText.Kernel.Font.DocFontEncoding fontEncoding = new iText.Kernel.Font.DocFontEncoding();
                        fontEncoding.differences = new String[256];
                        FillBaseEncoding(fontEncoding, ((PdfDictionary)encoding).GetAsName(PdfName.BaseEncoding));
                        FillDifferences(fontEncoding, ((PdfDictionary)encoding).GetAsArray(PdfName.Differences), toUnicode);
                        return fontEncoding;
                    }
                }
            }
            if (toUnicode != null) {
                iText.Kernel.Font.DocFontEncoding fontEncoding = new iText.Kernel.Font.DocFontEncoding();
                FontEncoding.FillFontEncoding(fontEncoding);
                fontEncoding.differences = new String[256];
                FillDifferences(fontEncoding, toUnicode);
                return fontEncoding;
            }
            else {
                return FontEncoding.CreateFontSpecificEncoding();
            }
        }
//\endcond

        private static void FillBaseEncoding(iText.Kernel.Font.DocFontEncoding fontEncoding, PdfName baseEncodingName
            ) {
            if (baseEncodingName != null) {
                fontEncoding.baseEncoding = baseEncodingName.GetValue();
            }
            if (PdfName.MacRomanEncoding.Equals(baseEncodingName) || PdfName.WinAnsiEncoding.Equals(baseEncodingName) 
                || PdfName.Symbol.Equals(baseEncodingName) || PdfName.ZapfDingbats.Equals(baseEncodingName)) {
                String enc = PdfEncodings.WINANSI;
                if (PdfName.MacRomanEncoding.Equals(baseEncodingName)) {
                    enc = PdfEncodings.MACROMAN;
                }
                else {
                    if (PdfName.Symbol.Equals(baseEncodingName)) {
                        enc = PdfEncodings.SYMBOL;
                    }
                    else {
                        if (PdfName.ZapfDingbats.Equals(baseEncodingName)) {
                            enc = PdfEncodings.ZAPFDINGBATS;
                        }
                    }
                }
                fontEncoding.baseEncoding = enc;
                fontEncoding.FillNamedEncoding();
            }
            else {
                // Actually, font's built in encoding should be used if font file is embedded
                // and standard encoding should be used otherwise
                fontEncoding.FillStandardEncoding();
            }
        }

        private static void FillDifferences(iText.Kernel.Font.DocFontEncoding fontEncoding, PdfArray diffs, CMapToUnicode
             toUnicode) {
            IntHashtable byte2uni = toUnicode != null ? toUnicode.CreateDirectMapping() : new IntHashtable();
            if (diffs != null) {
                int currentNumber = 0;
                for (int k = 0; k < diffs.Size(); ++k) {
                    PdfObject obj = diffs.Get(k);
                    if (obj.IsNumber()) {
                        currentNumber = ((PdfNumber)obj).IntValue();
                    }
                    else {
                        if (currentNumber > 255) {
                            LOGGER.Warn(() => MessageFormatUtil.Format(iText.IO.Logs.IoLogMessageConstant.DOCFONT_HAS_ILLEGAL_DIFFERENCES
                                , ((PdfName)obj).GetValue()));
                        }
                        else {
                            /* don't return or break, because differences subarrays may
                            * be in any order:
                            * e.g. [255 /space /one 250 /two /three]
                            * /one is invalid but all others should be parsed
                            */
                            String glyphName = ((PdfName)obj).GetValue();
                            int unicode = AdobeGlyphList.NameToUnicode(glyphName);
                            if (unicode != -1) {
                                fontEncoding.codeToUnicode[currentNumber] = (int)unicode;
                                fontEncoding.unicodeToCode.Put((int)unicode, currentNumber);
                                fontEncoding.differences[currentNumber] = glyphName;
                                fontEncoding.unicodeDifferences.Put((int)unicode, (int)unicode);
                            }
                            else {
                                if (byte2uni.ContainsKey(currentNumber)) {
                                    unicode = byte2uni.Get(currentNumber);
                                    fontEncoding.codeToUnicode[currentNumber] = (int)unicode;
                                    fontEncoding.unicodeToCode.Put((int)unicode, currentNumber);
                                    fontEncoding.differences[currentNumber] = glyphName;
                                    fontEncoding.unicodeDifferences.Put((int)unicode, (int)unicode);
                                }
                            }
                            currentNumber++;
                        }
                    }
                }
            }
        }

        private static void FillDifferences(iText.Kernel.Font.DocFontEncoding fontEncoding, CMapToUnicode toUnicode
            ) {
            IntHashtable byte2uni = toUnicode.CreateDirectMapping();
            foreach (int? code in byte2uni.GetKeys()) {
                int unicode = byte2uni.Get((int)(int)code);
                String glyphName = AdobeGlyphList.UnicodeToName(unicode);
                fontEncoding.codeToUnicode[(int)(int)code] = unicode;
                fontEncoding.unicodeToCode.Put(unicode, (int)(int)code);
                fontEncoding.differences[(int)(int)code] = glyphName;
                fontEncoding.unicodeDifferences.Put(unicode, unicode);
            }
        }
    }
//\endcond
}
