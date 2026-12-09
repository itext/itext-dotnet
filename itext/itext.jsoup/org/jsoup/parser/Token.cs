/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;
using Org.Jsoup.Nodes;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Parser {
    /// <summary>Parse tokens for the Tokeniser.</summary>
    public abstract class Token {
//\cond DO_NOT_DOCUMENT
        internal const int UnsetPos = -1;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal readonly Token.TokenType type;
//\endcond

//\cond DO_NOT_DOCUMENT
        // used in switches in TreeBuilder vs .getClass()
        internal int startPos;
//\endcond

//\cond DO_NOT_DOCUMENT
        internal int endPos = UnsetPos;
//\endcond

        // position in CharacterReader this token was read from
        private Token(Token.TokenType type) {
            this.type = type;
        }

//\cond DO_NOT_DOCUMENT
        internal virtual String GetTokenType() {
            return this.GetType().Name;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Reset the data represent by this token, for reuse.</summary>
        /// <remarks>
        /// Reset the data represent by this token, for reuse. Prevents the need to create transfer objects for every
        /// piece of data, which immediately get GCed.
        /// </remarks>
        internal virtual Org.Jsoup.Parser.Token Reset() {
            startPos = UnsetPos;
            endPos = UnsetPos;
            return this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual int StartPos() {
            return startPos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void StartPos(int pos) {
            startPos = pos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual int EndPos() {
            return endPos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal virtual void EndPos(int pos) {
            endPos = pos;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal sealed class Doctype : Token {
//\cond DO_NOT_DOCUMENT
            internal readonly TokenData name = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String pubSysKey = null;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly TokenData publicIdentifier = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly TokenData systemIdentifier = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly TokenData internalSubset = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool sawInternalSubset = false;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool forceQuirks = false;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Doctype()
                : base(Token.TokenType.Doctype) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                name.Reset();
                pubSysKey = null;
                publicIdentifier.Reset();
                systemIdentifier.Reset();
                internalSubset.Reset();
                sawInternalSubset = false;
                forceQuirks = false;
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String GetName() {
                return name.Value();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String GetPubSysKey() {
                return pubSysKey;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String GetPublicIdentifier() {
                return publicIdentifier.Value();
            }
//\endcond

            public String GetSystemIdentifier() {
                return systemIdentifier.Value();
            }

//\cond DO_NOT_DOCUMENT
            internal String GetInternalSubset() {
                return internalSubset.Value();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool HasInternalSubset() {
                return sawInternalSubset;
            }
//\endcond

            public bool IsForceQuirks() {
                return forceQuirks;
            }

            public override String ToString() {
                return "<!doctype " + GetName() + ">";
            }
        }
//\endcond

        public abstract class Tag : Token {
            protected internal TokenData tagName = new TokenData();

            protected internal String normalName;

//\cond DO_NOT_DOCUMENT
            // lc version of tag name, for case-insensitive tree build
            internal bool selfClosing = false;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Org.Jsoup.Nodes.Attributes attributes;
//\endcond

            // start tags get attributes on construction. End tags get attributes on first new attribute (but only for parser convenience, not used).
            private readonly TokenData attrName = new TokenData();

            private readonly TokenData attrValue = new TokenData();

            private bool hasEmptyAttrValue = false;

//\cond DO_NOT_DOCUMENT
            // distinguish boolean attribute from empty string value
            // attribute source range tracking
            internal readonly TreeBuilder treeBuilder;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal readonly bool trackSource;
//\endcond

            private const int AttrRangeWidth = 4;

//\cond DO_NOT_DOCUMENT
            internal int attrNameStart;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int attrNameEnd;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int attrValStart;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal int attrValEnd;
//\endcond

            private String[] attrRangeNames;

            private int[] attrRangePositions;

            private int attrRangeCount;

//\cond DO_NOT_DOCUMENT
            internal Tag(Token.TokenType type, TreeBuilder treeBuilder)
                : base(type) {
                this.treeBuilder = treeBuilder;
                this.trackSource = treeBuilder.trackSourceRange;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                tagName.Reset();
                normalName = null;
                selfClosing = false;
                attributes = null;
                if (attrRangeNames != null) {
                    JavaArrays.Fill(attrRangeNames, 0, attrRangeCount, null);
                }
                attrRangeCount = 0;
                ResetPendingAttr();
                return this;
            }
//\endcond

            private void ResetPendingAttr() {
                attrName.Reset();
                attrValue.Reset();
                hasEmptyAttrValue = false;
                if (trackSource) {
                    attrNameStart = attrNameEnd = attrValStart = attrValEnd = UnsetPos;
                }
            }

            /* Limits runaway crafted HTML from spewing attributes and getting a little sluggish in ensureCapacity.
            Real-world HTML will P99 around 8 attributes, so plenty of headroom. Implemented here and not in the Attributes
            object so that API users can add more if ever required. */
            private const int MaxAttributes = 512;

//\cond DO_NOT_DOCUMENT
            internal void NewAttribute() {
                if (attributes == null) {
                    attributes = (Org.Jsoup.Nodes.Attributes)new Org.Jsoup.Nodes.Attributes();
                }
                if (attrName.HasData() && attributes.Size() < MaxAttributes) {
                    // the tokeniser has skipped whitespace control chars, but trimming could collapse to empty for other control codes, so verify here
                    String name = attrName.Value();
                    name = iText.Sharpen.Runtime.JavaString.Trim(name);
                    if (!String.IsNullOrEmpty(name)) {
                        String value;
                        if (attrValue.HasData()) {
                            value = attrValue.Value();
                        }
                        else {
                            if (hasEmptyAttrValue) {
                                value = "";
                            }
                            else {
                                value = null;
                            }
                        }
                        // note that we add, not put. So that the first is kept, and rest are deduped, once in a context where case sensitivity is known, and we can warn for duplicates.
                        attributes.Add(name, (String)value);
                        TrackAttributeRange(name);
                    }
                }
                ResetPendingAttr();
            }
//\endcond

            private void TrackAttributeRange(String name) {
                if (treeBuilder.trackSourceRange && IsStartTag()) {
                    // if there's no value (e.g. boolean), make it an implicit range at current
                    if (!attrValue.HasData()) {
                        attrValStart = attrValEnd = attrNameEnd;
                    }
                    AddAttributeRange(name, attrNameStart, attrNameEnd, attrValStart, attrValEnd);
                }
            }

            /// <summary>Stages an attribute range until the attributes are normalized and deduplicated.</summary>
            private void AddAttributeRange(String name, int nameStart, int nameEnd, int valueStart, int valueEnd) {
                EnsureAttributeRangeCapacity(attrRangeCount + 1);
                System.Diagnostics.Debug.Assert(attrRangeNames != null);
                System.Diagnostics.Debug.Assert(attrRangePositions != null);
                attrRangeNames[attrRangeCount] = (String)name;
                int rangeIndex = AttrRangeIndex(attrRangeCount);
                attrRangePositions[rangeIndex] = nameStart;
                attrRangePositions[rangeIndex + 1] = nameEnd;
                attrRangePositions[rangeIndex + 2] = valueStart;
                attrRangePositions[rangeIndex + 3] = valueEnd;
                attrRangeCount++;
            }

            /// <summary>Grows parser-local attribute range staging arrays.</summary>
            private void EnsureAttributeRangeCapacity(int minSize) {
                if (attrRangeNames != null && attrRangeNames.Length >= minSize) {
                    return;
                }
                int size = attrRangeNames == null ? 3 : attrRangeNames.Length * 2;
                if (size < minSize) {
                    size = minSize;
                }
                attrRangeNames = attrRangeNames == null ? new String[size] : JavaArrays.CopyOf((String[])attrRangeNames, size
                    );
                attrRangePositions = attrRangePositions == null ? new int[size * AttrRangeWidth] : JavaArrays.CopyOf((int[]
                    )attrRangePositions, size * AttrRangeWidth);
            }

//\cond DO_NOT_DOCUMENT
            /// <summary>Attaches staged attribute ranges after parser normalization and deduplication have settled attribute slots.
            ///     </summary>
            internal void FinaliseAttributeRanges(ParseSettings settings) {
                if (!treeBuilder.trackSourceRange || attrRangeCount == 0 || attributes == null) {
                    return;
                }
                System.Diagnostics.Debug.Assert(attrRangeNames != null);
                System.Diagnostics.Debug.Assert(attrRangePositions != null);
                int count = attrRangeCount;
                attrRangeCount = 0;
                for (int i = 0; i < count; i++) {
                    String stagedName = iText.Sharpen.Runtime.JavaObjects.RequireNonNull(attrRangeNames[i]);
                    String rangeName = settings.NormalizeAttribute(stagedName);
                    Org.Jsoup.Nodes.Range.AttributeRange existing = attributes.SourceRange(rangeName);
                    if (!existing.IsTracked()) {
                        int rangeIndex = AttrRangeIndex(i);
                        NodeInternals.AttributeRange((Org.Jsoup.Nodes.Attributes)attributes, rangeName, treeBuilder.LineMap(), attrRangePositions
                            [rangeIndex], attrRangePositions[rangeIndex + 1], attrRangePositions[rangeIndex + 2], attrRangePositions
                            [rangeIndex + 3]);
                    }
                    attrRangeNames[i] = null;
                }
            }
//\endcond

            /// <summary>Maps a staged attribute range to its first source offset slot.</summary>
            private static int AttrRangeIndex(int index) {
                return index * AttrRangeWidth;
            }

//\cond DO_NOT_DOCUMENT
            internal bool HasAttributes() {
                return attributes != null;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool HasAttributeIgnoreCase(String key) {
                return attributes != null && attributes.HasKeyIgnoreCase(key);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void FinaliseTag() {
                // finalises for emit
                if (attrName.HasData()) {
                    NewAttribute();
                }
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Preserves case</summary>
            internal String Name() {
                // preserves case, for input into Tag.valueOf (which may drop case)
                return tagName.Value();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Lower case</summary>
            internal String NormalName() {
                // lower case, used in tree building for working out where in tree it should go
                Validate.IsFalse(normalName == null || String.IsNullOrEmpty(normalName));
                return normalName;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String ToStringName() {
                String name = tagName.Value();
                return (String.IsNullOrEmpty(name)) ? "[unset]" : name;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Token.Tag Name(String name) {
                tagName.Set(name);
                normalName = (String)Normalizer.LowerCase(tagName.Value());
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal bool IsSelfClosing() {
                return selfClosing;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            // these appenders are rarely hit in not null state-- caused by null chars.
            internal void AppendTagName(String append) {
                // might have null chars - need to replace with null replacement character
                append = append.Replace(TokeniserState.nullChar, Tokeniser.replacementChar);
                tagName.Append(append);
                normalName = (String)Normalizer.LowerCase(tagName.Value());
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void AppendTagName(char append) {
                AppendTagName(append.ToString());
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            // so that normalname gets updated too
            internal void AppendAttributeName(String append, int startPos, int endPos) {
                // might have null chars because we eat in one pass - need to replace with null replacement character
                append = append.Replace(TokeniserState.nullChar, Tokeniser.replacementChar);
                attrName.Append(append);
                AttrNamePos(startPos, endPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void AppendAttributeName(char append, int startPos, int endPos) {
                attrName.Append(append);
                AttrNamePos(startPos, endPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void AppendAttributeValue(String append, int startPos, int endPos) {
                attrValue.Append(append);
                AttrValPos(startPos, endPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void AppendAttributeValue(char append, int startPos, int endPos) {
                attrValue.Append(append);
                AttrValPos(startPos, endPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void AppendAttributeValue(int[] appendCodepoints, int startPos, int endPos) {
                foreach (int codepoint in appendCodepoints) {
                    attrValue.AppendCodePoint(codepoint);
                }
                AttrValPos(startPos, endPos);
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal void SetEmptyAttributeValue() {
                hasEmptyAttrValue = true;
            }
//\endcond

            private void AttrNamePos(int startPos, int endPos) {
                if (trackSource) {
                    attrNameStart = attrNameStart > UnsetPos ? attrNameStart : startPos;
                    // latches to first
                    attrNameEnd = endPos;
                }
            }

            private void AttrValPos(int startPos, int endPos) {
                if (trackSource) {
                    attrValStart = attrValStart > UnsetPos ? attrValStart : startPos;
                    // latches to first
                    attrValEnd = endPos;
                }
            }

            public abstract override String ToString();
        }

//\cond DO_NOT_DOCUMENT
        internal sealed class StartTag : Token.Tag {
//\cond DO_NOT_DOCUMENT
            // TreeBuilder is provided so if tracking, can get line / column positions for Range; and can dedupe as we go
            internal StartTag(TreeBuilder treeBuilder)
                : base(Token.TokenType.StartTag, treeBuilder) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                attributes = null;
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Token.StartTag NameAttr(String name, Org.Jsoup.Nodes.Attributes attributes) {
                this.tagName.Set(name);
                this.attributes = (Org.Jsoup.Nodes.Attributes)attributes;
                normalName = (String)Normalizer.LowerCase(name);
                return this;
            }
//\endcond

            public override String ToString() {
                String closer = IsSelfClosing() ? "/>" : ">";
                if (HasAttributes() && attributes.Size() > 0) {
                    return "<" + ToStringName() + " " + attributes.ToString() + closer;
                }
                else {
                    return "<" + ToStringName() + closer;
                }
            }
        }
//\endcond

        public sealed class EndTag : Token.Tag {
//\cond DO_NOT_DOCUMENT
            internal EndTag(TreeBuilder treeBuilder)
                : base(Token.TokenType.EndTag, treeBuilder) {
            }
//\endcond

            public override String ToString() {
                return "</" + ToStringName() + ">";
            }
        }

//\cond DO_NOT_DOCUMENT
        internal sealed class Comment : Token {
            private readonly TokenData data = new TokenData();

//\cond DO_NOT_DOCUMENT
            internal bool bogus = false;
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                data.Reset();
                bogus = false;
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Comment()
                : base(Token.TokenType.Comment) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal String GetData() {
                return data.Value();
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Token.Comment Append(String append) {
                data.Append(append);
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Token.Comment Append(char append) {
                data.Append(append);
                return this;
            }
//\endcond

            public override String ToString() {
                return "<!--" + GetData() + "-->";
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal class Character : Token {
//\cond DO_NOT_DOCUMENT
            internal readonly TokenData data = new TokenData();
//\endcond

//\cond DO_NOT_DOCUMENT
            internal Character()
                : base(Token.TokenType.Character) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Deep copy</summary>
            internal Character(Token.Character source)
                : base(Token.TokenType.Character) {
                this.startPos = source.startPos;
                this.endPos = source.endPos;
                this.data.Set(source.data.Value());
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                data.Reset();
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual Token.Character Data(String str) {
                data.Set(str);
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual Token.Character Append(String str) {
                data.Append(str);
                return this;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal virtual String GetData() {
                return data.Value();
            }
//\endcond

            public override String ToString() {
                return GetData();
            }

            /// <summary>Normalize null chars in the data.</summary>
            /// <remarks>Normalize null chars in the data. If replace is true, replaces with the replacement char; if false, removes.
            ///     </remarks>
            public virtual void NormalizeNulls(bool replace) {
                String data = this.data.Value();
                if (data.IndexOf(TokeniserState.nullChar) == -1) {
                    return;
                }
                data = (replace ? data.Replace(TokeniserState.nullChar, Tokeniser.replacementChar) : data.Replace(nullString
                    , ""));
                this.data.Set(data);
            }

            private static readonly String nullString = TokeniserState.nullChar.ToString();
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal sealed class CData : Token.Character {
//\cond DO_NOT_DOCUMENT
            internal CData(String data)
                : base() {
                this.Data(data);
            }
//\endcond

            public override String ToString() {
                return "<![CDATA[" + GetData() + "]]>";
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>XmlDeclaration - extends Tag for pseudo attribute support</summary>
        internal sealed class XmlDecl : Token.Tag {
//\cond DO_NOT_DOCUMENT
            internal bool isDeclaration = true;
//\endcond

            // <!..>, or <?...?> if false (a processing instruction)
            public XmlDecl(TreeBuilder treeBuilder)
                : base(Token.TokenType.XmlDecl, treeBuilder) {
            }

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                isDeclaration = true;
                return this;
            }
//\endcond

            public override String ToString() {
                String open = isDeclaration ? "<!" : "<?";
                String close = isDeclaration ? ">" : "?>";
                if (HasAttributes() && attributes.Size() > 0) {
                    return open + ToStringName() + " " + attributes.ToString() + close;
                }
                else {
                    return open + ToStringName() + close;
                }
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal sealed class EOF : Token {
//\cond DO_NOT_DOCUMENT
            internal EOF()
                : base(Token.TokenType.EOF) {
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            internal override Token Reset() {
                base.Reset();
                return this;
            }
//\endcond

            public override String ToString() {
                return "";
            }
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsDoctype() {
            return type == Token.TokenType.Doctype;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.Doctype AsDoctype() {
            return (Token.Doctype)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsStartTag() {
            return type == Token.TokenType.StartTag;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.StartTag AsStartTag() {
            return (Token.StartTag)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsEndTag() {
            return type == Token.TokenType.EndTag;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.EndTag AsEndTag() {
            return (Token.EndTag)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsComment() {
            return type == Token.TokenType.Comment;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.Comment AsComment() {
            return (Token.Comment)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsCharacter() {
            return type == Token.TokenType.Character;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsCData() {
            return this is Token.CData;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.Character AsCharacter() {
            return (Token.Character)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal Token.XmlDecl AsXmlDecl() {
            return (Token.XmlDecl)this;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        internal bool IsEOF() {
            return type == Token.TokenType.EOF;
        }
//\endcond

        public enum TokenType {
            Doctype,
            StartTag,
            EndTag,
            Comment,
            Character,
            XmlDecl,
            EOF
        }
        // note no CData - treated in builder as an extension of Character
    }
}
