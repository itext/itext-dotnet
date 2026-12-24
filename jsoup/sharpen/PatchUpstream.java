import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.StandardCopyOption;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Consumer;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Stream;
import javax.xml.parsers.DocumentBuilderFactory;
import javax.xml.transform.TransformerFactory;
import javax.xml.transform.dom.DOMSource;
import javax.xml.transform.stream.StreamResult;
import org.w3c.dom.Document;
import org.w3c.dom.Element;
import org.w3c.dom.Node;

/**
 * Prepares the jsoup submodule for porting: applies upstream-overlay.xml to its poms and copies
 * sharpenConfiguration.xml into it, because sharpen only looks for it in the module folder and its parent.
 * It also sets the version of the C# packages in Directory.Build.props to the version of the upstream release, and
 * the SharpenRuntime version to the sharpen version the code is ported with.
 * The upstream license is copied next to the C# projects, because it is not a module resource that sharpen can copy.
 * The test classes get the categories of the iText tests, the build runs the tests of a category separately.
 * Running it again on an already patched submodule gives the same result.
 *
 * <p>Usage: java PatchUpstream.java &lt;sharpen-folder&gt; &lt;upstream-folder&gt; &lt;dotnet-folder&gt;
 * &lt;sharpen-version&gt;
 */
public final class PatchUpstream {

    private static final String OVERLAY_FILE = "upstream-overlay.xml";
    private static final String SHARPEN_CONFIGURATION_FILE = "sharpenConfiguration.xml";
    private static final String POM_FILE = "pom.xml";
    private static final String BUILD_PROPS_FILE = "Directory.Build.props";
    private static final String LICENSE_FILE = "LICENSE";
    private static final String PACKAGE_VERSION_PROPERTY = "Version";
    private static final String SHARPEN_VERSION_PROPERTY = "SharpenVersion";
    private static final String LICENSE_HEADER = "/*\n"
            + "This file is part of jsoup, see LICENSE in the root of the repository.\n"
            + "It may contain modifications beyond the original version.\n"
            + "*/\n";
    private static final String LICENSE_MARKER = "This file is part of jsoup";
    private static final String TEST_SOURCES = "src/test/java";
    private static final String INTEGRATION_TEST_PACKAGE = "org/jsoup/integration/";
    // Fully qualified, the test classes in org.jsoup.parser would otherwise see org.jsoup.parser.Tag.
    private static final String CATEGORY_TAG = "@org.junit.jupiter.api.Tag(\"%s\")";
    private static final String LONG_RUNNING_DISABLED = "@org.junit.jupiter.api.Disabled(\"Long-running soak test, "
            + "in java it only runs with the long-running profile\")";
    // MultiLocaleTest is the parameterized test of jsoup that runs in several locales
    private static final Pattern TEST_METHOD = Pattern.compile(
            "^\\s*@(Test|ParameterizedTest|TestFactory|MultiLocaleTest)\\b",
            Pattern.MULTILINE);
    private static final Pattern TOP_LEVEL_CLASS = Pattern.compile("^(public |abstract |final )*class \\w+",
            Pattern.MULTILINE);

    private PatchUpstream() {
    }

    public static void main(String[] args) throws Exception {
        if (args.length != 4) {
            throw new IllegalArgumentException("Usage: java PatchUpstream.java <sharpen-folder> <upstream-folder> "
                    + "<dotnet-folder> <sharpen-version>");
        }
        Path sharpenFolder = Path.of(args[0]);
        Path upstreamFolder = Path.of(args[1]);
        Path dotnetFolder = Path.of(args[2]);
        String sharpenVersion = args[3];
        if (!Files.exists(upstreamFolder.resolve(POM_FILE))) {
            throw new IllegalStateException("No " + POM_FILE + " in " + upstreamFolder
                    + ", run git submodule update --init first.");
        }

        Element overlay = parse(sharpenFolder.resolve(OVERLAY_FILE)).getDocumentElement();
        for (Element element : childElements(overlay)) {
            switch (element.getLocalName()) {
                case "profile":
                    patchPom(upstreamFolder.resolve(POM_FILE), pom -> replaceProfile(pom, element));
                    break;
                case "module":
                    Path modulePom = upstreamFolder.resolve(element.getAttribute("name")).resolve(POM_FILE);
                    patchPom(modulePom, pom -> mergeProperties(pom, childElement(element, "properties")));
                    break;
                default:
                    throw new IllegalArgumentException("Unknown element <" + element.getLocalName() + "> in " + OVERLAY_FILE);
            }
        }

        Files.copy(sharpenFolder.resolve(SHARPEN_CONFIGURATION_FILE), upstreamFolder.resolve(SHARPEN_CONFIGURATION_FILE),
                StandardCopyOption.REPLACE_EXISTING);

        addLicenseHeaders(upstreamFolder);
        addTestCategories(upstreamFolder.resolve(TEST_SOURCES));

        // Shipped in the jsoup package, the MIT license of jsoup-java requires it.
        Files.copy(upstreamFolder.resolve(LICENSE_FILE), dotnetFolder.resolve(LICENSE_FILE),
                StandardCopyOption.REPLACE_EXISTING);

        Path buildProps = dotnetFolder.resolve(BUILD_PROPS_FILE);
        updateBuildProperty(buildProps, PACKAGE_VERSION_PROPERTY, upstreamVersion(upstreamFolder.resolve(POM_FILE)));
        updateBuildProperty(buildProps, SHARPEN_VERSION_PROPERTY, sharpenVersion);
    }

    private static void addLicenseHeaders(Path upstreamFolder) throws Exception {
        try (Stream<Path> files = Files.walk(upstreamFolder)) {
            files.filter(Files::isRegularFile)
                    .filter(path -> path.toString().endsWith(".java"))
                    .forEach(path -> {
                        try {
                            String content = Files.readString(path);
                            if (content.contains(LICENSE_MARKER)) {
                                return;
                            }
                            Files.writeString(path, LICENSE_HEADER + content);
                        } catch (Exception e) {
                            throw new IllegalStateException("Failed to add license header to " + path + ".", e);
                        }
                    });
        }
    }

    /**
     * Tags every test class like the iText tests: UnitTest, or IntegrationTest for the tests of org.jsoup.integration,
     * which work on the test resources. Sharpen ports the tags to NUnit categories. A nested test class is a fixture
     * of its own in NUnit, it does not get the category of the outer class, so it is tagged as well.
     * The long-running tag of the soak tests is replaced: NUnit 3.7 (net461 and netcoreapp2.0) rejects a category
     * with a '-'. Like in java, where only the long-running profile runs them, the soak tests are disabled: they
     * repeat every fixture within a time limit, which the instrumented test runs of the build do not keep.
     */
    private static void addTestCategories(Path testSources) throws Exception {
        try (Stream<Path> files = Files.walk(testSources)) {
            files.filter(Files::isRegularFile)
                    .filter(path -> path.toString().endsWith(".java"))
                    .forEach(path -> {
                        try {
                            String content = Files.readString(path);
                            if (!TEST_METHOD.matcher(content).find()) {
                                return;
                            }
                            String relativePath = testSources.relativize(path).toString().replace('\\', '/');
                            String tag = String.format(CATEGORY_TAG, relativePath.startsWith(INTEGRATION_TEST_PACKAGE)
                                    ? "IntegrationTest" : "UnitTest");
                            if (content.contains(tag)) {
                                return;
                            }
                            String longRunningTag = "@Tag(\"long-running\")";
                            boolean longRunning = content.contains(longRunningTag);
                            content = content.replace(longRunningTag, tag + " " + LONG_RUNNING_DISABLED);
                            content = content.replaceAll("@Nested\\b", Matcher.quoteReplacement("@Nested " + tag));
                            if (!longRunning) {
                                Matcher matcher = TOP_LEVEL_CLASS.matcher(content);
                                if (!matcher.find()) {
                                    throw new IllegalStateException("No top level class found.");
                                }
                                // on the line of the class, so the line numbers in the names of the ported anonymous
                                // classes stay the same
                                content = content.substring(0, matcher.start()) + tag + " "
                                        + content.substring(matcher.start());
                            }
                            Files.writeString(path, content);
                        } catch (Exception e) {
                            throw new IllegalStateException("Failed to add the test category to " + path + ".", e);
                        }
                    });
        }
    }

    private static String upstreamVersion(Path pom) throws Exception {
        Element version = childElement(parse(pom).getDocumentElement(), "version");
        if (version == null) {
            throw new IllegalStateException("No <version> in " + pom + ".");
        }
        return version.getTextContent().trim();
    }

    /**
     * Replaces the text of a property instead of rewriting the whole file with the DOM, so the formatting and
     * comments of Directory.Build.props stay as they are.
     */
    private static void updateBuildProperty(Path buildProps, String name, String value) throws Exception {
        String content = Files.readString(buildProps);
        Matcher matcher = Pattern.compile("<" + name + ">[^<]*</" + name + ">").matcher(content);
        if (!matcher.find()) {
            throw new IllegalStateException("No <" + name + "> property in " + buildProps + ".");
        }
        if (matcher.find()) {
            throw new IllegalStateException("More than one <" + name + "> property in " + buildProps + ".");
        }
        Files.writeString(buildProps,
                matcher.replaceFirst(Matcher.quoteReplacement("<" + name + ">" + value + "</" + name + ">")));
    }

    private static void replaceProfile(Element project, Element profile) {
        Element profiles = getOrAppendChild(project, "profiles");
        String id = profileId(profile, OVERLAY_FILE);
        for (Element existing : childElements(profiles)) {
            if (id.equals(profileId(existing, POM_FILE))) {
                profiles.removeChild(existing);
            }
        }
        profiles.appendChild(project.getOwnerDocument().importNode(profile, true));
    }

    private static String profileId(Element profile, String file) {
        Element id = childElement(profile, "id");
        if (id == null) {
            throw new IllegalStateException("A <profile> in " + file + " has no <id>.");
        }
        return id.getTextContent().trim();
    }

    private static void mergeProperties(Element project, Element overlayProperties) {
        Element properties = getOrAppendChild(project, "properties");
        for (Element property : childElements(overlayProperties)) {
            for (Element existing : childElements(properties)) {
                if (existing.getLocalName().equals(property.getLocalName())) {
                    properties.removeChild(existing);
                }
            }
            properties.appendChild(project.getOwnerDocument().importNode(property, true));
        }
    }

    private static void patchPom(Path pom, Consumer<Element> patch) throws Exception {
        if (!Files.exists(pom)) {
            throw new IllegalStateException("The overlay refers to " + pom + ", which does not exist.");
        }
        Document document = parse(pom);
        patch.accept(document.getDocumentElement());
        document.setXmlStandalone(true);
        TransformerFactory.newInstance().newTransformer().transform(new DOMSource(document), new StreamResult(pom.toFile()));
    }

    private static Document parse(Path file) throws Exception {
        DocumentBuilderFactory factory = DocumentBuilderFactory.newInstance();
        factory.setNamespaceAware(true);
        return factory.newDocumentBuilder().parse(file.toFile());
    }

    private static Element getOrAppendChild(Element parent, String name) {
        Element child = childElement(parent, name);
        if (child == null) {
            child = parent.getOwnerDocument().createElementNS(parent.getNamespaceURI(), name);
            parent.appendChild(child);
        }
        return child;
    }

    private static Element childElement(Element parent, String name) {
        for (Element child : childElements(parent)) {
            if (child.getLocalName().equals(name)) {
                return child;
            }
        }
        return null;
    }

    private static List<Element> childElements(Element parent) {
        List<Element> children = new ArrayList<>();
        for (Node node = parent.getFirstChild(); node != null; node = node.getNextSibling()) {
            if (node instanceof Element) {
                children.add((Element) node);
            }
        }
        return children;
    }
}
