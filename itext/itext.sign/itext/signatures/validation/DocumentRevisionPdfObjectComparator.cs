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
using System.Linq;
using iText.Commons.Datastructures;
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Kernel.Pdf;
using iText.Signatures.Validation.Report;

namespace iText.Signatures.Validation {
//\cond DO_NOT_DOCUMENT
    /// <summary>
    /// Utility class for comparing PDF objects, used in
    /// <see cref="DocumentRevisionsValidator"/>.
    /// </summary>
    internal sealed class DocumentRevisionPdfObjectComparator {
        private DocumentRevisionPdfObjectComparator() {
        }

//\cond DO_NOT_DOCUMENT
        //Empty constructor used to avoid instantiation of utility class
        internal static bool IsSameReference(PdfIndirectReference indirectReference1, PdfIndirectReference indirectReference2
            ) {
            if (indirectReference1 == null || indirectReference2 == null) {
                return false;
            }
            return indirectReference1.GetObjNumber() == indirectReference2.GetObjNumber() && indirectReference1.GetGenNumber
                () == indirectReference2.GetGenNumber();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool ComparePdfObjects(PdfObject pdfObject1, PdfObject pdfObject2, DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects
             usuallyModifiedObjects) {
            return ComparePdfObjects(pdfObject1, pdfObject2, new IdentityDictionary<PdfObject, PdfObject>(), usuallyModifiedObjects
                );
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool IsMaxGenerationObject(PdfIndirectReference indirectReference) {
            return indirectReference.GetObjNumber() == 0 && indirectReference.GetGenNumber() == PdfXrefTable.MAX_GENERATION;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool ComparePdfDictionaries(PdfDictionary dictionary1, PdfDictionary dictionary2, IDictionary
            <PdfObject, PdfObject> visitedObjects, DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects
            ) {
            ICollection<KeyValuePair<PdfName, PdfObject>> entrySet1 = dictionary1.EntrySet();
            ICollection<KeyValuePair<PdfName, PdfObject>> entrySet2 = dictionary2.EntrySet();
            if (entrySet1.Count != entrySet2.Count) {
                return false;
            }
            foreach (KeyValuePair<PdfName, PdfObject> entry1 in entrySet1) {
                if (!entrySet2.Any((entry2) => entry2.Key.Equals(entry1.Key) && ComparePdfObjects(entry2.Value, entry1.Value
                    , visitedObjects, usuallyModifiedObjects))) {
                    return false;
                }
            }
            return true;
        }
//\endcond

        private static bool ComparePdfObjects(PdfObject pdfObject1, PdfObject pdfObject2, IDictionary<PdfObject, PdfObject
            > visitedObjects, DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects) {
            if (Object.Equals(pdfObject1, pdfObject2)) {
                return true;
            }
            if (pdfObject1 == null || pdfObject2 == null) {
                return false;
            }
            if (pdfObject1.GetType() != pdfObject2.GetType()) {
                return false;
            }
            PdfObject visitedObject = visitedObjects.Get(pdfObject1);
            if (visitedObject != null) {
                return visitedObject == pdfObject2;
            }
            visitedObjects.Put(pdfObject1, pdfObject2);
            if (AreContainedInSets(pdfObject1, pdfObject2, usuallyModifiedObjects.GetReferenceComparedObjects())) {
                // These two objects are expected to not be completely equal, we check them independently.
                // However, we still need to make sure those are same instances.
                return IsSameReference(pdfObject1.GetIndirectReference(), pdfObject2.GetIndirectReference());
            }
            if (AreContainedInSets(pdfObject1, pdfObject2, usuallyModifiedObjects.GetStructTreeElements())) {
                // These two objects are expected to not be completely equal, but they can't be simply skipped either,
                // since the same objects might be reused in a context, in which such modifications are not allowed.
                // We make sure those are same instances and compare them as structure elements.
                return IsSameReference(pdfObject1.GetIndirectReference(), pdfObject2.GetIndirectReference()) && CompareStructTreeElements
                    ((PdfDictionary)pdfObject1, (PdfDictionary)pdfObject2, usuallyModifiedObjects);
            }
            // We don't allow objects to change from being direct to indirect and vice versa.
            // Acrobat allows it, but such change can invalidate the document.
            if (pdfObject1.GetIndirectReference() == null ^ pdfObject2.GetIndirectReference() == null) {
                return false;
            }
            switch (pdfObject1.GetObjectType()) {
                case PdfObject.BOOLEAN:
                case PdfObject.NAME:
                case PdfObject.NULL:
                case PdfObject.LITERAL:
                case PdfObject.NUMBER:
                case PdfObject.STRING: {
                    return pdfObject1.Equals(pdfObject2);
                }

                case PdfObject.INDIRECT_REFERENCE: {
                    return ComparePdfObjects(((PdfIndirectReference)pdfObject1).GetRefersTo(), ((PdfIndirectReference)pdfObject2
                        ).GetRefersTo(), visitedObjects, usuallyModifiedObjects);
                }

                case PdfObject.ARRAY: {
                    return ComparePdfArrays((PdfArray)pdfObject1, (PdfArray)pdfObject2, visitedObjects, usuallyModifiedObjects
                        );
                }

                case PdfObject.DICTIONARY: {
                    return ComparePdfDictionaries((PdfDictionary)pdfObject1, (PdfDictionary)pdfObject2, visitedObjects, usuallyModifiedObjects
                        );
                }

                case PdfObject.STREAM: {
                    return ComparePdfStreams((PdfStream)pdfObject1, (PdfStream)pdfObject2, visitedObjects, usuallyModifiedObjects
                        );
                }

                default: {
                    return false;
                }
            }
        }

        private static bool ComparePdfArrays(PdfArray array1, PdfArray array2, IDictionary<PdfObject, PdfObject> visitedObjects
            , DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects) {
            if (array1.Size() != array2.Size()) {
                return false;
            }
            for (int i = 0; i < array1.Size(); i++) {
                if (!ComparePdfObjects(array1.Get(i), array2.Get(i), visitedObjects, usuallyModifiedObjects)) {
                    return false;
                }
            }
            return true;
        }

        private static bool ComparePdfStreams(PdfStream stream1, PdfStream stream2, IDictionary<PdfObject, PdfObject
            > visitedObjects, DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects) {
            return JavaUtil.ArraysEquals(stream1.GetBytes(false), stream2.GetBytes(false)) && ComparePdfDictionaries(stream1
                , stream2, visitedObjects, usuallyModifiedObjects);
        }

        private static bool AreContainedInSets(PdfObject pdfObject1, PdfObject pdfObject2, Tuple2<ICollection<PdfIndirectReference
            >, ICollection<PdfIndirectReference>> sets) {
            return pdfObject1.GetIndirectReference() != null && sets.GetFirst().Any((reference) => IsSameReference(reference
                , pdfObject1.GetIndirectReference())) && pdfObject2.GetIndirectReference() != null && sets.GetSecond()
                .Any((reference) => IsSameReference(reference, pdfObject2.GetIndirectReference()));
        }

        private static bool CompareStructTreeElements(PdfDictionary structElement1, PdfDictionary structElement2, 
            DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects) {
            // Structure element comparison starts new bulk comparison, so already compared structure elements
            // have to be tracked separately. Otherwise, the same structure elements are compared over and over again,
            // which can take exponential time or never end in case of cycles.
            PdfIndirectReference reference = structElement1.GetIndirectReference();
            IDictionary<PdfIndirectReference, bool?> comparisonResults = usuallyModifiedObjects.GetStructTreeElementsResults
                ();
            bool? knownResult = comparisonResults.Get(reference);
            if (knownResult != null) {
                return (bool)(bool)knownResult;
            }
            // While the structure element is being compared, it is considered to be equal.
            // The actual result is going to be calculated by the comparison, which is already in progress.
            comparisonResults.Put(reference, true);
            // The result is reported by the bulk comparison, which encountered this structure element.
            bool result = CompareStructTreeElements(structElement1, structElement2, usuallyModifiedObjects, new ValidationReport
                ());
            comparisonResults.Put(reference, result);
            return result;
        }

//\cond DO_NOT_DOCUMENT
        internal static bool CompareStructTreeElements(PdfDictionary previousStructElement, PdfDictionary currentStructElement
            , DocumentRevisionPdfObjectComparator.UsuallyModifiedObjects usuallyModifiedObjects, ValidationReport 
            report) {
            PdfDictionary previousStructElementCopy = new PdfDictionary(previousStructElement);
            previousStructElementCopy.Remove(PdfName.K);
            previousStructElementCopy.Remove(PdfName.P);
            previousStructElementCopy.Remove(PdfName.Ref);
            previousStructElementCopy.Remove(PdfName.Pg);
            PdfDictionary currentStructElementCopy = new PdfDictionary(currentStructElement);
            currentStructElementCopy.Remove(PdfName.K);
            currentStructElementCopy.Remove(PdfName.P);
            currentStructElementCopy.Remove(PdfName.Ref);
            currentStructElementCopy.Remove(PdfName.Pg);
            if (!ComparePdfObjects(previousStructElementCopy, currentStructElementCopy, usuallyModifiedObjects)) {
                report.AddReportItem(new ReportItem(DocumentRevisionsValidator.DOC_MDP_CHECK, DocumentRevisionsValidator.STRUCT_TREE_ELEMENT_MODIFIED
                    , ReportItem.ReportItemStatus.INVALID));
                return false;
            }
            return CompareIndirectReferencesObjNums(previousStructElement.Get(PdfName.P), currentStructElement.Get(PdfName
                .P), report, "Struct tree element parent entry") && CompareIndirectReferencesObjNums(previousStructElement
                .Get(PdfName.Ref), currentStructElement.Get(PdfName.Ref), report, "Struct tree element ref entry") && 
                CompareIndirectReferencesObjNums(previousStructElement.Get(PdfName.Pg), currentStructElement.Get(PdfName
                .Pg), report, "Struct tree element page entry");
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool CompareIndirectReferencesObjNums(PdfObject prevObj, PdfObject currObj, ValidationReport
             report, String type) {
            if (prevObj == null ^ currObj == null) {
                return false;
            }
            if (prevObj == null) {
                return true;
            }
            PdfIndirectReference prevObjRef = prevObj.GetIndirectReference();
            PdfIndirectReference currObjRef = currObj.GetIndirectReference();
            if (prevObjRef == null || currObjRef == null) {
                if (report != null) {
                    report.AddReportItem(new ReportItem(DocumentRevisionsValidator.DOC_MDP_CHECK, MessageFormatUtil.Format(DocumentRevisionsValidator
                        .DIRECT_OBJECT, type), ReportItem.ReportItemStatus.INVALID));
                }
                return false;
            }
            return iText.Signatures.Validation.DocumentRevisionPdfObjectComparator.IsSameReference(prevObjRef, currObjRef
                );
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal sealed class UsuallyModifiedObjects {
            private readonly Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference>> referenceComparedObjects;

            private readonly Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference>> structTreeElements;

            private readonly IDictionary<PdfIndirectReference, bool?> structTreeElementsResults = new Dictionary<PdfIndirectReference
                , bool?>();

//\cond DO_NOT_DOCUMENT
            internal UsuallyModifiedObjects(Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference
                >> referenceComparedObjects, Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference
                >> structTreeElements) {
                this.referenceComparedObjects = referenceComparedObjects;
                this.structTreeElements = structTreeElements;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference>> GetReferenceComparedObjects
                () {
                return referenceComparedObjects;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Tuple2<ICollection<PdfIndirectReference>, ICollection<PdfIndirectReference>> GetStructTreeElements
                () {
                return structTreeElements;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal IDictionary<PdfIndirectReference, bool?> GetStructTreeElementsResults() {
                return structTreeElementsResults;
            }
//\endcond
        }
//\endcond
    }
//\endcond
}
