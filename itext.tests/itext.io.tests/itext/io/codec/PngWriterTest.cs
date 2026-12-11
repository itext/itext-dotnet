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
using System.util.zlib;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Image;
using iText.IO.Source;
using iText.Test;

namespace iText.IO.Codec {
    [NUnit.Framework.Category("UnitTest")]
    public class PngWriterTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void ConstructorWritesPngSignatureTest() {
            MemoryStream output = new MemoryStream();
            new PngWriter(output, new ImageMemoryQuota());
            NUnit.Framework.Assert.AreEqual(new byte[] { (byte)0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10 }
                , output.ToArray());
        }

        [NUnit.Framework.Test]
        public virtual void DeprecatedConstructorWritesPngSignatureTest() {
            MemoryStream output = new MemoryStream();
            new PngWriter(output);
            NUnit.Framework.Assert.AreEqual(8, output.Length);
        }

        [NUnit.Framework.Test]
        public virtual void HeaderPaletteAndEndChunksExpectedContentsAndCrcTest() {
            MemoryStream output = new MemoryStream();
            PngWriter writer = new PngWriter(output, new ImageMemoryQuota());
            writer.WriteHeader(0x01020304, 0x05060708, 8, 6);
            writer.WritePalette(new byte[] { 1, 2, 3, 4, 5, 6 });
            writer.WriteEnd();
            IList<PngWriterTest.Chunk> chunks = Chunks(output.ToArray());
            NUnit.Framework.Assert.AreEqual(3, chunks.Count);
            NUnit.Framework.Assert.AreEqual("IHDR", chunks[0].type);
            NUnit.Framework.Assert.AreEqual(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 8, 6, 0, 0, 0 }, chunks[0].data);
            NUnit.Framework.Assert.AreEqual("PLTE", chunks[1].type);
            NUnit.Framework.Assert.AreEqual(new byte[] { 1, 2, 3, 4, 5, 6 }, chunks[1].data);
            NUnit.Framework.Assert.AreEqual("IEND", chunks[2].type);
            NUnit.Framework.Assert.AreEqual(new byte[0], chunks[2].data);
            NUnit.Framework.Assert.AreEqual(0x3F230D58, chunks[0].crc);
            NUnit.Framework.Assert.AreEqual(unchecked((int)(0x95536F48)), chunks[1].crc);
        }

        [NUnit.Framework.Test]
        public virtual void OutputIntWritesBigEndianBytesTest() {
            MemoryStream output = new MemoryStream();
            PngWriter writer = new PngWriter(output, new ImageMemoryQuota());
            writer.OutputInt(0x10203040);
            PngWriter.OutputInt(-1599029040, output);
            byte[] bytes = output.ToArray();
            NUnit.Framework.Assert.AreEqual(new byte[] { (byte)0x89, (byte)'P', (byte)'N', (byte)'G', 13, 10, 26, 10, 
                0x10, 0x20, 0x30, 0x40, (byte)0xA0, (byte)0xB0, (byte)0xC0, (byte)0xD0 }, bytes);
        }

        [NUnit.Framework.Test]
        public virtual void DataChunkContainsOneNoFilterBytePerRowAndOriginalDataTest() {
            byte[] data = new byte[] { 10, 11, 12, 13, 14 };
            MemoryStream output = new MemoryStream();
            PngWriter writer = new PngWriter(output, new ImageMemoryQuota());
            writer.WriteData(data, 2);
            PngWriterTest.Chunk idat = Chunks(output.ToArray())[0];
            NUnit.Framework.Assert.AreEqual("IDAT", idat.type);
            NUnit.Framework.Assert.AreEqual(new byte[] { 0, 10, 11, 0, 12, 13, 0, 14 }, Inflate(idat.data));
        }

        [NUnit.Framework.Test]
        public virtual void DataChunkSupportsExactStrideAndEmptyDataTest() {
            MemoryStream exactOutput = new MemoryStream();
            new PngWriter(exactOutput, new ImageMemoryQuota()).WriteData(new byte[] { 1, 2, 3, 4 }, 4);
            NUnit.Framework.Assert.AreEqual(new byte[] { 0, 1, 2, 3, 4 }, Inflate(Chunks(exactOutput.ToArray())[0].data
                ));
            MemoryStream emptyOutput = new MemoryStream();
            new PngWriter(emptyOutput, new ImageMemoryQuota()).WriteData(new byte[0], 4);
            NUnit.Framework.Assert.AreEqual(new byte[0], Inflate(Chunks(emptyOutput.ToArray())[0].data));
        }

        [NUnit.Framework.Test]
        public virtual void IccProfileChunkContainsProfileHeaderAndCompressedDataTest() {
            byte[] profile = new byte[] { 9, 8, 7, 6 };
            MemoryStream output = new MemoryStream();
            new PngWriter(output, new ImageMemoryQuota()).WriteIccProfile(profile);
            PngWriterTest.Chunk chunk = Chunks(output.ToArray())[0];
            NUnit.Framework.Assert.AreEqual("iCCP", chunk.type);
            NUnit.Framework.Assert.AreEqual(0, chunk.data[3]);
            NUnit.Framework.Assert.AreEqual(0, chunk.data[4]);
            NUnit.Framework.Assert.AreEqual(profile, Inflate(JavaUtil.ArraysCopyOfRange(chunk.data, 5, chunk.data.Length
                )));
        }

        private static IList<PngWriterTest.Chunk> Chunks(byte[] png) {
            IList<PngWriterTest.Chunk> result = new List<PngWriterTest.Chunk>();
            RandomAccessFileOrArray input = new RandomAccessFileOrArray(new RandomAccessSourceFactory().CreateSource(png
                ));
            try {
                input.SkipBytes(8);
                while (input.GetPosition() < png.Length) {
                    int length = input.ReadInt();
                    byte[] typeBytes = new byte[4];
                    input.ReadFully(typeBytes);
                    byte[] data = new byte[length];
                    input.ReadFully(data);
                    int crc = input.ReadInt();
                    result.Add(new PngWriterTest.Chunk(iText.Commons.Utils.JavaUtil.GetStringForBytes(typeBytes, System.Text.Encoding
                        .ASCII), typeBytes, data, crc));
                }
            }
            finally {
                input.Close();
            }
            return result;
        }

        private static byte[] Inflate(byte[] compressed) {
            MemoryStream output = new MemoryStream();
            Stream input = new ZInflaterInputStream(new MemoryStream(compressed));
            byte[] buffer = new byte[1024];
            int bytesRead;
            while ((bytesRead = input.JRead(buffer)) != -1) {
                output.Write(buffer, 0, bytesRead);
            }
            return output.ToArray();
        }

        private sealed class Chunk {
//\cond DO_NOT_DOCUMENT
            internal readonly String type;
//\endcond

            private readonly byte[] typeBytes;

//\cond DO_NOT_DOCUMENT
            internal readonly byte[] data;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly int crc;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Chunk(String type, byte[] typeBytes, byte[] data, int crc) {
                this.type = type;
                this.typeBytes = typeBytes;
                this.data = data;
                this.crc = crc;
            }
//\endcond
        }
    }
}
