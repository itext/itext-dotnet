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
using iText.IO.Source;
using iText.Kernel.Logs;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Kernel.Pdf.Layer {
    [NUnit.Framework.Category("UnitTest")]
    public class PdfOCPropertiesOrderCycleTest : ExtendedITextTest {
        [NUnit.Framework.Test]
        public virtual void NestedFoldersWithSameTitleTest() {
            byte[] docBytes = CreateDocWithNestedTitles("ocg", "B", "A", "B");
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[[B, [A, [B, ocg]]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void SameTitleFolderDeepInHierarchyTest() {
            byte[] docBytes = CreateDocWithNestedTitles("ocg", "B", "A", "C", "B");
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[[B, [A, [C, [B, ocg]]]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void LaterSameTitleFolderJoinsFirstFolderTest() {
            // /Order [ ["B" ["A" ["B" x]]] ["B" y] ]: the inner "B" becomes a separate folder, but the second
            // top-level "B" must still be merged into the first top-level "B", not into the inner one
            byte[] docBytes = CreateDocument((document) => {
                PdfLayer outerB = PdfLayer.CreateTitle("B", document);
                PdfLayer a = PdfLayer.CreateTitle("A", document);
                PdfLayer innerB = PdfLayer.CreateTitle("B", document);
                outerB.AddChild(a);
                a.AddChild(innerB);
                innerB.AddChild(new PdfLayer("x", document));
                PdfLayer secondB = PdfLayer.CreateTitle("B", document);
                secondB.AddChild(new PdfLayer("y", document));
            }
            );
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[[B, [A, [B, x]], y]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void RepeatedNestedSameTitleFolderIsReusedTest() {
            // /Order [ ["B" ["A" ["B" x]]] ["B" ["A" ["B" y]]] ]: the second inner "B" must join the first inner "B"
            // under the same parent instead of creating one more folder with the same title next to it
            byte[] docBytes = CreateDocument((document) => {
                foreach (String ocgName in new String[] { "x", "y" }) {
                    PdfLayer outerB = PdfLayer.CreateTitle("B", document);
                    PdfLayer a = PdfLayer.CreateTitle("A", document);
                    PdfLayer innerB = PdfLayer.CreateTitle("B", document);
                    outerB.AddChild(a);
                    a.AddChild(innerB);
                    innerB.AddChild(new PdfLayer(ocgName, document));
                }
            }
            );
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[[B, [A, [B, x, y]]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void SameTitleFolderIsAncestorViaSecondParentTest() {
            // /Order [ ["A" ["C" p]] ["B" ["C" ["B" q]]] ]: folder "C" is shared by "A" and "B". The inner "B"
            // is an ancestor of "C" only via its second parent, so it must still become a separate folder
            byte[] docBytes;
            using (ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
                using (PdfDocument document = new PdfDocument(new PdfWriter(outputStream))) {
                    PdfDictionary p = CreateOcg("p", document);
                    PdfDictionary q = CreateOcg("q", document);
                    PdfArray orderArray = new PdfArray();
                    orderArray.Add(CreateTitleArray("A", CreateTitleArray("C", p)));
                    orderArray.Add(CreateTitleArray("B", CreateTitleArray("C", CreateTitleArray("B", q))));
                    PutOcProperties(document, orderArray, p, q);
                }
                docBytes = outputStream.ToArray();
            }
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[[A, [C, p, [B, q]]], [B, [C, p, [B, q]]]]", DescribeOrder(GetOrder(resultDoc
                    )));
            }
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.LAYER_HIERARCHY_CYCLE_SKIPPED)]
        public virtual void OrderArrayOcgCycleTest() {
            // /Order [ ocgA [ ocgB [ ocgA ] ] ]: ocgA would become its own grandchild
            byte[] docBytes;
            using (ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
                using (PdfDocument document = new PdfDocument(new PdfWriter(outputStream))) {
                    PdfDictionary ocgA = CreateOcg("A", document);
                    PdfDictionary ocgB = CreateOcg("B", document);
                    PdfArray innerKids = new PdfArray();
                    innerKids.Add(ocgA);
                    PdfArray kids = new PdfArray();
                    kids.Add(ocgB);
                    kids.Add(innerKids);
                    PdfArray orderArray = new PdfArray();
                    orderArray.Add(ocgA);
                    orderArray.Add(kids);
                    PutOcProperties(document, orderArray, ocgA, ocgB);
                }
                docBytes = outputStream.ToArray();
            }
            byte[] resultBytes = RegenerateOcProperties(docBytes);
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(resultBytes)))) {
                NUnit.Framework.Assert.AreEqual("[A, [B]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.LAYER_HIERARCHY_CYCLE_SKIPPED)]
        public virtual void LayerCycleCreatedViaApiTest() {
            byte[] docBytes = CreateDocument((document) => {
                PdfLayer root = new PdfLayer("root", document);
                PdfLayer x = new PdfLayer("x", document);
                PdfLayer y = new PdfLayer("y", document);
                root.AddChild(x);
                x.AddChild(y);
                y.AddChild(x);
            }
            );
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(docBytes)))) {
                NUnit.Framework.Assert.AreEqual("[root, [x, [y]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void LayerSharedByTwoParentsIsNotCycleTest() {
            // z is reached via both x and y, which must not be treated as a cycle (no warning is expected)
            byte[] docBytes = CreateDocument((document) => {
                PdfLayer root = new PdfLayer("root", document);
                PdfLayer x = new PdfLayer("x", document);
                PdfLayer y = new PdfLayer("y", document);
                PdfLayer z = new PdfLayer("z", document);
                root.AddChild(x);
                root.AddChild(y);
                x.AddChild(z);
                y.AddChild(z);
            }
            );
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(docBytes)))) {
                NUnit.Framework.Assert.AreEqual("[root, [x, [z], y, [z]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        [NUnit.Framework.Test]
        public virtual void MergeDocumentsWithSwappedFolderTitlesTest() {
            // First document has folders A > B, the second one B > A. Each one is fine on its own.
            byte[] firstDoc = CreateDocWithNestedTitles("ocg1", "A", "B");
            byte[] secondDoc = CreateDocWithNestedTitles("ocg2", "B", "A");
            byte[] mergedBytes;
            using (ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
                using (PdfDocument merged = new PdfDocument(new PdfWriter(outputStream))) {
                    using (PdfDocument first = new PdfDocument(new PdfReader(new MemoryStream(firstDoc)))) {
                        using (PdfDocument second = new PdfDocument(new PdfReader(new MemoryStream(secondDoc)))) {
                            first.CopyPagesTo(1, first.GetNumberOfPages(), merged);
                            second.CopyPagesTo(1, second.GetNumberOfPages(), merged);
                        }
                    }
                }
                mergedBytes = outputStream.ToArray();
            }
            using (PdfDocument resultDoc = new PdfDocument(new PdfReader(new MemoryStream(mergedBytes)))) {
                PdfArray ocgs = resultDoc.GetCatalog().GetPdfObject().GetAsDictionary(PdfName.OCProperties).GetAsArray(PdfName
                    .OCGs);
                NUnit.Framework.Assert.AreEqual(2, ocgs.Size());
                // Folders with the same title are shared, the folder which would be its own ancestor is separate
                NUnit.Framework.Assert.AreEqual("[[A, [B, ocg1, [A, ocg2]]]]", DescribeOrder(GetOrder(resultDoc)));
            }
        }

        private static byte[] CreateDocument(Action<PdfDocument> layersCreator) {
            using (ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
                using (PdfDocument document = new PdfDocument(new PdfWriter(outputStream))) {
                    layersCreator(document);
                }
                return outputStream.ToArray();
            }
        }

        private static byte[] CreateDocWithNestedTitles(String ocgName, params String[] titles) {
            return CreateDocument((document) => {
                PdfLayer parent = null;
                foreach (String title in titles) {
                    PdfLayer titleLayer = PdfLayer.CreateTitle(title, document);
                    if (parent != null) {
                        parent.AddChild(titleLayer);
                    }
                    parent = titleLayer;
                }
                PdfLayer ocg = new PdfLayer(ocgName, document);
                if (parent != null) {
                    parent.AddChild(ocg);
                }
                PdfCanvas canvas = new PdfCanvas(document.AddNewPage());
                canvas.BeginLayer(ocg);
                canvas.Rectangle(100, 100, 100, 100).Fill();
                canvas.EndLayer();
            }
            );
        }

        private static byte[] RegenerateOcProperties(byte[] docBytes) {
            using (ByteArrayOutputStream outputStream = new ByteArrayOutputStream()) {
                using (PdfDocument document = new PdfDocument(new PdfReader(new MemoryStream(docBytes)), new PdfWriter(outputStream
                    ))) {
                    // Forces /OCProperties to be regenerated from PdfOCProperties on close
                    document.GetCatalog().GetOCProperties(false);
                }
                return outputStream.ToArray();
            }
        }

        private static PdfArray GetOrder(PdfDocument document) {
            return document.GetCatalog().GetPdfObject().GetAsDictionary(PdfName.OCProperties).GetAsDictionary(PdfName.
                D).GetAsArray(PdfName.Order);
        }

        // Describes /Order array as a string, where folder titles and OCG names are written as is.
        private static String DescribeOrder(PdfArray order) {
            IList<String> items = new List<String>();
            for (int i = 0; i < order.Size(); i++) {
                PdfObject item = order.Get(i);
                if (item.GetObjectType() == PdfObject.STRING) {
                    items.Add(((PdfString)item).ToUnicodeString());
                }
                else {
                    if (item.GetObjectType() == PdfObject.ARRAY) {
                        items.Add(DescribeOrder((PdfArray)item));
                    }
                    else {
                        if (item.GetObjectType() == PdfObject.DICTIONARY) {
                            items.Add(((PdfDictionary)item).GetAsString(PdfName.Name).ToUnicodeString());
                        }
                    }
                }
            }
            return "[" + String.Join(", ", items) + "]";
        }

        private static PdfDictionary CreateOcg(String name, PdfDocument document) {
            PdfDictionary ocg = new PdfDictionary();
            ocg.Put(PdfName.Name, new PdfString(name));
            ocg.Put(PdfName.Type, PdfName.OCG);
            ocg.MakeIndirect(document);
            return ocg;
        }

        private static PdfArray CreateTitleArray(String title, params PdfObject[] items) {
            PdfArray array = new PdfArray();
            array.Add(new PdfString(title));
            foreach (PdfObject item in items) {
                array.Add(item);
            }
            return array;
        }

        private static void PutOcProperties(PdfDocument document, PdfArray orderArray, params PdfDictionary[] ocgs
            ) {
            PdfDictionary dDictionary = new PdfDictionary();
            dDictionary.Put(PdfName.Order, orderArray);
            PdfArray ocgArray = new PdfArray();
            foreach (PdfDictionary ocg in ocgs) {
                ocgArray.Add(ocg);
            }
            PdfDictionary ocPropertiesDic = new PdfDictionary();
            ocPropertiesDic.Put(PdfName.D, dDictionary);
            ocPropertiesDic.Put(PdfName.OCGs, ocgArray);
            ocPropertiesDic.MakeIndirect(document);
            document.GetCatalog().GetPdfObject().Put(PdfName.OCProperties, ocPropertiesDic);
        }
    }
}
