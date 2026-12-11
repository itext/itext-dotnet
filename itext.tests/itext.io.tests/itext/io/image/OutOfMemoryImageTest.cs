/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
*/
using System;
using System.Collections.Generic;
using System.IO;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("IntegrationTest")]
    public class OutOfMemoryImageTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/ImageDecoderLimitsTest/";

        private static IEnumerable<Object[]> Images() {
            return JavaUtil.ArraysAsList<Object[]>(new Object[][] { new Object[] { "JBIG2 header", "jbig2_fuzzer_oom_header.jb2"
                , MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT, ImageMemoryLimit
                .MINIMUM_IMAGE_MEMORY_LIMIT) }, new Object[] { "TIFF directory", "tiff_fuzzer_oom.tif", IoExceptionMessageConstant
                .CANNOT_READ_TIFF_IMAGE }, new Object[] { "JBIG2 segment", "jbig2_fuzzer_oom_segment.jb2", MessageFormatUtil
                .Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT, ImageMemoryLimit.MINIMUM_IMAGE_MEMORY_LIMIT
                ) } });
        }

        [NUnit.Framework.TestCaseSource("Images")]
        public virtual void OomImageTest(String name, String filename, String message) {
            byte[] data = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + filename));
            iText.IO.Exceptions.IOException byteArrayException = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException
                >(() => ImageDataFactory.Create(data), name);
            NUnit.Framework.Assert.AreEqual(message, byteArrayException.Message, name);
        }
    }
}
