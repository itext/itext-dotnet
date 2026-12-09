# sharpen-jsoup-mapping

Jsoup specific sharpen mappings, picked up by sharpen through `META-INF/services`.

The jsoup pom is a single jar module, so unlike in a multi module upstream this project can not be added to its
reactor. `../../pom.xml` installs it before the port and the `with-sharpen` profile in `../upstream-overlay.xml`
adds it as a dependency.
