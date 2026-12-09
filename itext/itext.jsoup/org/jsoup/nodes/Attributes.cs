/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using System.Text;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Parser;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>The attributes of an Element.</summary>
    /// <remarks>
    /// The attributes of an Element.
    /// <para />
    /// During parsing, attributes in with the same name in an element are deduplicated, according to the configured parser's
    /// attribute case-sensitive setting. It is possible to have duplicate attributes subsequently if
    /// <see cref="Add(System.String, System.String)"/>
    /// vs
    /// <see cref="Put(System.String, System.String)"/>
    /// is used.
    /// 
    /// <para />
    /// Attribute name and value comparisons are generally <b>case sensitive</b>. By default for HTML, attribute names are
    /// normalized to lower-case on parsing. That means you should use lower-case strings when referring to attributes by
    /// name.
    /// 
    /// </remarks>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class Attributes : IEnumerable<Org.Jsoup.Nodes.Attribute>
#if !NETSTANDARD2_0
 , ICloneable
#endif
 {
//\cond DO_NOT_DOCUMENT
        // The Attributes object is only created on the first use of an attribute; the Element will just have a null
        // Attribute slot otherwise
        internal const char InternalPrefix = '/';
//\endcond

        // Indicates an internal key. Can't be set via HTML. (It could be set via accessor, but not too worried about that. Suppressed from list, iter, size.)
        protected internal const String dataPrefix = "data-";

        // data attributes
        private const String EmptyString = "";

        // manages the key/val arrays
        private const int InitialCapacity = 3;

        // sampling found mean count when attrs present = 1.49; 1.08 overall. 2.6:1 don't have any attrs.
        private const int GrowthFactor = 2;

//\cond DO_NOT_DOCUMENT
        internal const int NotFound = -1;
//\endcond

//\cond DO_NOT_DOCUMENT
        // the number of instance fields is kept as low as possible giving an object size of 24 bytes
        internal int size = 0;
//\endcond

//\cond DO_NOT_DOCUMENT
        // number of slots used (not total capacity, which is keys.length). Package visible for actual size (incl internal)
        internal String[] keys = (String[])new String[InitialCapacity];
//\endcond

//\cond DO_NOT_DOCUMENT
        // keys is not null, but contents may be. Same for vals
        internal Object[] vals = (Object[])new Object[InitialCapacity];
//\endcond

        // Genericish: all non-internal attribute values must be Strings and are cast on access.
        // todo - make keys iterable without creating Attribute objects
        // check there's room for more
        private void CheckCapacity(int minNewSize) {
            Validate.IsTrue(minNewSize >= size);
            int curCap = keys.Length;
            if (curCap >= minNewSize) {
                return;
            }
            int newCap = curCap >= InitialCapacity ? size * GrowthFactor : InitialCapacity;
            if (minNewSize > newCap) {
                newCap = minNewSize;
            }
            keys = JavaArrays.CopyOf(keys, newCap);
            vals = JavaArrays.CopyOf(vals, newCap);
        }

//\cond DO_NOT_DOCUMENT
        internal virtual int IndexOfKey(String key) {
            Validate.NotNull(key);
            for (int i = 0; i < size; i++) {
                if (key.Equals(keys[i])) {
                    return i;
                }
            }
            return NotFound;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Finds a visible attribute's range index, skipping internal metadata slots.</summary>
        internal virtual int VisibleIndexOfKey(String key) {
            Validate.NotNull(key);
            int visible = 0;
            for (int i = 0; i < size; i++) {
                String attrKey = keys[i];
                if (IsInternalKey(attrKey)) {
                    continue;
                }
                if (key.Equals(attrKey)) {
                    return visible;
                }
                visible++;
            }
            return NotFound;
        }
//\endcond

        /// <summary>Maps an attribute array slot to the matching visible attribute index.</summary>
        private int VisibleIndex(int index) {
            int visible = 0;
            for (int i = 0; i < index; i++) {
                if (!IsInternalKey((String)keys[i])) {
                    visible++;
                }
            }
            return visible;
        }

        private int IndexOfKeyIgnoreCase(String key) {
            Validate.NotNull(key);
            for (int i = 0; i < size; i++) {
                if (iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(key, keys[i])) {
                    return i;
                }
            }
            return NotFound;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Boolean attributes have null values, and internal attributes may hold arbitrary objects; return empty for either.
        ///     </summary>
        internal static String CheckNotNull(Object val) {
            return val is String ? (String)val : EmptyString;
        }
//\endcond

        /// <summary>Get an attribute value by key.</summary>
        /// <param name="key">the (case-sensitive) attribute key</param>
        /// <returns>the attribute value if set; or empty string if not set (or a boolean attribute).</returns>
        /// <seealso cref="HasKey(System.String)"/>
        public virtual String Get(String key) {
            int i = IndexOfKey(key);
            return i == NotFound ? EmptyString : CheckNotNull(vals[i]);
        }

        /// <summary>Get an Attribute by key.</summary>
        /// <remarks>
        /// Get an Attribute by key. The Attribute will remain connected to these Attributes, so changes made via
        /// <see cref="Attribute.SetKey(System.String)"/>
        /// ,
        /// <see cref="Attribute.SetValue(System.String)"/>
        /// etc will cascade back to these Attributes and
        /// their owning Element.
        /// </remarks>
        /// <param name="key">the (case-sensitive) attribute key</param>
        /// <returns>the Attribute for this key, or null if not present.</returns>
        /// <since>1.17.2</since>
        public virtual Org.Jsoup.Nodes.Attribute Attribute(String key) {
            int i = IndexOfKey(key);
            return i == NotFound ? null : new Org.Jsoup.Nodes.Attribute(key, CheckNotNull(vals[i]), this);
        }

        /// <summary>Get an attribute's value by case-insensitive key</summary>
        /// <param name="key">the attribute name</param>
        /// <returns>the first matching attribute value if set; or empty string if not set (ora boolean attribute).</returns>
        public virtual String GetIgnoreCase(String key) {
            int i = IndexOfKeyIgnoreCase(key);
            return i == NotFound ? EmptyString : CheckNotNull(vals[i]);
        }

        /// <summary>Adds a new attribute.</summary>
        /// <remarks>Adds a new attribute. Will produce duplicates if the key already exists.</remarks>
        /// <seealso cref="Put(System.String, System.String)"/>
        public virtual Org.Jsoup.Nodes.Attributes Add(String key, String value) {
            AddObject(key, value);
            return this;
        }

        private void AddObject(String key, Object value) {
            CheckCapacity(size + 1);
            keys[size] = (String)key;
            vals[size] = value;
            size++;
        }

        /// <summary>Set a new attribute, or replace an existing one by key.</summary>
        /// <param name="key">case sensitive attribute key (not null)</param>
        /// <param name="value">attribute value (which can be null, to set a true boolean attribute)</param>
        /// <returns>these attributes, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Attributes Put(String key, String value) {
            Validate.NotNull(key);
            int i = IndexOfKey(key);
            if (i != NotFound) {
                vals[i] = value;
            }
            else {
                AddObject(key, value);
            }
            return this;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Get the map holding any user-data associated with these Attributes.</summary>
        /// <remarks>
        /// Get the map holding any user-data associated with these Attributes. Will be created empty on first use. Held as
        /// an internal attribute, not a field member, to reduce the memory footprint of Attributes when not used. Can hold
        /// arbitrary objects; use for connecting W3C nodes to Elements, etc.
        /// </remarks>
        /// <returns>the map holding user-data</returns>
        internal virtual IDictionary<String, Object> UserData() {
            IDictionary<String, Object> userData;
            int i = IndexOfKey(SharedConstants.UserDataKey);
            if (i == NotFound) {
                userData = new JavaDictionary<String, Object>();
                AddObject(SharedConstants.UserDataKey, userData);
            }
            else {
                userData = (IDictionary<String, Object>)vals[i];
            }
            System.Diagnostics.Debug.Assert(userData != null);
            return userData;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Check if these attributes have any user data associated with them.</summary>
        internal virtual bool HasUserData() {
            return HasKey(SharedConstants.UserDataKey);
        }
//\endcond

        /// <summary>Get an arbitrary user-data object by key.</summary>
        /// <param name="key">case-sensitive key to the object.</param>
        /// <returns>
        /// the object associated to this key, or
        /// <see langword="null"/>
        /// if not found.
        /// </returns>
        /// <seealso cref="UserData(System.String, System.Object)"/>
        /// <since>1.17.1</since>
        public virtual Object UserData(String key) {
            Validate.NotNull(key);
            if (!HasUserData()) {
                return null;
            }
            // no user data exists
            IDictionary<String, Object> userData = UserData();
            return iText.Sharpen.Runtime.JavaMap.Get(userData, key);
        }

        /// <summary>Set an arbitrary user-data object by key.</summary>
        /// <remarks>Set an arbitrary user-data object by key. Will be treated as an internal attribute, so will not be emitted in HTML.
        ///     </remarks>
        /// <param name="key">case-sensitive key</param>
        /// <param name="value">
        /// object value. Providing a
        /// <see langword="null"/>
        /// value has the effect of removing the key from the userData map.
        /// </param>
        /// <returns>these attributes</returns>
        /// <seealso cref="UserData(System.String)"/>
        /// <since>1.17.1</since>
        public virtual Org.Jsoup.Nodes.Attributes UserData(String key, Object value) {
            Validate.NotNull(key);
            if (value == null && !HasKey(SharedConstants.UserDataKey)) {
                return this;
            }
            // no user data exists, so short-circuit
            IDictionary<String, Object> userData = UserData();
            if (value == null) {
                iText.Sharpen.Runtime.JavaMap.Remove(userData, key);
            }
            else {
                iText.Sharpen.Runtime.JavaMap.Put(userData, key, value);
            }
            return this;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets the range spans, if source tracking was used.</summary>
        internal virtual Range.Spans Spans() {
            int i = IndexOfKey(SharedConstants.RangeSpansKey);
            return i == NotFound ? null : (Range.Spans)vals[i];
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Gets or creates the range spans for this attributes object.</summary>
        internal virtual Range.Spans EnsureSpans() {
            Range.Spans rangeSpans = Spans();
            if (rangeSpans == null) {
                rangeSpans = new Range.Spans();
                AddObject(SharedConstants.RangeSpansKey, rangeSpans);
            }
            return rangeSpans;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Sets the range spans when expanding compact leaf storage.</summary>
        internal virtual void PutSpans(Range.Spans rangeSpans) {
            int i = IndexOfKey(SharedConstants.RangeSpansKey);
            if (i == NotFound) {
                AddObject(SharedConstants.RangeSpansKey, rangeSpans);
            }
            else {
                vals[i] = rangeSpans;
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void PutIgnoreCase(String key, String value) {
            int i = IndexOfKeyIgnoreCase(key);
            if (i != NotFound) {
                vals[i] = value;
                String old = keys[i];
                System.Diagnostics.Debug.Assert(old != null);
                if (!old.Equals(key)) {
                    // case changed, update
                    keys[i] = (String)key;
                }
            }
            else {
                AddObject(key, value);
            }
        }
//\endcond

        /// <summary>Set a new boolean attribute.</summary>
        /// <remarks>Set a new boolean attribute. Removes the attribute if the value is false.</remarks>
        /// <param name="key">case <b>insensitive</b> attribute key</param>
        /// <param name="value">attribute value</param>
        /// <returns>these attributes, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Attributes Put(String key, bool value) {
            if (value) {
                PutIgnoreCase(key, null);
            }
            else {
                Remove(key);
            }
            return this;
        }

        /// <summary>Set a new attribute, or replace an existing one by key.</summary>
        /// <param name="attribute">attribute with case-sensitive key</param>
        /// <returns>these attributes, for chaining</returns>
        public virtual Org.Jsoup.Nodes.Attributes Put(Org.Jsoup.Nodes.Attribute attribute) {
            Validate.NotNull(attribute);
            Put(attribute.Key, (String)attribute.Value);
            attribute.parent = (Org.Jsoup.Nodes.Attributes)this;
            return this;
        }

        // removes and shifts up
        private void Remove(int index) {
            Validate.IsFalse(index >= size);
            Range.Spans rangeSpans = Spans();
            // Source ranges are stored by visible attribute index; internal metadata slots have no matching range record.
            if (rangeSpans != null && !IsInternalKey((String)keys[index])) {
                rangeSpans.RemoveAttributeRange(VisibleIndex(index));
            }
            int shifted = size - index - 1;
            if (shifted > 0) {
                Array.Copy(keys, index + 1, keys, index, shifted);
                Array.Copy(vals, index + 1, vals, index, shifted);
            }
            size--;
            keys[size] = null;
            // release hold
            vals[size] = null;
        }

        /// <summary>Remove an attribute by key.</summary>
        /// <remarks>Remove an attribute by key. <b>Case sensitive.</b></remarks>
        /// <param name="key">attribute key to remove</param>
        public virtual void Remove(String key) {
            int i = IndexOfKey(key);
            if (i != NotFound) {
                Remove(i);
            }
        }

        /// <summary>Remove an attribute by key.</summary>
        /// <remarks>Remove an attribute by key. <b>Case insensitive.</b></remarks>
        /// <param name="key">attribute key to remove</param>
        public virtual void RemoveIgnoreCase(String key) {
            int i = IndexOfKeyIgnoreCase(key);
            if (i != NotFound) {
                Remove(i);
            }
        }

        /// <summary>Tests if these attributes contain an attribute with this key.</summary>
        /// <param name="key">case-sensitive key to check for</param>
        /// <returns>true if key exists, false otherwise</returns>
        public virtual bool HasKey(String key) {
            return IndexOfKey(key) != NotFound;
        }

        /// <summary>Tests if these attributes contain an attribute with this key.</summary>
        /// <param name="key">key to check for</param>
        /// <returns>true if key exists, false otherwise</returns>
        public virtual bool HasKeyIgnoreCase(String key) {
            return IndexOfKeyIgnoreCase(key) != NotFound;
        }

        /// <summary>Check if these attributes contain an attribute with a value for this key.</summary>
        /// <param name="key">key to check for</param>
        /// <returns>true if key exists, and it has a value</returns>
        public virtual bool HasDeclaredValueForKey(String key) {
            int i = IndexOfKey(key);
            return i != NotFound && vals[i] != null;
        }

        /// <summary>Check if these attributes contain an attribute with a value for this key.</summary>
        /// <param name="key">case-insensitive key to check for</param>
        /// <returns>true if key exists, and it has a value</returns>
        public virtual bool HasDeclaredValueForKeyIgnoreCase(String key) {
            int i = IndexOfKeyIgnoreCase(key);
            return i != NotFound && vals[i] != null;
        }

        /// <summary>Get the number of attributes in this set, excluding any internal-only attributes (e.g. user data).
        ///     </summary>
        /// <remarks>
        /// Get the number of attributes in this set, excluding any internal-only attributes (e.g. user data).
        /// <para />Internal attributes are excluded from the
        /// <see cref="Html()"/>
        /// ,
        /// <see cref="AsList()"/>
        /// , and
        /// <see cref="iText.Sharpen.Runtime.JavaCollections.Iterator()"/>
        /// methods.
        /// </remarks>
        /// <returns>size</returns>
        public virtual int Size() {
            if (size == 0) {
                return 0;
            }
            int count = 0;
            for (int i = 0; i < size; i++) {
                if (!IsInternalKey((String)keys[i])) {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Test if this Attributes list is empty.</summary>
        /// <remarks>
        /// Test if this Attributes list is empty.
        /// <para />This does not include internal attributes, such as user data.
        /// </remarks>
        public virtual bool IsEmpty() {
            return Size() == 0;
        }

        /// <summary>Add all the attributes from the incoming set to this set.</summary>
        /// <param name="incoming">attributes to add to these attributes.</param>
        public virtual void AddAll(Org.Jsoup.Nodes.Attributes incoming) {
            int incomingSize = incoming.Size();
            // not adding internal
            if (incomingSize == 0) {
                return;
            }
            CheckCapacity(size + incomingSize);
            bool needsPut = size != 0;
            // if this set is empty, no need to check existing set, so can add() vs put()
            // (and save bashing on the indexOfKey()
            foreach (Org.Jsoup.Nodes.Attribute attr in incoming) {
                if (needsPut) {
                    Put(attr);
                }
                else {
                    AddObject(attr.Key, attr.Value);
                }
            }
        }

        /// <summary>
        /// Get the source ranges (start to end position) in the original input source from which this attribute's <b>name</b>
        /// and <b>value</b> were parsed.
        /// </summary>
        /// <remarks>
        /// Get the source ranges (start to end position) in the original input source from which this attribute's <b>name</b>
        /// and <b>value</b> were parsed.
        /// <para />Position tracking must be enabled before parsing the content.
        /// </remarks>
        /// <param name="key">the attribute name</param>
        /// <returns>
        /// the ranges for the attribute's name and value, or
        /// <c>untracked</c>
        /// if the attribute does not exist or its range
        /// was not tracked.
        /// </returns>
        /// <seealso cref="Org.Jsoup.Parser.Parser.SetTrackPosition(bool)"/>
        /// <seealso cref="Attribute.SourceRange()"/>
        /// <seealso cref="Node.SourceRange()"/>
        /// <seealso cref="Element.EndSourceRange()"/>
        /// <since>1.17.1</since>
        public virtual Org.Jsoup.Nodes.Range.AttributeRange SourceRange(String key) {
            int index = VisibleIndexOfKey(key);
            if (index == NotFound) {
                return Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
            }
            Range.Spans rangeSpans = Spans();
            return rangeSpans != null ? rangeSpans.AttributeRange(index) : Org.Jsoup.Nodes.Range.AttributeRange.UntrackedAttr;
        }

        /// <summary>Deprecated parser-internal source range setup method, retained for source compatibility.</summary>
        /// <remarks>
        /// Deprecated parser-internal source range setup method, retained for source compatibility. Source ranges are normally
        /// produced by enabling parser position tracking before parsing.
        /// </remarks>
        /// <param name="key">the attribute name</param>
        /// <param name="range">the range for the attribute's name and value</param>
        /// <returns>these attributes, for chaining</returns>
        /// <since>1.18.2</since>
        [System.ObsoleteAttribute(@"Use parser position tracking instead. Will be removed in jsoup 1.24.1.")]
        public virtual Org.Jsoup.Nodes.Attributes SourceRange(String key, Org.Jsoup.Nodes.Range.AttributeRange range
            ) {
            Validate.NotNull(key);
            Validate.NotNull(range);
            NodeInternals.AttributeRange(this, key, range);
            return this;
        }

        public virtual JavaIterator<Org.Jsoup.Nodes.Attribute> Iterator() {
            //noinspection ReturnOfInnerClass
            return new _JavaIterator_492(this);
        }

        private sealed class _JavaIterator_492 : JavaIterator<Org.Jsoup.Nodes.Attribute> {
            public _JavaIterator_492(Attributes _enclosing) {
                this._enclosing = _enclosing;
                this.expectedSize = this._enclosing.size;
                this.i = 0;
            }

//\cond DO_NOT_DOCUMENT
            internal int expectedSize;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int i;
//\endcond

            public bool HasNext() {
                this.CheckModified();
                while (this.i < this._enclosing.size) {
                    String key = this._enclosing.keys[this.i];
                    System.Diagnostics.Debug.Assert(key != null);
                    if (Org.Jsoup.Nodes.Attributes.IsInternalKey(key)) {
                        // skip over internal keys
                        this.i++;
                    }
                    else {
                        break;
                    }
                }
                return this.i < this._enclosing.size;
            }

            public Org.Jsoup.Nodes.Attribute Next() {
                this.CheckModified();
                if (this.i >= this._enclosing.size) {
                    throw new NullReferenceException();
                }
                String key = this._enclosing.keys[this.i];
                System.Diagnostics.Debug.Assert(key != null);
                Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute(key, (String)this._enclosing.vals[this.i], 
                    this._enclosing);
                this.i++;
                return attr;
            }

            private void CheckModified() {
                if (this._enclosing.size != this.expectedSize) {
                    throw new InvalidOperationException("Use Iterator#remove() instead to remove attributes while iterating.");
                }
            }

            public void Remove() {
                this._enclosing.Remove(--this.i);
                // next() advanced, so rewind
                this.expectedSize--;
            }

            public void Dispose() {
                
            }
            
            public bool MoveNext() {
                if (!HasNext()) {
                    return false;
                }
                
                Current = Next();
                return true;
            }
            
            public void Reset() {
                throw new System.NotSupportedException();
            }
            
            public Org.Jsoup.Nodes.Attribute Current { get; private set; }
            
            object System.Collections.IEnumerator.Current {
                get { return Current; }
            }

            private readonly Attributes _enclosing;
        }

        /// <summary>Get the attributes as a List, for iteration.</summary>
        /// <returns>a view of the attributes as an unmodifiable List.</returns>
        public virtual IList<Org.Jsoup.Nodes.Attribute> AsList() {
            List<Org.Jsoup.Nodes.Attribute> list = new List<Org.Jsoup.Nodes.Attribute>(size);
            for (int i = 0; i < size; i++) {
                String key = keys[i];
                System.Diagnostics.Debug.Assert(key != null);
                if (IsInternalKey(key)) {
                    continue;
                }
                // skip internal keys
                Org.Jsoup.Nodes.Attribute attr = new Org.Jsoup.Nodes.Attribute(key, (String)vals[i], this);
                iText.Sharpen.Runtime.JavaList.Add(list, attr);
            }
            return iText.Sharpen.Runtime.JavaCollections.UnmodifiableList(list);
        }

        /// <summary>
        /// Retrieves a filtered view of attributes that are HTML5 custom data attributes; that is, attributes with keys
        /// starting with
        /// <c>data-</c>.
        /// </summary>
        /// <returns>map of custom data attributes.</returns>
        public virtual IDictionary<String, String> GetDataset() {
            return new Attributes.Dataset(this);
        }

        /// <summary>Get the HTML representation of these attributes.</summary>
        /// <returns>HTML</returns>
        public virtual String Html() {
            StringBuilder sb = StringUtil.BorrowBuilder();
            Html(QuietAppendable.Wrap(sb), new Document.OutputSettings());
            // output settings a bit funky, but this html() seldom used
            return StringUtil.ReleaseBuilder(sb);
        }

//\cond DO_NOT_DOCUMENT
        internal void Html(QuietAppendable accum, Document.OutputSettings @out) {
            int sz = size;
            Document.OutputSettings.Syntax syntax = @out.GetSyntax();
            ICollection<String> usedKeys = null;
            // avoid allocation for normal serialization
            for (int i = 0; i < sz; i++) {
                String key = keys[i];
                System.Diagnostics.Debug.Assert(key != null);
                if (IsInternalKey(key)) {
                    continue;
                }
                String validated = Org.Jsoup.Nodes.Attribute.GetValidKey(key, syntax);
                if (!validated.Equals(key)) {
                    if (usedKeys == null) {
                        usedKeys = (ICollection<String>)CollectSourceKeys(syntax);
                    }
                    // valid source names win regardless of attribute order
                    // preserve repaired attributes without outputting duplicate names
                    while (!iText.Sharpen.Runtime.JavaSet.Add(usedKeys, ComparisonKey(validated, syntax))) {
                        validated = StringUtil.Concat('_', validated);
                    }
                }
                Org.Jsoup.Nodes.Attribute.HtmlNoValidate(validated, (String)(String)vals[i], accum.Append(' '), @out);
            }
        }
//\endcond

        /// <summary>Collects source keys so repaired names can be made unique without changing valid names.</summary>
        private ICollection<String> CollectSourceKeys(Document.OutputSettings.Syntax syntax) {
            ICollection<String> sourceKeys = new HashSet<String>();
            for (int i = 0; i < size; i++) {
                String key = keys[i];
                System.Diagnostics.Debug.Assert(key != null);
                if (!IsInternalKey(key)) {
                    iText.Sharpen.Runtime.JavaSet.Add(sourceKeys, ComparisonKey(key, syntax));
                }
            }
            return sourceKeys;
        }

        /// <summary>Normalizes a key for the output syntax's case sensitivity.</summary>
        private static String ComparisonKey(String key, Document.OutputSettings.Syntax syntax) {
            return syntax == Document.OutputSettings.Syntax.xml ? key : Normalizer.LowerCase(key);
        }

        /// <summary>Compares keys with the requested case sensitivity.</summary>
        private static bool KeysEqual(String first, String second, bool caseSensitive) {
            return caseSensitive ? first.Equals(second) : iText.Sharpen.Runtime.JavaString.EqualsIgnoreCase(first, second
                );
        }

        public override String ToString() {
            return Html();
        }

        /// <summary>Checks if these attributes are equal to another set of attributes, by comparing the two sets.</summary>
        /// <remarks>
        /// Checks if these attributes are equal to another set of attributes, by comparing the two sets. Note that the order
        /// of the attributes does not impact this equality (as per the Map interface equals()).
        /// </remarks>
        /// <param name="o">attributes to compare with</param>
        /// <returns>if both sets of attributes have the same content</returns>
        public override bool Equals(Object o) {
            if (this == o) {
                return true;
            }
            if (o == null || GetType() != o.GetType()) {
                return false;
            }
            Org.Jsoup.Nodes.Attributes that = (Org.Jsoup.Nodes.Attributes)o;
            if (size != that.size) {
                return false;
            }
            for (int i = 0; i < size; i++) {
                String key = keys[i];
                System.Diagnostics.Debug.Assert(key != null);
                int thatI = that.IndexOfKey(key);
                if (thatI == NotFound || !iText.Sharpen.Runtime.JavaObjects.Equals(vals[i], that.vals[thatI])) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Calculates the hashcode of these attributes, by iterating all attributes and summing their hashcodes.
        ///     </summary>
        /// <returns>calculated hashcode</returns>
        public override int GetHashCode() {
            int result = size;
            result = 31 * result + JavaArrays.HashCode(keys);
            result = 31 * result + JavaArrays.HashCode((Object[])vals);
            return result;
        }

        public virtual Org.Jsoup.Nodes.Attributes Clone() {
            Org.Jsoup.Nodes.Attributes clone = (Org.Jsoup.Nodes.Attributes)MemberwiseClone();
            clone.size = size;
            clone.keys = JavaArrays.CopyOf(keys, size);
            clone.vals = JavaArrays.CopyOf(vals, size);
            // make a copy of the user data map. (Contents are shallow).
            int i = IndexOfKey(SharedConstants.UserDataKey);
            if (i != NotFound) {
                clone.vals[i] = new JavaDictionary<String, Object>((IDictionary<String, Object>)vals[i]);
            }
            // make a copy of the range spans, if present.
            i = IndexOfKey(SharedConstants.RangeSpansKey);
            if (i != NotFound) {
                clone.vals[i] = ((Range.Spans)vals[i]).Copy();
            }
            return clone;
        }


        /// <summary>Internal method.</summary>
        /// <remarks>Internal method. Lowercases all (non-internal) keys.</remarks>
        public virtual void Normalize() {
            for (int i = 0; i < size; i++) {
                System.Diagnostics.Debug.Assert(keys[i] != null);
                String key = keys[i];
                System.Diagnostics.Debug.Assert(key != null);
                if (!IsInternalKey(key)) {
                    keys[i] = (String)Normalizer.LowerCase(key);
                }
            }
        }

        /// <summary>Internal method.</summary>
        /// <remarks>Internal method. Removes duplicate attribute by name. Settings for case sensitivity of key names.
        ///     </remarks>
        /// <param name="settings">case sensitivity</param>
        /// <returns>number of removed dupes</returns>
        public virtual int Deduplicate(ParseSettings settings) {
            if (size == 0) {
                return 0;
            }
            bool preserve = settings.PreserveAttributeCase();
            int dupes = 0;
            for (int i = 0; i < size; i++) {
                String keyI = keys[i];
                System.Diagnostics.Debug.Assert(keyI != null);
                for (int j = i + 1; j < size; j++) {
                    if (KeysEqual(keyI, (String)keys[j], preserve)) {
                        dupes++;
                        Remove(j);
                        j--;
                    }
                }
            }
            return dupes;
        }

        private class Dataset : JavaAbstractMap<String, String> {
            private readonly Org.Jsoup.Nodes.Attributes attributes;

//\cond DO_NOT_DOCUMENT
            internal Dataset(Org.Jsoup.Nodes.Attributes attributes) {
                this.attributes = attributes;
            }
//\endcond

            public override ICollection<KeyValuePair<String, String>> EntrySet() {
                return new Attributes.Dataset.DatasetEntrySet(this);
            }

            public override String Put(String key, String value) {
                String dataKey = DataKey(key);
                String oldValue = attributes.HasKey(dataKey) ? attributes.Get(dataKey) : null;
                attributes.Put(dataKey, (String)value);
                return oldValue;
            }

            private class DatasetEntrySet : JavaAbstractSet<KeyValuePair<String, String>> {
                public override JavaIterator<KeyValuePair<String, String>> Iterator() {
                    return new Attributes.Dataset.DatasetIterator(this._enclosing);
                }

                public override int Count {
                    get {
                        int count = 0;
                        JavaIterator<KeyValuePair<String, String>> iter = new Attributes.Dataset.DatasetIterator(this._enclosing);
                        while (iter.HasNext()) {
                            count++;
                        }
                        return count;
                    }
                }

                internal DatasetEntrySet(Dataset _enclosing) {
                    this._enclosing = _enclosing;
                }

                private readonly Dataset _enclosing;
            }

            private class DatasetIterator : JavaIterator<KeyValuePair<String, String>> {
                private readonly JavaIterator<Org.Jsoup.Nodes.Attribute> attrIter;

                private Org.Jsoup.Nodes.Attribute attr;

                public virtual bool HasNext() {
                    while (this.attrIter.HasNext()) {
                        this.attr = this.attrIter.Next();
                        if (this.attr.IsDataAttribute()) {
                            return true;
                        }
                    }
                    return false;
                }

                public virtual KeyValuePair<String, String> Next() {
                    return new Org.Jsoup.Nodes.Attribute(iText.Sharpen.Runtime.JavaString.SubString(this.attr.Key, Org.Jsoup.Nodes.Attributes
                        .dataPrefix.Length), this.attr.Value);
                }

                public virtual void Remove() {
                    this._enclosing.attributes.Remove(this.attr.Key);
                }

                public void Dispose() {
                    
                }
                
                public bool MoveNext() {
                    if (!HasNext()) {
                        return false;
                    }
                    
                    Current = Next();
                    return true;
                }
                
                public void Reset() {
                    throw new System.NotSupportedException();
                }
                
                public KeyValuePair<String, String> Current { get; private set; }
                
                object System.Collections.IEnumerator.Current {
                    get { return Current; }
                }

                internal DatasetIterator(Dataset _enclosing) {
                    this._enclosing = _enclosing;
                    this.attrIter = iText.Sharpen.Runtime.JavaCollections.Iterator(this._enclosing.attributes);
                }

                private readonly Dataset _enclosing;
            }
        }

        private static String DataKey(String key) {
            return dataPrefix + key;
        }

//\cond DO_NOT_DOCUMENT
        internal static String InternalKey(String key) {
            return InternalPrefix + key;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal static bool IsInternalKey(String key) {
            return key.Length > 1 && key[0] == InternalPrefix;
        }
//\endcond

        public System.Collections.Generic.IEnumerator<Org.Jsoup.Nodes.Attribute> GetEnumerator() {
            return Iterator();
        }
        
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

#if !NETSTANDARD2_0
        object System.ICloneable.Clone() {
            return Clone();
        }
#endif
    }
}
