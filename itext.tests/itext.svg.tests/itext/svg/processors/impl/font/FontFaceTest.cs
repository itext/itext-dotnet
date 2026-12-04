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
using iText.Commons.Utils;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Css.Media;
using iText.StyledXmlParser.Resolver.Font;
using iText.Svg.Logs;
using iText.Svg.Processors;
using iText.Svg.Processors.Impl;
using iText.Svg.Renderers;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Svg.Processors.Impl.Font {
    [NUnit.Framework.Category("IntegrationTest")]
    public class FontFaceTest : SvgIntegrationTest {
        private static readonly String SOURCE_FOLDER = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/svg/processors/impl/font/FontFaceTest/";

        private static readonly String DESTINATION_FOLDER = TestUtil.GetOutputPath() + "/svg/processors/impl/font/FontFaceTest/";

        [NUnit.Framework.OneTimeSetUp]
        public static void BeforeClass() {
            ITextTest.CreateDestinationFolder(DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void UnicodeRangeTest() {
            // Unicode range is processed correctly: in case Droid Serif font doesn't include current glyph, Times font is used.
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "unicodeRangeTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifSingleQuotesTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifSingleQuotesTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifWebFontTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifWebFontTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifLocalFontTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifLocalFontTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifLocalLocalFontTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifLocalLocalFontTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifLocalWithMediaFontTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifLocalWithMediaFontTest");
        }

        [NUnit.Framework.Test]
        public virtual void RobotoSerifLocalWithMediaRuleFontTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "robotoSerifLocalWithMediaRuleFontTest");
        }

        [NUnit.Framework.Test]
        public virtual void FontSelectorTest01() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "fontSelectorTest01");
        }

        [NUnit.Framework.Test]
        public virtual void FontSelectorTest03() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "fontSelectorTest03");
        }

        [NUnit.Framework.Test]
        public virtual void FontSelectorMissingFontWithSize() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "fontSelectorMissingWithFontSize");
        }

        [NUnit.Framework.Test]
        public virtual void FontFaceGrammarTest() {
            ConvertAndCompare(SOURCE_FOLDER, DESTINATION_FOLDER, "fontFaceGrammarTest");
        }

        [NUnit.Framework.Test]
        public virtual void FontFaceWoffTest01() {
            RunTest("fontFaceWoffTest01");
        }

        [NUnit.Framework.Test]
        public virtual void FontFaceWoffTest02() {
            RunTest("fontFaceWoffTest02");
        }

        [NUnit.Framework.Test]
        [LogMessage(SvgLogMessageConstant.UNABLE_TO_RETRIEVE_FONT)]
        public virtual void FontFaceTtcTest() {
            //TODO (DEVSIX-2064) Cannot retrieve NotoSansCJK-Regular
            RunTest("fontFaceTtcTest");
        }

        [NUnit.Framework.Test]
        public virtual void FontFaceWoff2SimpleTest() {
            RunTest("fontFaceWoff2SimpleTest");
        }

        [NUnit.Framework.Test]
        [LogMessage(SvgLogMessageConstant.UNABLE_TO_RETRIEVE_FONT)]
        public virtual void FontFaceWoff2TtcTest() {
            //TODO (DEVSIX-2064) Cannot retrieve NotoSansCJK-Regular
            RunTest("fontFaceWoff2TtcTest");
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest01() {
            //TODO(DEVSIX-5755): In w3c test suite this font is labeled as invalid though it correctly parsers both in browser and iText
            //See BlocksMetadataPadding001Test in io for decompression details
            RunTest("w3cProblemTest01");
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest02() {
            try {
                RunTest("w3cProblemTest02");
            }
            catch (OverflowException) {
                return;
            }
            iText.Test.JUnitAssertions.Fail<Object>("In w3c test suite this font is labeled as invalid, " + "so the invalid negative value is expected while creating a glyph."
                );
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest03() {
            //TODO(DEVSIX-5756): silently omitted, decompression should fail.
            //See HeaderFlavor001Test in io for decompression details
            RunTest("w3cProblemTest03");
        }

        [NUnit.Framework.Test]
        [LogMessage(iText.IO.Logs.IoLogMessageConstant.FONT_SUBSET_ISSUE)]
        public virtual void W3cProblemTest04() {
            //TODO(DEVSIX-5756): silently omitted, decompression should fail. Browser loads font but don't draw glyph.
            //See HeaderFlavor002Test in io for decompression details
            //NOTE, iText fails on subsetting as expected.
            RunTest("w3cProblemTest04");
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest05() {
            //TODO(DEVSIX-5755): In w3c test suite this font is labeled as invalid though it correctly parsers both in browser and iText
            //See HeaderReserved001Test in io for decompression details
            RunTest("w3cProblemTest05");
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest06() {
            //TODO(DEVSIX-5755): In w3c test suite this font is labeled as invalid though it correctly parsers both in browser and iText
            //See TabledataHmtxTransform003Test in io for decompression details
            RunTest("w3cProblemTest06");
        }

        [NUnit.Framework.Test]
        public virtual void W3cProblemTest07() {
            try {
                RunTest("w3cProblemTest07");
            }
            catch (OverflowException) {
                return;
            }
            iText.Test.JUnitAssertions.Fail<Object>("In w3c test suite this font is labeled as invalid, " + "so the invalid negative value is expected while creating a glyph."
                );
        }

        [NUnit.Framework.Test]
        public virtual void IncorrectFontNameTest01() {
            RunTest("incorrectFontNameTest01");
        }

        [NUnit.Framework.Test]
        public virtual void IncorrectFontNameTest02() {
            // The result of te test is FAIL. However we consider it to be correct.
            // Although the font-family specified by the paragraph's class doesn't match the one of fontface,
            // font's full name contains specified font-family and iText takes it into account.
            RunTest("incorrectFontNameTest02");
        }

        [NUnit.Framework.Test]
        public virtual void IncorrectFontNameTest03() {
            //Checks that font used in previous two files is correct
            RunTest("incorrectFontNameTest03");
        }

        [NUnit.Framework.Test]
        public virtual void IncorrectFontNameTest04() {
            RunTest("incorrectFontNameTest04");
        }

        [NUnit.Framework.Test]
        [NUnit.Framework.Ignore("DEVSIX-1759 - unicode in font family and different result in dotnet")]
        public virtual void FontFamilyTest01() {
            RunTest("fontFamilyTest01");
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithoutWriterProperties() {
            String fileName = "fontSelectorTest";
            ISvgConverterProperties properties = new SvgConverterProperties().SetFontProvider(new BasicFontProvider())
                .SetMediaDeviceDescription(new MediaDeviceDescription(MediaType.ALL));
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + fileName + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"), properties);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithoutConverterPropertiesAndWriterProperties() {
            String fileName = "resolveFonts_WithoutConverterPropertiesAndWriterProperties";
            String svgFile = "fontSelectorTest";
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"));
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithAllProperties() {
            String fileName = "resolveFonts_WithAllProperties";
            String svgFile = "fontSelectorTest";
            WriterProperties writerprops = new WriterProperties().SetCompressionLevel(0);
            String baseUri = FileUtil.GetParentDirectoryUri(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"));
            ISvgConverterProperties properties = new SvgConverterProperties().SetBaseUri(baseUri).SetFontProvider(new 
                BasicFontProvider()).SetMediaDeviceDescription(new MediaDeviceDescription(MediaType.ALL));
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"), properties, writerprops);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithWriterProperties() {
            String fileName = "resolveFonts_WithWriterProperties";
            String svgFile = "fontSelectorTest";
            WriterProperties writerprops = new WriterProperties().SetCompressionLevel(0);
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"), writerprops);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithConverterPropsAndWriterProps() {
            String fileName = "resolveFonts_WithConverterPropsAndWriterProps";
            String svgFile = "fontSelectorTest";
            WriterProperties writerprops = new WriterProperties().SetCompressionLevel(0);
            String baseUri = FileUtil.GetParentDirectoryUri(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"));
            ISvgConverterProperties properties = new SvgConverterProperties().SetBaseUri(baseUri).SetFontProvider(new 
                BasicFontProvider()).SetMediaDeviceDescription(new MediaDeviceDescription(MediaType.ALL));
            ConvertToSinglePage(FileUtil.GetInputStreamForFile(SOURCE_FOLDER + svgFile + ".svg"), FileUtil.GetFileOutputStream
                (DESTINATION_FOLDER + fileName + ".pdf"), properties, writerprops);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithConverterPropertiesAndEmptyUri() {
            String fileName = "resolveFonts_WithConverterPropertiesAndEmptyUri";
            String svgFile = "fontSelectorTest";
            ISvgConverterProperties properties = new SvgConverterProperties().SetBaseUri("").SetFontProvider(new BasicFontProvider
                ()).SetMediaDeviceDescription(new MediaDeviceDescription(MediaType.ALL));
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"), properties);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsWithConverterPropertiesAndNullUri() {
            String fileName = "resolveFonts_WithConverterPropertiesAndNullUri";
            String svgFile = "fontSelectorTest";
            ISvgConverterProperties properties = new SvgConverterProperties().SetBaseUri(null).SetFontProvider(new BasicFontProvider
                ()).SetMediaDeviceDescription(new MediaDeviceDescription(MediaType.ALL));
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + svgFile + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"), properties);
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        [NUnit.Framework.Test]
        public virtual void ResolveFontsDefaultUri() {
            String fileName = "fontSelectorTest02";
            ConvertToSinglePage(new FileInfo(SOURCE_FOLDER + fileName + ".svg"), new FileInfo(DESTINATION_FOLDER + fileName
                 + ".pdf"));
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }

        private void RunTest(String fileName) {
            Convert(SOURCE_FOLDER + fileName + ".svg", DESTINATION_FOLDER + fileName + ".pdf");
            Compare(fileName, SOURCE_FOLDER, DESTINATION_FOLDER);
        }
    }
}
