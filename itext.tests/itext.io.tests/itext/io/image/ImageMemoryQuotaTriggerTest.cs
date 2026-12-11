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
using iText.Test;

namespace iText.IO.Image {
    [NUnit.Framework.Category("IntegrationTest")]
    public class ImageMemoryQuotaTriggerTest : ExtendedITextTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/ImageMemoryQuotaTriggerTest/";

        [NUnit.Framework.TestCaseSource("FixedLimitImageSources")]
        public virtual void ReachImageMemoryLimit2Test(String name, String filename) {
            byte[] bytes = File.ReadAllBytes(System.IO.Path.Combine(SOURCE_FOLDER + filename));
            iText.IO.Exceptions.IOException exception = NUnit.Framework.Assert.Catch<iText.IO.Exceptions.IOException>(
                () => {
                ImageDataFactory.CreateGif(bytes, ImageMemoryLimit.DEFAULT);
            }
            , name);
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(IoExceptionMessageConstant.IMAGE_ALLOCATION_EXCEEDS_LIMIT
                , ImageMemoryLimit.DEFAULT.GetMaxAllocationSize()), exception.Message, name);
        }

        private static IEnumerable<Object[]> FixedLimitImageSources() {
            return JavaUtil.ArraysAsList<Object[]>(new Object[][] { new Object[] { "GIF", "33000x33000-gray8.gif" } });
        }
    }
}
