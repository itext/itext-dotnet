package org.jsoup.sharpenconfig;

import sharpen.config.*;

import java.util.AbstractMap;
import java.util.Collection;
import java.util.List;
import java.util.Map;

public class JsoupSharpenMapping implements MappingConfiguration {
    // applied after the system mappings (priority above 20), so the mappings here override theirs
    @Override
    public int getMappingPriority() {
        return 10;
    }

    @Override
    public String getModuleName() {
        return "jsoup";
    }

    @Override
    public void applyMappingConfiguration(MappingConfigurator mappingConfigurator) {
        // jspecify nullness annotations are compile time only and have no .NET counterpart
        mappingConfigurator.addIgnoredAnnotations(List.of(
                "org.jspecify.annotations.Nullable",
                "org.jspecify.annotations.NullMarked"));
        // checks through reflection that the package is annotated with @NullMarked
        mappingConfigurator.removeMethod("org.jsoup.parser.HtmlTreeBuilderTest.nonnullAssertions");
        removeHttpLayerUsages(mappingConfigurator);
        removeRe2jUsages(mappingConfigurator);
        removeW3cDomUsages(mappingConfigurator);
        removeStreamParserUsages(mappingConfigurator);

        // clash with System.Text.RegularExpressions.Regex (java.util.regex.Pattern) and System.Attribute
        mappingConfigurator.addFullName("Org.Jsoup.Helper.Regex");
        mappingConfigurator.addFullName("System.Text.RegularExpressions.Regex");
        mappingConfigurator.addFullName("Org.Jsoup.Nodes.Attribute");
        // clash with the methods of the same name: Element.tag(), Node.attributes() and Range.Spans.range()
        mappingConfigurator.addFullName("Org.Jsoup.Parser.Tag");
        mappingConfigurator.addFullName("Org.Jsoup.Nodes.Attributes");
        mappingConfigurator.addFullName("Org.Jsoup.Nodes.Range");
        mappingConfigurator.addFullName("Org.Jsoup.Nodes.Range.AttributeRange");

        // import static org.jsoup.parser.Parser.*, the namespace constants are used unqualified
        for (String type : List.of("org.jsoup.parser.HtmlTagOptions", "org.jsoup.parser.HtmlTreeBuilder")) {
            mappingConfigurator.addCustomUsingDeclaration(type, List.of("static Org.Jsoup.Parser.Parser"));
        }

        // Exception has no constructor taking only the cause, java takes the message of the cause
        mappingConfigurator.removeMethod("org.jsoup.SerializationException.SerializationException(java.lang.Throwable)", true);
        mappingConfigurator.addCustomMember("org.jsoup.SerializationException",
                "        /// <summary>Creates and initializes a new serialization exception with the specified cause.</summary>\n"
                        + "        /// <param name=\"cause\">the cause of the new serialization exception (may be <c>null</c>).</param>\n"
                        + "        public SerializationException(Exception cause)\n"
                        + "            : base(cause == null ? null : cause.Message, cause) {\n"
                        + "        }\n");

        // constants named like a method of their class (PublicId and publicId()), which C# does not allow. Only the
        // usages of a mapped field are renamed, not its declaration and simple name references, so rename the methods
        mappingConfigurator.mapMethod("org.jsoup.nodes.DocumentType.publicId", "GetPublicId");
        mappingConfigurator.mapMethod("org.jsoup.nodes.DocumentType.systemId", "GetSystemId");
        mappingConfigurator.mapMethod("org.jsoup.parser.Tag.preserveWhitespace", "IsPreserveWhitespace");

        // (char) -1 is not a constant expression in C#
        mappingConfigurator.removeField("org.jsoup.parser.CharacterReader.EOF");
        mappingConfigurator.addCustomMember("org.jsoup.parser.CharacterReader",
                "        internal const char EOF = '\\uffff';\n", 0);

        // Map.Entry is the KeyValuePair struct in C#, which can not be implemented. Matched on the binary name.
        mappingConfigurator.ignoreSuperInterface("java.util.Map$Entry", "org.jsoup.nodes.Attribute");

        // List<T> has no Clone to override, copy the errors like ArrayList.clone() does
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.parser.ParseErrorList.clone", "Clone",
                "        public virtual object Clone() {\n"
                        + "            Org.Jsoup.Parser.ParseErrorList clone = new Org.Jsoup.Parser.ParseErrorList(this);\n"
                        + "            clone.AddRange(this);\n"
                        + "            return clone;\n"
                        + "        }\n");
        // Nodes overrides the ArrayList methods to update the DOM, List<T> has no virtual members to override
        mappingConfigurator.mapSuperclass("org.jsoup.select.Nodes", "iText.Sharpen.Runtime.JavaArrayList<T>");
        // jsoup calls hasNext(), next() and remove() itself, which IEnumerator does not have
        mappingConfigurator.mapType("java.util.Iterator<>", "iText.Sharpen.Runtime.JavaIterator");
        for (String iterable : List.of("java.lang.Iterable", "java.util.Collection", "java.util.List", "java.util.Set")) {
            mappingConfigurator.mapMethod(iterable + ".iterator", "iText.Sharpen.Runtime.JavaCollections.Iterator");
        }
        // Attributes.Dataset is a map view built on its entry set, the runtime counterparts work through JavaIterator
        mappingConfigurator.mapType("java.util.AbstractMap<,>", "iText.Sharpen.Runtime.JavaAbstractMap");
        mappingConfigurator.mapType("java.util.AbstractSet<>", "iText.Sharpen.Runtime.JavaAbstractSet");
        // clash with the entrySet() method it is returned by, which has to keep overriding JavaAbstractMap.EntrySet()
        mappingConfigurator.mapType("org.jsoup.nodes.Attributes.Dataset.EntrySet",
                "Org.Jsoup.Nodes.Attributes.Dataset.DatasetEntrySet");
        // Map.Entry is the KeyValuePair struct in C#, the dataset iterator returns attributes as its entries
        mappingConfigurator.addCustomMember("org.jsoup.nodes.Attribute",
                "        /// <summary>This attribute as a map entry, which java.util.Map.Entry is in C#.</summary>\n"
                        + "        public static implicit operator System.Collections.Generic.KeyValuePair<String, String>(\n"
                        + "            Org.Jsoup.Nodes.Attribute attribute) {\n"
                        + "            return new System.Collections.Generic.KeyValuePair<String, String>(attribute.Key, attribute.Value);\n"
                        + "        }\n");
        // the tests are ported against the jar of the main code, where lambdas are only adapted when configured
        mappingConfigurator.mapFunctionalInterfaceToAdapter("org.jsoup.select.NodeVisitor");
        mappingConfigurator.mapFunctionalInterfaceToAdapter("org.jsoup.select.NodeFilter");

        mapAppendableOutput(mappingConfigurator);
        mapCollectionsAndStreams(mappingConfigurator);
        mapRuntimeTypes(mappingConfigurator);
        mapUrlResolving(mappingConfigurator);
        mapObjectClones(mappingConfigurator);
        mapCollectorMethods(mappingConfigurator);
        mapTests(mappingConfigurator);

        // C# can not switch on the enum constants that are ported as a class, because CoreCharset has a method
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Entities.canEncode",
                "Entities.CanEncode",
                "        private static bool CanEncode(Entities.CoreCharset charset, int codePoint, Encoding fallback) {\n"
                        + "            if (charset == Entities.CoreCharset.ascii) {\n"
                        + "                return codePoint < 0x80;\n"
                        + "            }\n"
                        + "            if (charset == Entities.CoreCharset.utf) {\n"
                        + "                // reject unpaired UTF-16 surrogate code units; valid supplementary code points are outside this range\n"
                        + "                return codePoint < iText.Sharpen.Runtime.JavaCharacter.MIN_SURROGATE\n"
                        + "                    || codePoint > iText.Sharpen.Runtime.JavaCharacter.MAX_SURROGATE;\n"
                        + "            }\n"
                        + "            if (codePoint < iText.Sharpen.Runtime.JavaCharacter.MIN_SUPPLEMENTARY_CODE_POINT) {\n"
                        + "                return iText.Sharpen.Runtime.JavaCharsets.CanEncode(fallback, (char)codePoint);\n"
                        + "            }\n"
                        + "            // check the complete UTF-16 pair; checking only the low 16 bits could accept an unencodable code point\n"
                        + "            char[] chars = charBuf.Value;\n"
                        + "            int len = iText.Sharpen.Runtime.JavaCharacter.ToChars(codePoint, chars, 0);\n"
                        + "            return iText.Sharpen.Runtime.JavaCharsets.CanEncode(fallback, iText.Sharpen.Runtime.JavaCharsets.Wrap(chars, 0, len));\n"
                        + "        }\n");

        // Collection<?> is ported as ICollection<_T0>, which can only be asked for the nodes that are a _T0
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.Nodes.retainAll", "RetainAll",
                "        /// <summary>Retain in this list, and in the DOM, only the nodes that are in the specified collection and are in this list.\n"
                        + "        ///     </summary>\n"
                        + "        /// <param name=\"toRemove\">collection containing nodes to be retained in this list</param>\n"
                        + "        /// <returns><see langword=\"true\"/> if nodes were removed from this list</returns>\n"
                        + "        public override bool RetainAll<_T0>(ICollection<_T0> toRemove) {\n"
                        + "            bool anyRemoved = false;\n"
                        + "            for (JavaIterator<T> it = iText.Sharpen.Runtime.JavaCollections.Iterator(this); it.HasNext(); ) {\n"
                        + "                T el = it.Next();\n"
                        + "                if (!(el is _T0 element && toRemove.Contains(element))) {\n"
                        + "                    it.Remove();\n"
                        + "                    anyRemoved = true;\n"
                        + "                }\n"
                        + "            }\n"
                        + "            return anyRemoved;\n"
                        + "        }\n");

        // jsoup's own InputStreamReader, replacing malformed input like StreamReader does
        mappingConfigurator.mapType("org.jsoup.internal.SimpleStreamReader", "System.IO.StreamReader");

        // filters jsoup's Validate class from the java stack trace, .NET builds its stack trace itself
        mappingConfigurator.removeMethod("org.jsoup.helper.ValidationException.fillInStackTrace");

        // java allows a public class to extend or expose a package private one, C# does not
        mappingConfigurator.makeClassPublic("org.jsoup.parser.TreeBuilder");
        // XmlTreeBuilder.popStackToClose(Token.EndTag) is protected, and so are the TokenData fields of Token.Tag
        mappingConfigurator.makeClassPublic("org.jsoup.parser.Token");
        mappingConfigurator.makeClassPublic("org.jsoup.parser.Token.Tag");
        mappingConfigurator.makeClassPublic("org.jsoup.parser.Token.EndTag");
        mappingConfigurator.makeClassPublic("org.jsoup.parser.TokenData");

        // java.nio.file.Path is a string in C#: parse(Path) would clash with parse(String html). Custom members, as a
        // static method is only called on its class when its mapping has the class name, which then is not declared
        String summary = "        /// <summary>Parse the contents of a file as HTML.</summary>\n"
                + "        /// <param name=\"path\">the file to load HTML from. Supports gzipped files (ending in .z or .gz).</param>\n";
        String charset = "        /// <param name=\"charsetName\">(optional) character set of file contents, null to detect it.</param>\n";
        String baseUri = "        /// <param name=\"baseUri\">The URL where the HTML was retrieved from, to resolve relative links against.</param>\n";
        String returns = "        /// <returns>sane HTML</returns>\n";
        String absolute = "iText.Sharpen.Runtime.JavaPath.ToAbsolutePath(path).ToString()";
        mapParsePath(mappingConfigurator, "java.nio.file.Path", summary + returns,
                "String path", "DataUtil.Load(path, null, " + absolute + ")");
        mapParsePath(mappingConfigurator, "java.nio.file.Path,java.lang.String", summary + charset + returns,
                "String path, String charsetName", "DataUtil.Load(path, charsetName, " + absolute + ")");
        mapParsePath(mappingConfigurator, "java.nio.file.Path,java.lang.String,java.lang.String",
                summary + charset + baseUri + returns,
                "String path, String charsetName, String baseUri", "DataUtil.Load(path, charsetName, baseUri)");
        mapParsePath(mappingConfigurator, "java.nio.file.Path,java.lang.String,java.lang.String,org.jsoup.parser.Parser",
                summary + charset + baseUri
                        + "        /// <param name=\"parser\">alternate parser to use.</param>\n" + returns,
                "String path, String charsetName, String baseUri, Org.Jsoup.Parser.Parser parser",
                "DataUtil.Load(path, charsetName, baseUri, parser)");
    }

    private static void mapParsePath(MappingConfigurator mappingConfigurator, String parameterTypes,
            String documentation, String parameters, String load) {
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.Jsoup.parse(" + parameterTypes + ")",
                "Org.Jsoup.Jsoup.ParsePath",
                documentation
                        + "        public static Document ParsePath(" + parameters + ") {\n"
                        + "            return " + load + ";\n"
                        + "        }\n");
    }

    /**
     * re2j is an optional java dependency without a .NET counterpart: Re2jRegex is ignored in
     * sharpenConfiguration.xml and the JDK (.NET) regex engine is always used.
     */
    private static void removeRe2jUsages(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.helper.Regex.hasRe2j", "HasRe2j",
                "        internal static bool HasRe2j() {\n"
                        + "            return false;\n"
                        + "        }\n");
        // qualified, otherwise the static call is ported as an instance call on its argument
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.helper.Regex.compile", "Org.Jsoup.Helper.Regex.Compile",
                "        /// <summary>Compile a regex.</summary>\n"
                        + "        /// <param name=\"regex\">the regex to compile</param>\n"
                        + "        /// <returns>the compiled regex</returns>\n"
                        + "        public static Org.Jsoup.Helper.Regex Compile(String regex) {\n"
                        + "            try {\n"
                        + "                return new Org.Jsoup.Helper.Regex(iText.Sharpen.Runtime.Regex.StringUtil.RegexCompile(regex));\n"
                        + "            }\n"
                        + "            catch (ArgumentException e) {\n"
                        + "                throw new ValidationException(\"Pattern syntax error: \" + e.Message);\n"
                        + "            }\n"
                        + "        }\n");

        mappingConfigurator.removeMethod("org.jsoup.helper.RegexTest.testRegexDelegates");
        mappingConfigurator.removeMethod("org.jsoup.helper.RegexTest.re2jRejectsBackreferenceThrows");
        mappingConfigurator.removeMethod("org.jsoup.helper.RegexTest.re2jSelectorMatchComplexityThrowsValidationException");
    }

    /**
     * W3CDom converts to org.w3c.dom through javax.xml, it is ignored in sharpenConfiguration.xml together with the
     * xpath selection built on it.
     */
    private static void removeW3cDomUsages(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.removeMethod("org.jsoup.nodes.Element.selectXpath");
        mappingConfigurator.removeMethod("org.jsoup.nodes.NodeUtils.selectXpath");
    }

    /**
     * The java collection and stream calls jsoup makes that the system mappings do not cover.
     */
    private static void mapCollectionsAndStreams(MappingConfigurator mappingConfigurator) {
        // joins like Collectors.joining, with a pooled builder: collect(joining(delimiter)) becomes string.Join. The
        // collector itself has no C# counterpart and is only used by these collect calls
        mappingConfigurator.mapJoiningCollector("org.jsoup.internal.StringUtil.joining");
        mappingConfigurator.removeMethod("org.jsoup.internal.StringUtil.joining");
        mappingConfigurator.mapMethod("java.util.List.sort", "iText.Sharpen.Runtime.JavaCollections.Sort");
        // only used as findFirst().orElse(null), which is FirstOrDefault() for the reference types jsoup streams
        mappingConfigurator.mapMethod("java.util.stream.Stream.findFirst", "FirstOrDefault");
        mappingConfigurator.mapMethod("java.util.Optional.orElse", "");
        mappingConfigurator.mapMethodParametersOrder("java.util.Optional.orElse", "");
        // the predicates are only passed to Stream.filter, which is Where(Func<T, bool>) in C#
        mappingConfigurator.mapMethodReturnType("org.jsoup.select.Evaluator.asPredicate",
                "System.Func<Org.Jsoup.Nodes.Element, bool>");
        mappingConfigurator.mapMethodReturnType("org.jsoup.select.Evaluator.asNodePredicate",
                "System.Func<Org.Jsoup.Nodes.Node, bool>");
        // ConditionalWeakTable (the system mapping) is no IDictionary and only takes reference type values. The
        // StructuralEvaluator memo is the only WeakHashMap, and it is dropped by Evaluator.reset() after every select
        mappingConfigurator.mapType("java.util.WeakHashMap", "System.Collections.Generic.Dictionary");
        mappingConfigurator.mapType("java.util.WeakHashMap<,>", "System.Collections.Generic.Dictionary");
        // the memo holds bool? values, which java unboxes when they are returned
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.StructuralEvaluator.memoMatches", "MemoMatches",
                "        internal virtual bool MemoMatches(Element root, Node node) {\n"
                        + "            IDictionary<Node, IDictionary<Node, bool?>> rootMemo = threadMemo.Value;\n"
                        + "            IDictionary<Node, bool?> memo = iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(rootMemo, root,\n"
                        + "                (r) => new Dictionary<Node, bool?>());\n"
                        + "            return (bool)iText.Sharpen.Runtime.JavaMap.ComputeIfAbsent(memo, node, (test) => evaluator.GetMatches(root, test));\n"
                        + "        }\n");
        // LinkedSet is no HashSet
        mappingConfigurator.mapVariableType("org.jsoup.select.Elements.parents.combo",
                "iText.Sharpen.Runtime.LinkedSet<Org.Jsoup.Nodes.Element>");
        // the capacity is only a hint, netstandard2.0 has no HashSet constructor taking it. Sharpen resolves the
        // LinkedHashSet(int) constructor to this one, so it drops that capacity too
        mappingConfigurator.mapMethodParametersOrder("java.util.HashSet.HashSet(int)", "");
        // the capacity is only a hint, netstandard2.0 has no List.EnsureCapacity
        mappingConfigurator.removeMethod("java.util.ArrayList.ensureCapacity");
        // the child element cache of Element is invalidated through the modCount of its child node list
        mappingConfigurator.mapSuperclass("org.jsoup.nodes.Element.NodeList",
                "iText.Sharpen.Runtime.JavaArrayList<Org.Jsoup.Nodes.Node>");
    }

    /**
     * The SharpenRuntime counterparts of java types whose system mapping does not fit jsoup. They are mapped here
     * instead of in the SharpenRuntime mapping, so the ports of other projects do not change.
     */
    private static void mapRuntimeTypes(MappingConfigurator mappingConfigurator) {
        // System.WeakReference (the system mapping) returns its target as object
        mappingConfigurator.mapType("java.lang.ref.WeakReference<>", "iText.Sharpen.Runtime.JavaWeakReference");
        // undoes the system mapping that drops the type argument: null is no order mapping, so the type argument is
        // kept as is ("1" fails, the order is used as zero based indices although documented as one based)
        mappingConfigurator.mapTypeArgumentsOrder("java.lang.ref.WeakReference", null);
        mappingConfigurator.mapMethod("java.lang.ThreadLocal.remove", "iText.Sharpen.Runtime.JavaThreadLocal.Remove");
        mappingConfigurator.mapProperty("java.lang.Thread.currentThread", "System.Threading.Thread.CurrentThread");
        // .NET has no interrupted flag to query, Thread.Interrupt only interrupts a blocked thread
        mappingConfigurator.mapMethod("java.lang.Thread.isInterrupted", "iText.Sharpen.Runtime.JavaThread.IsInterrupted");
        // GZipStream has no constructor taking only the stream
        mappingConfigurator.mapType("java.util.zip.GZIPInputStream", "iText.Sharpen.Runtime.JavaGZipInputStream");
        mappingConfigurator.mapMethod("java.io.InputStream.read(byte[])", "iText.Sharpen.Runtime.JavaIO.Read");
        // what List and String throw for a bad index, where the system mapping (IndexOutOfRangeException) is what
        // arrays throw: jsoup catches it around list operations and the tests expect it from Element.child
        mappingConfigurator.mapType("java.lang.IndexOutOfBoundsException", "System.ArgumentOutOfRangeException");
        String indexOutOfBoundsWithMessage = "java.lang.IndexOutOfBoundsException.IndexOutOfBoundsException(java.lang.String)";
        mappingConfigurator.mapMethodAddedParameters(indexOutOfBoundsWithMessage, "null");
        mappingConfigurator.mapMethodParametersOrder(indexOutOfBoundsWithMessage, "2,1");
        // string.Trim removes the Unicode white space, java the characters up to U+0020 (control characters too)
        mappingConfigurator.mapMethod("java.lang.String.trim", "iText.Sharpen.Runtime.JavaString.Trim");
        // the system mapping maps every String.valueOf onto ToString, which gives the type name of an array
        mappingConfigurator.mapMethod("java.lang.String.valueOf(char[])", "iText.Sharpen.Runtime.JavaString.ValueOf");
        // TextReader.Read gives 0 at the end, java -1
        mappingConfigurator.mapMethod("java.io.Reader.read(char[])", "iText.Sharpen.Runtime.JavaIO.Read");
        // Convert.ToInt32 (the system mapping) only takes radix 2, 8, 10 and 16, the entities data is in radix 36
        mappingConfigurator.mapMethod("java.lang.Integer.parseInt(java.lang.String,int)",
                "iText.Sharpen.Runtime.JavaInteger.ParseInt");
        mappingConfigurator.mapMethod("java.lang.Integer.valueOf(java.lang.String,int)",
                "iText.Sharpen.Runtime.JavaInteger.ParseInt");
    }

    /**
     * java.net.URL is System.Uri in C#, which already removes the dot segments java keeps when resolving.
     */
    private static void mapUrlResolving(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.removeField("org.jsoup.internal.StringUtil.extraDotSegmentsPattern");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.internal.StringUtil.resolve(java.net.URL,java.lang.String)",
                "Org.Jsoup.Internal.StringUtil.Resolve",
                "        /// <summary>Create a new absolute URL, from a provided existing absolute URL and a relative URL component.</summary>\n"
                        + "        /// <param name=\"base\">the existing absolute base URL</param>\n"
                        + "        /// <param name=\"relUrl\">the relative URL to resolve. (If it's already absolute, it will be returned)</param>\n"
                        + "        /// <returns>the resolved absolute URL</returns>\n"
                        + "        public static Uri Resolve(Uri @base, String relUrl) {\n"
                        + "            relUrl = StripControlChars(relUrl);\n"
                        + "            Uri resolved = new Uri(@base, relUrl);\n"
                        + "            ValidateHttpUrl(resolved);\n"
                        + "            return resolved;\n"
                        + "        }\n");
        // java.net.URL only parses the protocols it has a handler for and keeps the URL as given, where System.Uri
        // takes any scheme and normalizes (a trailing slash, the scheme and host in lower case, file:/ to file:///)
        mappingConfigurator.mapMethodToCustomMember(
                "org.jsoup.internal.StringUtil.resolve(java.lang.String,java.lang.String)",
                "Org.Jsoup.Internal.StringUtil.Resolve",
                "        /// <summary>Create a new absolute URL, from a provided existing absolute URL and a relative URL component.</summary>\n"
                        + "        /// <param name=\"baseUrl\">the existing absolute base URL</param>\n"
                        + "        /// <param name=\"relUrl\">the relative URL to resolve. (If it's already absolute, it will be returned)</param>\n"
                        + "        /// <returns>an absolute URL if one was able to be generated, or the empty string if not</returns>\n"
                        + "        public static String Resolve(String baseUrl, String relUrl) {\n"
                        + "            // java will allow control chars in a path URL and may treat as relative, but Chrome / Firefox will\n"
                        + "            // strip and may see as a scheme. Normalize to browser's view.\n"
                        + "            baseUrl = StripControlChars(baseUrl);\n"
                        + "            relUrl = StripControlChars(relUrl);\n"
                        + "            Uri @base = ToJavaUrl(baseUrl);\n"
                        + "            Uri abs = ToJavaUrl(relUrl);\n"
                        + "            try {\n"
                        + "                if (abs != null) {\n"
                        + "                    // absolute on its own: resolves to itself, kept as given apart from the scheme\n"
                        + "                    ValidateHttpUrl(abs);\n"
                        + "                    return abs.Scheme + relUrl.Substring(relUrl.IndexOf(':'));\n"
                        + "                }\n"
                        + "                if (@base != null && relUrl.Length == 0) {\n"
                        + "                    // the base itself, without its fragment\n"
                        + "                    int fragment = baseUrl.IndexOf('#');\n"
                        + "                    String withoutFragment = fragment < 0 ? baseUrl : baseUrl.Substring(0, fragment);\n"
                        + "                    return @base.Scheme + withoutFragment.Substring(withoutFragment.IndexOf(':'));\n"
                        + "                }\n"
                        + "                if (@base != null) {\n"
                        + "                    String resolved = Org.Jsoup.Internal.StringUtil.Resolve(@base, relUrl).ToString();\n"
                        + "                    // java keeps a file URL without authority (file:/etc/) like that\n"
                        + "                    bool noAuthority = @base.Scheme == \"file\" && !baseUrl.Substring(baseUrl.IndexOf(':') + 1).StartsWith(\"//\");\n"
                        + "                    return noAuthority && resolved.StartsWith(\"file:///\") ? \"file:/\" + resolved.Substring(8) : resolved;\n"
                        + "                }\n"
                        + "            }\n"
                        + "            catch (UriFormatException) {\n"
                        + "                // the base is unsuitable, or resolution failed\n"
                        + "            }\n"
                        + "            // it may still be valid, just that Java doesn't have a registered stream handler for it, e.g. tel\n"
                        + "            return validUriScheme.IsMatch(relUrl) && !HasHttpScheme(relUrl) ? relUrl : \"\";\n"
                        + "        }\n"
                        + "\n"
                        + "        // the protocols java.net.URL has a handler for\n"
                        + "        private static readonly String[] javaUrlSchemes = { \"http\", \"https\", \"ftp\", \"file\", \"jar\", \"mailto\" };\n"
                        + "\n"
                        + "        private static Uri ToJavaUrl(String url) {\n"
                        + "            int colon = url.IndexOf(':');\n"
                        + "            if (colon <= 0 || Array.IndexOf(javaUrlSchemes, url.Substring(0, colon).ToLowerInvariant()) < 0) {\n"
                        + "                return null;\n"
                        + "            }\n"
                        + "            // Uri only takes a file URL with an authority: file:/etc/ is file:///etc/\n"
                        + "            String rest = url.Substring(colon + 1);\n"
                        + "            if (url.Substring(0, colon).ToLowerInvariant() == \"file\" && rest.StartsWith(\"/\") && !rest.StartsWith(\"//\")) {\n"
                        + "                url = \"file://\" + rest;\n"
                        + "            }\n"
                        + "            Uri uri;\n"
                        + "            return Uri.TryCreate(url, UriKind.Absolute, out uri) ? uri : null;\n"
                        + "        }\n");
        // Uri.ToString() keeps the characters as given, like toExternalForm(), where AbsoluteUri escapes them
        mappingConfigurator.mapMethod("java.net.URL.toExternalForm", "ToString");
    }

    /**
     * super.clone() of a class that extends Object is base.Clone() in C#, which object does not have: the clones are
     * made with MemberwiseClone instead, like Object.clone() does.
     */
    private static void mapObjectClones(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Attribute.clone", "Clone",
                "        public virtual Org.Jsoup.Nodes.Attribute Clone() {\n"
                        + "            return (Org.Jsoup.Nodes.Attribute)MemberwiseClone();\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.parser.Tag.clone", "Clone",
                "        protected internal virtual Org.Jsoup.Parser.Tag Clone() {\n"
                        + "            return (Org.Jsoup.Parser.Tag)MemberwiseClone();\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Attributes.clone", "Clone",
                "        public virtual Org.Jsoup.Nodes.Attributes Clone() {\n"
                        + "            Org.Jsoup.Nodes.Attributes clone = (Org.Jsoup.Nodes.Attributes)MemberwiseClone();\n"
                        + "            clone.size = size;\n"
                        + "            clone.keys = JavaArrays.CopyOf(keys, size);\n"
                        + "            clone.vals = JavaArrays.CopyOf(vals, size);\n"
                        + "            // make a copy of the user data map. (Contents are shallow).\n"
                        + "            int i = IndexOfKey(SharedConstants.UserDataKey);\n"
                        + "            if (i != NotFound) {\n"
                        + "                clone.vals[i] = new JavaDictionary<String, Object>((IDictionary<String, Object>)vals[i]);\n"
                        + "            }\n"
                        + "            // make a copy of the range spans, if present.\n"
                        + "            i = IndexOfKey(SharedConstants.RangeSpansKey);\n"
                        + "            if (i != NotFound) {\n"
                        + "                clone.vals[i] = ((Range.Spans)vals[i]).Copy();\n"
                        + "            }\n"
                        + "            return clone;\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Node.doClone", "DoClone",
                "        /// <summary>Return a clone of the node using the given parent (which can be null).</summary>\n"
                        + "        /// <remarks>Not a deep copy of children.</remarks>\n"
                        + "        protected internal virtual Org.Jsoup.Nodes.Node DoClone(Org.Jsoup.Nodes.Node parent) {\n"
                        + "            System.Diagnostics.Debug.Assert(parent == null || parent is Element);\n"
                        + "            Org.Jsoup.Nodes.Node clone = (Org.Jsoup.Nodes.Node)MemberwiseClone();\n"
                        + "            // can be null, to create an orphan split\n"
                        + "            clone.parentNode = (Element)parent;\n"
                        + "            clone.siblingIndex = parent == null ? 0 : SiblingIndex();\n"
                        + "            // if not keeping the parent, shallowClone the ownerDocument to preserve its settings\n"
                        + "            if (parent == null && !(this is Document)) {\n"
                        + "                Document doc = OwnerDocument();\n"
                        + "                if (doc != null) {\n"
                        + "                    Document docClone = (Document)doc.ShallowClone();\n"
                        + "                    clone.parentNode = docClone;\n"
                        + "                    iText.Sharpen.Runtime.JavaList.Add(docClone.EnsureChildNodes(), clone);\n"
                        + "                }\n"
                        + "            }\n"
                        + "            return clone;\n"
                        + "        }\n");
        // escapeMode keeps its value: EscapeMode.valueOf(escapeMode.name()) is the same enum constant
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Document.OutputSettings.clone", "Clone",
                "            public virtual Document.OutputSettings Clone() {\n"
                        + "                Document.OutputSettings clone = (Document.OutputSettings)MemberwiseClone();\n"
                        + "                // new charset, coreCharset, and charset encoder\n"
                        + "                clone.Charset(iText.Sharpen.Runtime.JavaCharsets.Name(charset));\n"
                        + "                // indentAmount, maxPaddingWidth, and prettyPrint are primitives so MemberwiseClone() will handle\n"
                        + "                return clone;\n"
                        + "            }\n");
    }

    /**
     * Collector builds its Elements and Nodes with Collectors.toCollection, which the stream mapping turns into a
     * List, and filters the nodes of type T with a Predicate&lt;Node&gt;, for which C# infers Where&lt;Node&gt;.
     */
    private static void mapCollectorMethods(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.Collector.collect",
                "Collector.Collect",
                "        /// <summary>Build a list of elements, by visiting the root and every descendant of root, and testing it against the Evaluator.\n"
                        + "        ///     </summary>\n"
                        + "        /// <param name=\"eval\">Evaluator to test elements against</param>\n"
                        + "        /// <param name=\"root\">root of tree to descend</param>\n"
                        + "        /// <returns>list of matches; empty if none</returns>\n"
                        + "        public static Elements Collect(Evaluator eval, Element root) {\n"
                        + "            IEnumerable<Element> stream = eval.WantsNodes() ? StreamNodes<Element>(eval, root) : Stream(eval, root);\n"
                        + "            Elements els = new Elements(stream.ToList());\n"
                        + "            // drops any held memos\n"
                        + "            eval.Reset();\n"
                        + "            return els;\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.Collector.streamNodes",
                "Collector.StreamNodes",
                "        /// <summary>\n"
                        + "        /// Obtain a Stream of nodes, of the specified type, by visiting the root and every descendant of root and testing it\n"
                        + "        /// against the evaluator.\n"
                        + "        /// </summary>\n"
                        + "        /// <param name=\"evaluator\">Evaluator to test elements against</param>\n"
                        + "        /// <param name=\"root\">root of tree to descend</param>\n"
                        + "        /// <typeparam name=\"T\">the type of node to collect</typeparam>\n"
                        + "        /// <returns>A stream of matches</returns>\n"
                        + "        public static IEnumerable<T> StreamNodes<T>(Evaluator evaluator, Element root)\n"
                        + "            where T : Node {\n"
                        + "            evaluator.Reset();\n"
                        + "            return root.NodeStream<T>().Where<T>(evaluator.AsNodePredicate(root));\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.Collector.collectNodes",
                "Collector.CollectNodes",
                "        /// <summary>\n"
                        + "        /// Build a list of nodes that match the supplied criteria, by visiting the root and every descendant of root, and\n"
                        + "        /// testing it against the Evaluator.\n"
                        + "        /// </summary>\n"
                        + "        /// <param name=\"evaluator\">Evaluator to test elements against</param>\n"
                        + "        /// <param name=\"root\">root of tree to descend</param>\n"
                        + "        /// <typeparam name=\"T\">the type of node to collect</typeparam>\n"
                        + "        /// <returns>list of matches; empty if none</returns>\n"
                        + "        public static Org.Jsoup.Select.Nodes<T> CollectNodes<T>(Evaluator evaluator, Element root)\n"
                        + "            where T : Node {\n"
                        + "            return new Org.Jsoup.Select.Nodes<T>(StreamNodes<T>(evaluator, root).ToList());\n"
                        + "        }\n");
    }

    /**
     * The JUnit 5 constructs of the tests that the NUnit mapping of sharpen does not cover.
     */
    private static void mapTests(MappingConfigurator mappingConfigurator) {
        // NUnit runs a test with a test case source as a parameterized test, and a nested fixture as it is
        mappingConfigurator.addIgnoredAnnotations(List.of(
                "org.junit.jupiter.params.ParameterizedTest",
                "org.junit.jupiter.api.Nested"));
        mappingConfigurator.mapArgumentSources("org.junit.jupiter.params.provider.ValueSource",
                "org.junit.jupiter.params.provider.EnumSource", "NUnit.Framework.TestCaseSource");
        mappingConfigurator.mapDefaultMethodSource("org.junit.jupiter.params.provider.MethodSource");
        // NUnit can not tell the source of the test cases from the test of the same name
        mappingConfigurator.mapMethod("org.jsoup.parser.TokeniserStateTest.textEndTagParsing()",
                "TextEndTagParsingArguments");
        mappingConfigurator.mapMethod("org.jsoup.parser.TokeniserStateTest.customDataEndTags()",
                "CustomDataEndTagsArguments");
        // NUnit takes the arguments of a test case as an object array
        mappingConfigurator.mapType("org.junit.jupiter.params.provider.Arguments", "object[]");
        mappingConfigurator.mapMethod("org.junit.jupiter.params.provider.Arguments.of",
                "iText.Sharpen.Runtime.Testing.JavaArguments.Of");
        mappingConfigurator.mapMethod("org.junit.jupiter.params.provider.Arguments.arguments",
                "iText.Sharpen.Runtime.Testing.JavaArguments.Arguments");
        // the namespaces of the JUnit params and extension API (org.junit.jupiter.api.extension is mapped onto
        // NUnit.Framework.Extension by the NUnit mapping) and of java.lang.reflect.Modifier, which are mapped away
        for (String namespace : List.of("Org.Junit.Jupiter.Params", "Org.Junit.Jupiter.Params.Provider",
                "Org.Junit.Jupiter.Params.Support", "NUnit.Framework.Extension", "Java.Lang.Reflect")) {
            mappingConfigurator.ignoreUsing(namespace);
        }
        // NUnit creates a nested fixture without arguments: it does not use the enclosing test instance
        mappingConfigurator.ignoreAsInnerClass("org.jsoup.parser.HtmlParserTest.DeepHtmlTrees");
        // the enum parameters of the public tests have to be public too
        mappingConfigurator.makeClassPublic("org.jsoup.select.TraversorTest.CurrentPositionMutation");
        mappingConfigurator.makeClassPublic("org.jsoup.select.TraversorTest.SiblingInsertion");

        mapMultiLocaleTests(mappingConfigurator);
        mapTestRuntime(mappingConfigurator);
        mapTestReflection(mappingConfigurator);
        removeInapplicableTests(mappingConfigurator);

        // InputStream is Stream in C#, which has no Read with the java contract to override
        mappingConfigurator.mapSuperclass("org.jsoup.helper.DataUtilTest.VaryingReadInputStream",
                "iText.Sharpen.Runtime.JavaAbstractInputStream");
        mappingConfigurator.mapSuperclass("org.jsoup.helper.DataUtilTest.BufferedOnceAvailableStream",
                "iText.Sharpen.Runtime.JavaAbstractInputStream");

        // Appendable is StringBuilder in C#, which is sealed and so can not be made to fail
        mappingConfigurator.removeMethod("org.jsoup.internal.QuietAppendableTest.brokenAppender");
        mappingConfigurator.removeMethod("org.jsoup.internal.QuietAppendableTest.appendThrowsSerializationException");

        // java.lang.reflect.Modifier has no C# counterpart, FieldInfo tells the modifiers itself
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.parser.HtmlTreeBuilderStateTest.findConstantArrays",
                "HtmlTreeBuilderStateTest.FindConstantArrays",
                "        internal static IList<Object[]> FindConstantArrays(Type aClass) {\n"
                        + "            List<Object[]> array = new List<Object[]>();\n"
                        + "            // getDeclaredFields: the fields of the class itself, also the non public ones\n"
                        + "            System.Reflection.BindingFlags declared = System.Reflection.BindingFlags.DeclaredOnly\n"
                        + "                | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public\n"
                        + "                | System.Reflection.BindingFlags.NonPublic;\n"
                        + "            foreach (System.Reflection.FieldInfo field in aClass.GetFields(declared)) {\n"
                        + "                if (!field.IsPrivate && field.FieldType.IsArray) {\n"
                        + "                    array.Add((Object[])field.GetValue(null));\n"
                        + "                }\n"
                        + "            }\n"
                        + "            return array;\n"
                        + "        }\n");

        // .NET has no uncaught exception handler per thread: the threads pass their exception on to it themselves
        mappingConfigurator.ignoreSuperInterface("java.lang.Thread$UncaughtExceptionHandler",
                "org.jsoup.select.SelectorIT.ThreadCatcher");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.select.SelectorIT.multiThreadHas", "MultiThreadHas",
                "        [NUnit.Framework.Test]\n"
                        + "        public virtual void MultiThreadHas() {\n"
                        + "            String html = \"<div id=1></div><div id=2><p>One</p><p>Two</p>\";\n"
                        + "            Evaluator eval = QueryParser.Parse(\"div:has(p)\");\n"
                        + "            int numThreads = 20;\n"
                        + "            int numThreadLoops = 5;\n"
                        + "            SelectorIT.ThreadCatcher catcher = new SelectorIT.ThreadCatcher();\n"
                        + "            Thread[] threads = new Thread[numThreads];\n"
                        + "            for (int threadNum = 0; threadNum < numThreads; threadNum++) {\n"
                        + "                Thread thread = new Thread(() => {\n"
                        + "                    try {\n"
                        + "                        Org.Jsoup.Nodes.Document doc = Org.Jsoup.Jsoup.Parse(html);\n"
                        + "                        for (int loop = 0; loop < numThreadLoops; loop++) {\n"
                        + "                            Elements els = doc.Select(eval);\n"
                        + "                            NUnit.Framework.Assert.AreEqual(1, els.Count);\n"
                        + "                            NUnit.Framework.Assert.AreEqual(\"2\", els[0].Id());\n"
                        + "                        }\n"
                        + "                    }\n"
                        + "                    catch (Exception e) {\n"
                        + "                        catcher.UncaughtException(Thread.CurrentThread, e);\n"
                        + "                    }\n"
                        + "                });\n"
                        + "                thread.Name = \"Runner-\" + threadNum;\n"
                        + "                thread.Start();\n"
                        + "                threads[threadNum] = thread;\n"
                        + "            }\n"
                        + "            // now join them all\n"
                        + "            foreach (Thread thread in threads) {\n"
                        + "                thread.Join();\n"
                        + "            }\n"
                        + "            NUnit.Framework.Assert.AreEqual(0, catcher.exceptionCount.Get());\n"
                        + "        }\n");
    }

    /**
     * The JDK and JUnit members the tests use that the sharpen mappings do not cover, mapped here so the ports of
     * other projects do not change.
     */
    private static void mapTestRuntime(MappingConfigurator mappingConfigurator) {
        // like the NUnit mapping maps fail and assertDoesNotThrow
        // NUnit compares enumerable values by their items and prints them item by item, while an Element
        // (Iterable<Element>) enumerates itself first: the assertions on objects compare and print like JUnit
        Map<String, String> objectAssertions = Map.of(
                "assertEquals(java.lang.Object,java.lang.Object)", "AssertEquals",
                "assertEquals(java.lang.Object,java.lang.Object,java.lang.String)", "AssertEquals",
                "assertNotEquals(java.lang.Object,java.lang.Object)", "AssertNotEquals",
                "assertSame(java.lang.Object,java.lang.Object)", "AssertSame",
                "assertNotSame(java.lang.Object,java.lang.Object)", "AssertNotSame",
                "assertNull(java.lang.Object)", "AssertNull");
        for (Map.Entry<String, String> assertion : objectAssertions.entrySet()) {
            String method = "org.junit.jupiter.api.Assertions." + assertion.getKey();
            mappingConfigurator.mapMethod(method, "iText.Sharpen.Runtime.Testing.JavaAssertions." + assertion.getValue());
            mappingConfigurator.mapMethodAddedParameters(method,
                    "_failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)");
        }
        // the List.set mapping is the indexer, which gives the new element where set returns the replaced one
        mappingConfigurator.mapMethod("org.jsoup.select.Nodes.set", "Set");
        mappingConfigurator.mapMethod("org.jsoup.select.Elements.set", "Set");
        mappingConfigurator.mapMethod("org.junit.jupiter.api.Assertions.assertInstanceOf",
                "iText.Sharpen.Runtime.Testing.JavaAssertions.AssertInstanceOf");
        // the added parameters are split on commas, and an instance of failure has no cause anyway
        mappingConfigurator.mapMethodAddedParameters("org.junit.jupiter.api.Assertions.assertInstanceOf",
                "_failure_ => new NUnit.Framework.AssertionException(_failure_.Message)");
        // the class is the type argument already
        mappingConfigurator.mapMethodParametersOrder(
                "org.junit.jupiter.api.Assertions.assertInstanceOf(java.lang.Class,java.lang.Object)", "2,3");
        mappingConfigurator.mapMethodParametersOrder(
                "org.junit.jupiter.api.Assertions.assertInstanceOf(java.lang.Class,java.lang.Object,java.lang.String)",
                "2,3,4");
        // the error of a throwable is caused by it
        mappingConfigurator.mapMethod("java.lang.AssertionError.AssertionError(java.lang.Object)",
                "iText.Sharpen.Runtime.JavaExceptionFactory.New");
        mappingConfigurator.mapMethod("org.junit.jupiter.api.Assertions.assertTrue(boolean,java.util.function.Supplier)",
                "NUnit.Framework.Assert.That");

        // the static members of a generic class need a type argument in C#, which java does not give them
        mappingConfigurator.mapMethod("org.jsoup.nodes.NodeIterator.from",
                "Org.Jsoup.Nodes.NodeIterator<Org.Jsoup.Nodes.Node>.From");
        mappingConfigurator.mapField("org.jsoup.internal.SoftPool.MaxIdle", "SoftPool<object>.MaxIdle");
        // clashes with System.Range of the test target framework
        mappingConfigurator.addFullName("Org.Jsoup.Nodes.Range.Position");
        // import static org.jsoup.parser.Parser.*, the namespace constants are used unqualified
        mappingConfigurator.addCustomUsingDeclaration("org.jsoup.nodes.NodeTest",
                List.of("static Org.Jsoup.Parser.Parser"));

        // like Runnable, ThreadStart takes no arguments and returns nothing, and it is what Thread takes
        mappingConfigurator.mapType("java.lang.Runnable", "System.Threading.ThreadStart");
        mappingConfigurator.mapFunctionalInterfaceToDelegate("java.lang.Runnable");
        mappingConfigurator.mapMethod("java.lang.Runnable.run", "Invoke");
        mappingConfigurator.mapType("java.util.concurrent.atomic.AtomicReference<>", "iText.Sharpen.Runtime.JavaAtomicReference");
        mappingConfigurator.mapType("java.util.concurrent.CountDownLatch", "iText.Sharpen.Runtime.JavaCountDownLatch");
        mappingConfigurator.mapMethod("java.lang.System.currentTimeMillis", "iText.Sharpen.Runtime.JavaSystem.CurrentTimeMillis");
        mappingConfigurator.mapMethod("java.lang.Throwable.printStackTrace", "System.Console.Error.WriteLine");
        mappingConfigurator.mapMethod("java.io.File.listFiles", "iText.Sharpen.Runtime.JavaFile.ListFiles");
        mappingConfigurator.mapType("java.io.StringReader", "System.IO.StringReader");
        mappingConfigurator.mapType("java.io.SequenceInputStream", "iText.Sharpen.Runtime.JavaSequenceInputStream");
        // the tests only use them as the Appendable, which is StringBuilder in C#
        mappingConfigurator.mapType("java.io.StringWriter", "System.Text.StringBuilder");
        mappingConfigurator.mapType("java.io.CharArrayWriter", "System.Text.StringBuilder");
        mappingConfigurator.mapMethod("java.lang.String.String(byte[])", "iText.Sharpen.Runtime.JavaString.FromBytes");
        mappingConfigurator.mapMethod("java.lang.String.String(byte[],java.nio.charset.Charset)",
                "iText.Sharpen.Runtime.JavaString.FromBytes");
        mappingConfigurator.mapMethod("java.lang.String.String(byte[],int,int,java.nio.charset.Charset)",
                "iText.Sharpen.Runtime.JavaString.FromBytes");

        mappingConfigurator.mapMethod("java.util.stream.Stream.flatMap", "SelectMany");
        mappingConfigurator.mapMethod("java.util.stream.Stream.peek", "iText.Sharpen.Runtime.JavaStreams.Peek");
        mappingConfigurator.mapMethod("java.util.stream.Stream.forEachOrdered", "iText.Sharpen.Runtime.JavaCollections.ForEach");
        // LINQ has no parallel streams, the test runs sequentially
        mappingConfigurator.mapMethod("java.util.stream.BaseStream.parallel", "");
    }

    /**
     * The tests that find test resources and inspect jsoup classes through java reflection.
     */
    private static void mapTestReflection(MappingConfigurator mappingConfigurator) {
        // the test resources are copied next to the test assembly as files (see the test project), embedded
        // resources (Class.getResource) are not. The folder of the test assembly is taken from the assembly itself:
        // the test case sources look up resources during test discovery, where NUnit 3.7 (net461 and netcoreapp2.0)
        // gives the folder of nunit.framework as TestContext.CurrentContext.TestDirectory
        for (String method : List.of("getFile", "getPath")) {
            String type = "getFile".equals(method) ? "FileInfo" : "String";
            String name = "getFile".equals(method) ? "GetFile" : "GetPath";
            String found = "getFile".equals(method) ? "new FileInfo(path)" : "path";
            String missing = "getFile".equals(method) ? "new FileInfo(\"/404\")" : "\"/404\"";
            mappingConfigurator.mapMethodToCustomMember("org.jsoup.integration.ParseTest." + method,
                    "Org.Jsoup.Integration.ParseTest." + name,
                    "        public static " + type + " " + name + "(String resourceName) {\n"
                            + "            String path = System.IO.Path.Combine(iText.Test.TestUtil." 
                            + "GetParentProjectDirectory(System.IO.Path.GetDirectoryName(\n"
                            + "                typeof(Org.Jsoup.Integration.ParseTest).Assembly.Location)), "
                            + "\"resources\",\n"
                            + "                resourceName.TrimStart('/'));\n"
                            + "            return File.Exists(path) || Directory.Exists(path) ? " + found + " : " + missing + ";\n"
                            + "        }\n");
        }
        // the tests only look up absolute resource names, which do not depend on the class
        mappingConfigurator.mapMethod("java.lang.Class.getResource", "Org.Jsoup.Integration.ParseTest.GetResourcePath");
        mappingConfigurator.addCustomMember("org.jsoup.integration.ParseTest",
                "        /// <summary>Class.getResource for the test resources, as the path of the file.</summary>\n"
                        + "        public static String GetResourcePath(Type type, String resourceName) {\n"
                        + "            return GetPath(resourceName);\n"
                        + "        }\n");

        // NUnit 3.7 (net461 and netcoreapp2.0) calls the test case sources during test discovery, where an assertion
        // fails with a NullReferenceException: there is no test to count it for
        for (String test : List.of("FuzzFixesTest", "ParserSoakIT")) {
            mappingConfigurator.mapMethodToCustomMember("org.jsoup.integration." + test + ".testFiles", "TestFiles",
                    "        private static System.Collections.Generic.IEnumerable<FileInfo> TestFiles() {\n"
                            + "            FileInfo[] files = iText.Sharpen.Runtime.JavaFile.ListFiles(testDir);\n"
                            + "            if (files == null || files.Length <= 10) {\n"
                            + "                throw new System.InvalidOperationException(\"No fuzz test files in \" + testDir);\n"
                            + "            }\n"
                            + "            return iText.Sharpen.Runtime.JavaStreams.Of<FileInfo>(files);\n"
                            + "        }\n");
        }

        mappingConfigurator.mapMethodToCustomMember("org.jsoup.parser.TagSetTest.tagSetNamespaceCount",
                "TagSetTest.TagSetNamespaceCount",
                "        private static int TagSetNamespaceCount(TagSet tagSet) {\n"
                        + "            System.Reflection.FieldInfo tagsField = typeof(TagSet).GetField(\"tags\",\n"
                        + "                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);\n"
                        + "            return ((System.Collections.ICollection)tagsField.GetValue(tagSet)).Count;\n"
                        + "        }\n");

        // findFirst() is FirstOrDefault(), so the Optional it gives in java is the node or null
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.NodeStreamTest.canFindFirst", "CanFindFirst",
                "        [NUnit.Framework.Test]\n"
                        + "        public virtual void CanFindFirst() {\n"
                        + "            Document doc = Org.Jsoup.Jsoup.Parse(html);\n"
                        + "            Node first = doc.NodeStream().FirstOrDefault();\n"
                        + "            NUnit.Framework.Assert.IsNotNull(first);\n"
                        + "            NUnit.Framework.Assert.AreSame(doc, first);\n"
                        + "        }\n");
    }

    /**
     * Tests of java behaviour the port does not have.
     */
    private static void removeInapplicableTests(MappingConfigurator mappingConfigurator) {
        // the stack trace of ValidationException is not filtered, see fillInStackTrace
        mappingConfigurator.removeMethod("org.jsoup.helper.ValidateTest.stacktraceFiltersOutValidateClass");
        // java can only decode ISO-2022-CN, .NET also encodes it, so the parser keeps it as the output charset
        mappingConfigurator.removeMethod("org.jsoup.parser.HtmlParserTest.fallbackToUtfIfCantEncode");
        // a .NET exception without a message has a default one, where java's getMessage() is null
        mappingConfigurator.removeMethod("org.jsoup.SerializationExceptionTest.constructors");
        // only StringBuilder is an Appendable in C#, so QuietAppendable never wraps another one
        mappingConfigurator.removeMethod("org.jsoup.internal.QuietAppendableTest.wrap");
    }

    /**
     * MultiLocaleExtension is a JUnit extension: it provides the locales of the @MultiLocaleTest tests and restores
     * the default locale after each of them. In C# MultiLocaleTest is a test case source attribute that does both.
     */
    private static void mapMultiLocaleTests(MappingConfigurator mappingConfigurator) {
        String extension = "org.jsoup.MultiLocaleExtension";
        mappingConfigurator.ignoreSuperInterface("org.junit.jupiter.api.extension.AfterEachCallback", extension);
        mappingConfigurator.ignoreSuperInterface("org.junit.jupiter.params.provider.ArgumentsProvider", extension);
        mappingConfigurator.removeField(extension + ".defaultLocale");
        mappingConfigurator.removeMethod(extension + ".afterEach");
        mappingConfigurator.removeMethod(extension + ".provideArguments");
        mappingConfigurator.addCustomMember(extension,
                "        /// <summary>The locales the multi locale tests run with.</summary>\n"
                        + "        public static System.Collections.Generic.IEnumerable<object[]> Locales() {\n"
                        + "            yield return new object[] { System.Globalization.CultureInfo.InvariantCulture };\n"
                        + "            yield return new object[] { new System.Globalization.CultureInfo(\"tr\", false) };\n"
                        + "        }\n"
                        + "\n"
                        + "        /// <summary>\n"
                        + "        /// Runs the test once for every locale of <see cref=\"Locales\"/>, and restores the culture the test changes\n"
                        + "        /// (Locale.setDefault) afterwards.\n"
                        + "        /// </summary>\n"
                        + "        [System.AttributeUsage(System.AttributeTargets.Method)]\n"
                        + "        public sealed class MultiLocaleTestAttribute : NUnit.Framework.TestCaseSourceAttribute,\n"
                        + "            NUnit.Framework.ITestAction {\n"
                        + "            private System.Globalization.CultureInfo culture;\n"
                        + "\n"
                        + "            public MultiLocaleTestAttribute()\n"
                        + "                : base(typeof(MultiLocaleExtension), nameof(Locales)) {\n"
                        + "            }\n"
                        + "\n"
                        + "            public NUnit.Framework.ActionTargets Targets {\n"
                        + "                get { return NUnit.Framework.ActionTargets.Test; }\n"
                        + "            }\n"
                        + "\n"
                        + "            public void BeforeTest(NUnit.Framework.Interfaces.ITest test) {\n"
                        + "                culture = System.Threading.Thread.CurrentThread.CurrentUICulture;\n"
                        + "            }\n"
                        + "\n"
                        + "            public void AfterTest(NUnit.Framework.Interfaces.ITest test) {\n"
                        + "                System.Threading.Thread.CurrentThread.CurrentUICulture = culture;\n"
                        + "            }\n"
                        + "        }\n");
    }

    /**
     * The HTTP layer progress callbacks (ProgressState&lt;?&gt; has no C# counterpart), see removeHttpLayerUsages.
     */
    private static void removeProgressTracking(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.removeField("org.jsoup.internal.ControllableInputStream.progress");
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStream.emitProgress");
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStream.onProgress");
    }

    /**
     * Appendable is StringBuilder in C#, which is sealed and so can not be the constraint of the generic
     * {@code <T extends Appendable> T html(T)} methods: they take and return a StringBuilder instead.
     */
    private static void mapAppendableOutput(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Node.outerHtml(T)", "OuterHtml",
                "        /// <summary>Write this node and its children to the given StringBuilder.</summary>\n"
                        + "        /// <param name=\"appendable\">the StringBuilder to write to</param>\n"
                        + "        /// <returns>the supplied StringBuilder, for chaining</returns>\n"
                        + "        public virtual StringBuilder OuterHtml(StringBuilder appendable) {\n"
                        + "            OuterHtml(QuietAppendable.Wrap(appendable));\n"
                        + "            return appendable;\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Node.html(T)", "Html",
                "        /// <summary>Write this node's HTML to the given StringBuilder.</summary>\n"
                        + "        /// <remarks>For an Element this is its inner HTML, for other node types its outer HTML.</remarks>\n"
                        + "        /// <param name=\"appendable\">the StringBuilder to write to</param>\n"
                        + "        /// <returns>the supplied StringBuilder, for chaining</returns>\n"
                        + "        public virtual StringBuilder Html(StringBuilder appendable) {\n"
                        + "            OuterHtml(appendable);\n"
                        + "            return appendable;\n"
                        + "        }\n");
        mappingConfigurator.mapMethodToCustomMember("org.jsoup.nodes.Element.html(T)", "Html",
                "        /// <summary>Write this element's inner HTML to the given StringBuilder.</summary>\n"
                        + "        /// <param name=\"appendable\">the StringBuilder to write to</param>\n"
                        + "        /// <returns>the supplied StringBuilder, for chaining</returns>\n"
                        + "        public override StringBuilder Html(StringBuilder appendable) {\n"
                        + "            Html(QuietAppendable.Wrap(appendable));\n"
                        + "            return appendable;\n"
                        + "        }\n");
    }

    /**
     * StreamParser is not used by the jsoup copy embedded in iText core, it is ignored in sharpenConfiguration.xml.
     */
    private static void removeStreamParserUsages(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtil.streamParser");
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtil.detectCharsetForStreamParser");
        mappingConfigurator.removeMethod("org.jsoup.parser.TreeBuilder.copyOpenElementsTo");

        mappingConfigurator.removeMethod("org.jsoup.parser.HtmlTreeBuilderTest.tracksParseLifecycle");
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtilTest.streamerSupportsBOMinFiles");
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtilTest.streamParserWorksWhenCharsetDetectionFullyReadsFile");
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtilTest.streamerSupportsZippedUTF8BOM");
        mappingConfigurator.removeMethod("org.jsoup.helper.DataUtilTest.streamParserSurrogateAcrossBuffer");
    }

    /**
     * The HTTP layer is ignored in sharpenConfiguration.xml, remove the members of the ported classes that use it.
     */
    private static void removeHttpLayerUsages(MappingConfigurator mappingConfigurator) {
        mappingConfigurator.removeMethod("org.jsoup.Jsoup.connect");
        mappingConfigurator.removeMethod("org.jsoup.Jsoup.newSession");
        mappingConfigurator.removeMethod("org.jsoup.Jsoup.parse(java.net.URL,int)");
        mappingConfigurator.removeField("org.jsoup.nodes.Document.connection");
        mappingConfigurator.removeMethod("org.jsoup.nodes.Document.connection");
        mappingConfigurator.removeMethod("org.jsoup.nodes.FormElement.submit");
        mappingConfigurator.removeMethod("org.jsoup.nodes.FormElement.formData");

        // tests that fetch from the test server
        mappingConfigurator.removeMethod("org.jsoup.parser.PositionTest.tracksFromFetch");
        mappingConfigurator.removeMethod("org.jsoup.parser.PositionTest.tracksFromXmlFetch");
        mappingConfigurator.removeMethod("org.jsoup.parser.StreamParserTest.canCleanlyConsumePortionOfUrl");
        // only used by HttpConnection.Response.bodyStream()
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStream.inputStream");
        // tests that use inputStream(), which is not ported
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStreamTest.distinguishesExactLimitFromTruncation");
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStreamTest.readAndSkipRespectLimit");
        mappingConfigurator.removeMethod("org.jsoup.internal.ControllableInputStreamTest.largeSkipSaturatesProgress");
        removeProgressTracking(mappingConfigurator);
    }

    @Override
    public void setConfigModuleSettings(ModulesConfigurator modulesConfigurator) {

    }

    @Override
    public void applySharpenOptions(OptionsConfigurator optionsConfigurator) {
        // the parts of a qualified name of less than 3 characters are upper cased like a namespace (IO), which
        // makes the nested classes Evaluator.Id and CombiningEvaluator.Or ID and OR. Their names are printed by
        // the tests of the selector parser, so they keep their java names
        PascalCaseNamingStrategy namingStrategy = new PascalCaseNamingStrategy();
        namingStrategy.addExceptionToPascalCaseNamespaces("Id");
        namingStrategy.addExceptionToPascalCaseNamespaces("Or");
        optionsConfigurator.setNamingStrategy(namingStrategy);
        optionsConfigurator.enableNativeTypeSystem();
        optionsConfigurator.setMapIteratorToEnumerator(true);
        optionsConfigurator.setCallAsIterableForNotMappedIteratorToEnumerator(true);
        optionsConfigurator.setAutoImplementIEnumeratorEnabled(true);
        optionsConfigurator.setMapUnboundedWildcardTypesToObject(true);
    }

    @Override
    public void applyConfigModuleSettings(ModulesConfigurator modulesConfigurator) {

    }

    @Override
    public Collection<ModuleOption> getAvailableModuleSettings() {
        return List.of();
    }

    @Override
    public Collection<String> getDependencies() {
        return List.of();
    }

    @Override
    public Collection<String> getIgnoredSourceFiles() {
        return List.of();
    }

    @Override
    public Collection<String> getIgnoredResources() {
        return List.of();
    }

    @Override
    public List<AbstractMap.SimpleImmutableEntry<String, String>> getOverwrittenResources() {
        return List.of();
    }
}
