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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.IO.Exceptions;
using iText.IO.Util;
using iText.Test;
using iText.Test.Attributes;

namespace iText.IO.Image {
    [NUnit.Framework.Category("UnitTest")]
    public class Jpeg2000Test : ExtendedITextTest {
        public static readonly String sourceFolder = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/io/image/";

        [NUnit.Framework.Test]
        public virtual void OpenJpeg2000_1() {
            try {
                // Test a more specific entry point
                ImageDataFactory.CreateJpeg2000(UrlUtil.ToURL(sourceFolder + "bee.jp2"));
            }
            catch (iText.IO.Exceptions.IOException e) {
                NUnit.Framework.Assert.AreEqual(IoExceptionMessageConstant.UNSUPPORTED_BOX_SIZE_EQ_EQ_0, e.Message);
            }
        }

        [NUnit.Framework.Test]
        public virtual void ParsedParametersAreExposedTest() {
            Jpeg2000ImageData image = (Jpeg2000ImageData)ImageDataFactory.Create(sourceFolder + "bee.jpc");
            NUnit.Framework.Assert.IsNotNull(image.GetParameters());
            NUnit.Framework.Assert.AreEqual(3, image.GetParameters().GetNumOfComps());
        }

        [NUnit.Framework.Test]
        public virtual void ParametersAccessorsTest() {
            Jpeg2000ImageData.Parameters parameters = new Jpeg2000ImageData.Parameters();
            IList<Jpeg2000ImageData.ColorSpecBox> colorSpecBoxes = JavaUtil.ArraysAsList(new Jpeg2000ImageData.ColorSpecBox
                ());
            byte[] bpcBoxData = new byte[] { 1, 2 };
            parameters.SetNumOfComps(3);
            parameters.SetColorSpecBoxes(colorSpecBoxes);
            parameters.SetJp2(true);
            parameters.SetJpxBaseline(true);
            parameters.SetBpcBoxData(bpcBoxData);
            NUnit.Framework.Assert.AreEqual(3, parameters.GetNumOfComps());
            NUnit.Framework.Assert.AreSame(colorSpecBoxes, parameters.GetColorSpecBoxes());
            NUnit.Framework.Assert.IsTrue(parameters.IsJp2());
            NUnit.Framework.Assert.IsTrue(parameters.IsJpxBaseline());
            NUnit.Framework.Assert.AreSame(bpcBoxData, parameters.GetBpcBoxData());
        }

        [NUnit.Framework.Test]
        public virtual void ColorSpecBoxAccessorsTest() {
            Jpeg2000ImageData.ColorSpecBox colorSpecBox = new Jpeg2000ImageData.ColorSpecBox();
            colorSpecBox.AddAll(JavaUtil.ArraysAsList<int>(1, 2, 3, 4));
            NUnit.Framework.Assert.AreEqual(1, colorSpecBox.GetMeth());
            NUnit.Framework.Assert.AreEqual(2, colorSpecBox.GetPrec());
            NUnit.Framework.Assert.AreEqual(3, colorSpecBox.GetApprox());
            NUnit.Framework.Assert.AreEqual(4, colorSpecBox.GetEnumCs());
            NUnit.Framework.Assert.IsNull(colorSpecBox.GetColorProfile());
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.IMAGE_HAS_JPXDECODE_FILTER)]
        public virtual void Jpeg2000ImageCannotBeInlineTest() {
            ImageData image = ImageDataFactory.Create(sourceFolder + "bee.jpc");
            NUnit.Framework.Assert.IsFalse(image.CanImageBeInline());
        }

        [NUnit.Framework.Test]
        public virtual void OpenJpeg2000_2() {
            ImageData img = ImageDataFactory.Create(sourceFolder + "bee.jpc");
            NUnit.Framework.Assert.AreEqual(640, img.GetWidth(), 0);
            NUnit.Framework.Assert.AreEqual(800, img.GetHeight(), 0);
            NUnit.Framework.Assert.AreEqual(7, img.GetBpc());
        }
    }
}
