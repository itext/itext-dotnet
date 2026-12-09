/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Internal {
    /// <summary>Tracks namespace prefix bindings across nested element scopes.</summary>
    /// <remarks>Tracks namespace prefix bindings across nested element scopes. Jsoup internal; API subject to change.
    ///     </remarks>
    public sealed class NamespaceBindings {
        private const String XmlnsKey = "xmlns";

        private const String XmlnsPrefix = "xmlns:";

        private static readonly NamespaceBindings.NamespaceChange ScopeMarker = new NamespaceBindings.NamespaceChange
            ("", null);

        private readonly JavaDictionary<String, String> bindings = new JavaDictionary<String, String>();

        private readonly JavaLinkedList<NamespaceBindings.NamespaceChange> changes = new JavaLinkedList<NamespaceBindings.NamespaceChange
            >();

        /// <summary>Creates an empty binding set.</summary>
        public NamespaceBindings() {
        }

        /// <summary>Clears all bindings and scopes for reuse.</summary>
        public void Clear() {
            bindings.Clear();
            changes.Clear();
        }

        /// <summary>Opens a namespace scope.</summary>
        public void PushScope() {
            changes.AddFirst(ScopeMarker);
        }

        /// <summary>Closes the current scope and restores its parent bindings.</summary>
        public void PopScope() {
            NamespaceBindings.NamespaceChange change;
            while ((change = changes.RemoveFirst()) != ScopeMarker) {
                change.Restore(bindings);
            }
        }

        /// <summary>Binds a prefix in the current scope, or at the root if no scope is open.</summary>
        public void Put(String prefix, String @namespace) {
            String previousValue = iText.Sharpen.Runtime.JavaMap.Get(bindings, prefix);
            if (@namespace.Equals(previousValue)) {
                return;
            }
            iText.Sharpen.Runtime.JavaMap.Put(bindings, prefix, @namespace);
            if (!iText.Sharpen.Runtime.JavaList.IsEmpty(changes)) {
                changes.AddFirst(new NamespaceBindings.NamespaceChange(prefix, previousValue));
            }
        }

        /// <summary>Returns the namespace URI bound to a prefix, or null if unbound.</summary>
        public String Get(String prefix) {
            return iText.Sharpen.Runtime.JavaMap.Get(bindings, prefix);
        }

        /// <summary>Applies namespace declarations from an attribute set.</summary>
        public void ApplyDeclarations(Org.Jsoup.Nodes.Attributes attributes) {
            foreach (Org.Jsoup.Nodes.Attribute attribute in attributes) {
                String prefix = DeclarationPrefix(attribute.Key);
                if (prefix != null) {
                    Put((String)prefix, attribute.Value);
                }
            }
        }

        /// <summary>
        /// Tests whether a key is an
        /// <c>xmlns</c>
        /// declaration.
        /// </summary>
        public static bool IsDeclaration(String key) {
            return DeclarationPrefix(key) != null;
        }

        /// <summary>
        /// Returns the prefix declared by an
        /// <c>xmlns</c>
        /// key, or null if it is not a declaration.
        /// </summary>
        public static String DeclarationPrefix(String key) {
            if (key.Equals(XmlnsKey)) {
                return "";
            }
            if (key.StartsWith(XmlnsPrefix, System.StringComparison.Ordinal)) {
                return iText.Sharpen.Runtime.JavaString.SubString(key, XmlnsPrefix.Length);
            }
            return null;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>Returns the number of active bindings.</summary>
        internal int BindingCount() {
            return bindings.Count;
        }
//\endcond

//\cond DO_NOT_DOCUMENT
        /// <summary>Returns the number of recorded scope markers and binding changes.</summary>
        internal int ChangeCount() {
            return changes.Count;
        }
//\endcond

        /// <summary>A previous binding recorded for scope restoration.</summary>
        private sealed class NamespaceChange {
            private readonly String prefix;

            private readonly String previousValue;

//\cond DO_NOT_DOCUMENT
            /// <summary>Records a prefix's previous binding.</summary>
            internal NamespaceChange(String prefix, String previousValue) {
                this.prefix = prefix;
                this.previousValue = previousValue;
            }
//\endcond

//\cond DO_NOT_DOCUMENT
            /// <summary>Restores the previous binding.</summary>
            internal void Restore(JavaDictionary<String, String> bindings) {
                if (previousValue == null) {
                    iText.Sharpen.Runtime.JavaMap.Remove(bindings, prefix);
                }
                else {
                    iText.Sharpen.Runtime.JavaMap.Put(bindings, prefix, previousValue);
                }
            }
//\endcond
        }
    }
}
