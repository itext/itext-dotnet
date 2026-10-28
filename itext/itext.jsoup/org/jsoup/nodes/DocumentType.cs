/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using Org.Jsoup.Helper;
using Org.Jsoup.Internal;

namespace Org.Jsoup.Nodes {
    /// <summary>
    /// A
    /// <c>&lt;!DOCTYPE&gt;</c>
    /// node.
    /// </summary>
    public class DocumentType : LeafNode {
        // todo needs a bit of a chunky cleanup. this level of detail isn't needed
        public const String PUBLIC_KEY = "PUBLIC";

        public const String SYSTEM_KEY = "SYSTEM";

        private const String NameKey = "name";

        private const String PubSysKey = "pubSysKey";

        // PUBLIC or SYSTEM
        private const String PublicId = "publicId";

        private const String SystemId = "systemId";

        private static readonly String InternalSubsetKey = Org.Jsoup.Nodes.Attributes.InternalKey("doctypeInternalSubset"
            );

        /// <summary>Create a new doctype element.</summary>
        /// <param name="name">the doctype's name</param>
        /// <param name="publicId">the doctype's public ID</param>
        /// <param name="systemId">the doctype's system ID</param>
        public DocumentType(String name, String publicId, String systemId)
            : base(name) {
            Validate.NotNull(publicId);
            Validate.NotNull(systemId);
            Attributes().Add(NameKey, (String)name).Add(PublicId, (String)publicId).Add(SystemId, (String)systemId);
            UpdatePubSyskey();
        }

        public virtual void SetPubSysKey(String value) {
            if (value != null) {
                Attr(PubSysKey, (String)value);
            }
        }

        /// <summary>Sets the raw XML internal subset for serialization.</summary>
        /// <param name="value">the internal subset contents</param>
        public virtual void SetInternalSubset(String value) {
            Attributes().Put(InternalSubsetKey, (String)value);
        }

        private void UpdatePubSyskey() {
            if (Has(PublicId)) {
                Attributes().Add(PubSysKey, (String)PUBLIC_KEY);
            }
            else {
                if (Has(SystemId)) {
                    Attributes().Add(PubSysKey, (String)SYSTEM_KEY);
                }
            }
        }

        /// <summary>Get this doctype's name (when set, or empty string)</summary>
        /// <returns>doctype name</returns>
        public virtual String Name() {
            return Attr(NameKey);
        }

        /// <summary>Get this doctype's Public ID (when set, or empty string)</summary>
        /// <returns>doctype Public ID</returns>
        public virtual String GetPublicId() {
            return Attr(PublicId);
        }

        /// <summary>Get this doctype's System ID (when set, or empty string)</summary>
        /// <returns>doctype System ID</returns>
        public virtual String GetSystemId() {
            return Attr(SystemId);
        }

        public override String NodeName() {
            return "#doctype";
        }

//\cond DO_NOT_DOCUMENT
        internal override void OuterHtmlHead(QuietAppendable accum, Document.OutputSettings @out) {
            if (@out.GetSyntax() == Document.OutputSettings.Syntax.html && !Has(PublicId) && !Has(SystemId)) {
                // looks like a html5 doctype, go lowercase for aesthetics
                accum.Append("<!doctype");
            }
            else {
                accum.Append("<!DOCTYPE");
            }
            if (Has(NameKey)) {
                accum.Append(" ").Append(Attr(NameKey));
            }
            if (Has(PubSysKey)) {
                accum.Append(" ").Append(Attr(PubSysKey));
            }
            if (Has(PublicId)) {
                accum.Append(" \"").Append(Attr(PublicId)).Append('"');
            }
            if (Has(SystemId)) {
                String systemId = Attr(SystemId);
                // system IDs can contain quotes; keep the value unchanged and use the other delimiter
                // https://www.w3.org/TR/xml/#sec-external-ent
                char quote = systemId.IndexOf('"') >= 0 ? '\'' : '"';
                accum.Append(' ').Append(quote).Append(systemId).Append(quote);
            }
            if (Attributes().HasKey(InternalSubsetKey)) {
                // only if via the xml parser; html parser will drop
                accum.Append(" [").Append(Attr(InternalSubsetKey)).Append(']');
            }
            accum.Append('>');
        }
//\endcond

        private bool Has(String attribute) {
            return !StringUtil.IsBlank((String)Attr(attribute));
        }
    }
}
