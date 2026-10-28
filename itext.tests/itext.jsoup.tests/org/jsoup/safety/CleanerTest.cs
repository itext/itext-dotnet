/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using Org.Jsoup;
using Org.Jsoup.Nodes;
using Org.Jsoup.Parser;
using SharpenRuntime;

namespace Org.Jsoup.Safety {
    /// <summary>Tests for the cleaner.</summary>
    /// <author>Jonathan Hedley, jonathan@hedley.net</author>
    public class CleanerTest {
        [NUnit.Framework.Test]
        public virtual void SimpleBehaviourTest() {
            String h = "<div><p class=foo><a href='http://evil.com'>Hello <b id=bar>there</b>!</a></div>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.SimpleText());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello <b>there</b>!", TextUtil.StripNewlines(cleanHtml
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SimpleBehaviourTest2() {
            String h = "Hello <b>there</b>!";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.SimpleText());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("Hello <b>there</b>!", TextUtil.StripNewlines(cleanHtml
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BasicBehaviourTest() {
            String h = "<div><p><a href='javascript:sendAllMoney()'>Dodgy</a> <A HREF='HTTP://nice.com'>Nice</a></p><blockquote>Hello</blockquote>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a rel=\"nofollow\">Dodgy</a> <a href=\"http://nice.com\" rel=\"nofollow\">Nice</a></p><blockquote>Hello</blockquote>"
                , TextUtil.StripNewlines(cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BasicWithImagesTest() {
            String h = "<div><p><img src='http://example.com/' alt=Image></p><p><img src='ftp://ftp.example.com'></p></div>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.BasicWithImages());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><img src=\"http://example.com/\" alt=\"Image\"></p><p><img></p>"
                , TextUtil.StripNewlines(cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRelaxed() {
            String h = "<h1>Head</h1><table><tr><td>One<td>Two</td></tr></table>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<h1>Head</h1><table><tbody><tr><td>One</td><td>Two</td></tr></tbody></table>"
                , TextUtil.StripNewlines(cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveTags() {
            String h = "<div><p><A HREF='HTTP://nice.com'>Nice</a></p><blockquote>Hello</blockquote>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Basic().RemoveTags("a"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Nice</p><blockquote>Hello</blockquote>", TextUtil.StripNewlines
                (cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveAttributes() {
            String h = "<div><p>Nice</p><blockquote cite='http://example.com/quotations'>Hello</blockquote>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Basic().RemoveAttributes("blockquote", "cite"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Nice</p><blockquote>Hello</blockquote>", TextUtil.StripNewlines
                (cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void AllAttributes() {
            String h = "<div class=foo data=true><p class=bar>Text</p></div><blockquote cite='https://example.com'>Foo";
            Safelist safelist = Safelist.Relaxed();
            safelist.AddAttributes(":all", "class");
            safelist.AddAttributes("div", "data");
            String clean1 = Org.Jsoup.Jsoup.Clean(h, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div class=\"foo\" data=\"true\"><p class=\"bar\">Text</p></div><blockquote cite=\"https://example.com\">Foo</blockquote>"
                , TextUtil.StripNewlines(clean1), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            safelist.RemoveAttributes(":all", "class", "cite");
            String clean2 = Org.Jsoup.Jsoup.Clean(h, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div data=\"true\"><p>Text</p></div><blockquote>Foo</blockquote>"
                , TextUtil.StripNewlines(clean2), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void RemoveProtocols() {
            String h = "<a href='any://example.com'>Link</a>";
            Safelist safelist = Safelist.Relaxed();
            String clean1 = Org.Jsoup.Jsoup.Clean(h, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Link</a>", clean1, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            safelist.RemoveProtocols("a", "href", "ftp", "http", "https", "mailto");
            String clean2 = Org.Jsoup.Jsoup.Clean(h, safelist);
            // all removed means any will work
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"any://example.com\">Link</a>", clean2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveEnforcedAttributes() {
            String h = "<div><p><A HREF='HTTP://nice.com'>Nice</a></p><blockquote>Hello</blockquote>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Basic().RemoveEnforcedAttribute("a", "rel"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p><a href=\"http://nice.com\">Nice</a></p><blockquote>Hello</blockquote>"
                , TextUtil.StripNewlines(cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestRemoveProtocols() {
            String h = "<p>Contact me <a href='mailto:info@example.com'>here</a></p>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Basic().RemoveProtocols("a", "href", "ftp", "mailto")
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Contact me <a rel=\"nofollow\">here</a></p>", TextUtil
                .StripNewlines(cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [MultiLocaleExtension.MultiLocaleTest]
        public virtual void SafeListedProtocolShouldBeRetained(CultureInfo locale) {
            System.Threading.Thread.CurrentThread.CurrentUICulture = locale;
            Safelist safelist = Safelist.None().AddTags("a").AddAttributes("a", "href").AddProtocols("a", "href", "something"
                );
            String cleanHtml = Org.Jsoup.Jsoup.Clean("<a href=\"SOMETHING://x\"></a>", safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"SOMETHING://x\"></a>", TextUtil.StripNewlines
                (cleanHtml), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void TestDropComments() {
            String h = "<p>Hello<!-- no --></p>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDropXmlProc() {
            String h = "<?import namespace=\"xss\"><p>Hello</p>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Hello</p>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDropScript() {
            String h = "<SCRIPT SRC=//ha.ckers.org/.j><SCRIPT>alert(/XSS/.source)</SCRIPT>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDropImageScript() {
            String h = "<IMG SRC=\"javascript:alert('XSS')\">";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCleanJavascriptHref() {
            String h = "<A HREF=\"javascript:document.location='http://www.google.com/'\">XSS</A>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>XSS</a>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestCleanAnchorProtocol() {
            String validAnchor = "<a href=\"#valid\">Valid anchor</a>";
            String invalidAnchor = "<a href=\"#anchor with spaces\">Invalid anchor</a>";
            // A Safelist that does not allow anchors will strip them out.
            String cleanHtml = Org.Jsoup.Jsoup.Clean(validAnchor, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Valid anchor</a>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            cleanHtml = Org.Jsoup.Jsoup.Clean(invalidAnchor, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Invalid anchor</a>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // A Safelist that allows them will keep them.
            Safelist relaxedWithAnchor = Safelist.Relaxed().AddProtocols("a", "href", "#");
            cleanHtml = Org.Jsoup.Jsoup.Clean(validAnchor, relaxedWithAnchor);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(validAnchor, cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // An invalid anchor is never valid.
            cleanHtml = Org.Jsoup.Jsoup.Clean(invalidAnchor, relaxedWithAnchor);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>Invalid anchor</a>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestDropsUnknownTags() {
            String h = "<p><custom foo=true>Test</custom></p>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>Test</p>", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestHandlesEmptyAttributes() {
            String h = "<img alt=\"\" src= unknown=''>";
            String cleanHtml = Org.Jsoup.Jsoup.Clean(h, Safelist.BasicWithImages());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img alt=\"\">", cleanHtml, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsValidBodyHtml() {
            String ok = "<p>Test <b><a href='http://example.com/' rel='nofollow'>OK</a></b></p>";
            String ok1 = "<p>Test <b><a href='http://example.com/'>OK</a></b></p>";
            // missing enforced is OK because still needs run thru cleaner
            String nok1 = "<p><script></script>Not <b>OK</b></p>";
            String nok2 = "<p align=right>Test Not <b>OK</b></p>";
            String nok3 = "<!-- comment --><p>Not OK</p>";
            // comments and the like will be cleaned
            String nok4 = "<html><head>Foo</head><body><b>OK</b></body></html>";
            // not body html
            String nok5 = "<p>Test <b><a href='http://example.com/' rel='nofollowme'>OK</a></b></p>";
            String nok6 = "<p>Test <b><a href='http://example.com/'>OK</b></p>";
            // missing close tag
            String nok7 = "</div>What";
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid(ok, Safelist.Basic()));
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid(ok1, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok1, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok2, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok3, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok4, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok5, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok6, Safelist.Basic()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(ok, Safelist.None()));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(nok7, Safelist.Basic()));
        }

        [NUnit.Framework.Test]
        public virtual void TestIsValidDocument() {
            String ok = "<html><head></head><body><p>Hello</p></body><html>";
            String nok = "<html><head><script>woops</script><title>Hello</title></head><body><p>Hello</p></body><html>";
            Safelist relaxed = Safelist.Relaxed();
            Cleaner cleaner = new Cleaner(relaxed);
            Document okDoc = Org.Jsoup.Jsoup.Parse(ok);
            NUnit.Framework.Assert.IsTrue(cleaner.IsValid(okDoc));
            NUnit.Framework.Assert.IsFalse(cleaner.IsValid(Org.Jsoup.Jsoup.Parse(nok)));
            NUnit.Framework.Assert.IsFalse(new Cleaner(Safelist.None()).IsValid(okDoc));
        }

        [NUnit.Framework.Test]
        public virtual void ConfiguredCleanerMayBeSharedAcrossThreads() {
            // https://github.com/jhy/jsoup/issues/2473
            String html = "<a href='/foo'>Link</a><img src='/bar' alt='Q'>";
            String baseUri = "https://example.com/";
            String expected = "<a href=\"https://example.com/foo\">Link</a><img src=\"https://example.com/bar\" alt=\"Q\">";
            Cleaner cleaner = new Cleaner(Safelist.BasicWithImages());
            int numThreads = 10;
            int numLoops = 20;
            String[] cleaned = new String[numThreads * numLoops];
            SharpenRuntime.JavaAtomicInteger next = new SharpenRuntime.JavaAtomicInteger();
            JavaAtomicReference<Exception> failure = new JavaAtomicReference<Exception>();
            JavaCountDownLatch start = new JavaCountDownLatch(1);
            JavaCountDownLatch done = new JavaCountDownLatch(numThreads);
            Thread[] threads = new Thread[numThreads];
            for (int i = 0; i < numThreads; i++) {
                Thread thread = new Thread(() => {
                    try {
                        start.Await();
                        for (int j = 0; j < numLoops; j++) {
                            Document dirty = Org.Jsoup.Jsoup.ParseBodyFragment(html, baseUri);
                            cleaned[next.GetAndIncrement()] = cleaner.Clean(dirty).Body().Html();
                        }
                    }
                    catch (Exception t) {
                        failure.CompareAndSet(null, t);
                        if (t is ThreadInterruptedException) {
                            System.Threading.Thread.CurrentThread.Interrupt();
                        }
                    }
                    finally {
                        done.CountDown();
                    }
                }
                );
                threads[i] = thread;
                thread.Start();
            }
            start.CountDown();
            done.Await();
            if (failure.Get() != null) {
                throw new AssertionException("Concurrent cleaner use failed", failure.Get());
            }
            NUnit.Framework.Assert.AreEqual(cleaned.Length, next.Get());
            foreach (String clean in cleaned) {
                SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, clean, fail => new NUnit.Framework.AssertionException(fail.Message
                    , fail.InnerException));
            }
        }

        [NUnit.Framework.Test]
        public virtual void ResolvesRelativeLinks() {
            String html = "<a href='/foo'>Link</a><img src='/bar'>";
            String clean = Org.Jsoup.Jsoup.Clean(html, "http://example.com/", Safelist.BasicWithImages());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com/foo\">Link</a><img src=\"http://example.com/bar\">"
                , clean, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CleanDoesNotModifyInputDocumentWhenResolvingRelativeLinks() {
            String html = "<a href='/foo'>Link</a>";
            Cleaner cleaner = new Cleaner(Safelist.Basic());
            Document dirty = Org.Jsoup.Jsoup.ParseBodyFragment(html, "http://example.com/");
            Document clean = cleaner.Clean(dirty);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com/foo\">Link</a>", clean.Body
                ().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/foo", dirty.ExpectFirst("a").Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void IsValidDoesNotModifyInputDocumentWhenResolvingRelativeLinks() {
            String html = "<a href='/foo'>Link</a>";
            Cleaner cleaner = new Cleaner(Safelist.Basic());
            Document dirty = Org.Jsoup.Jsoup.ParseBodyFragment(html, "http://example.com/");
            NUnit.Framework.Assert.IsTrue(cleaner.IsValid(dirty));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com/foo\">Link</a>", cleaner.
                Clean(Org.Jsoup.Jsoup.ParseBodyFragment(html, "http://example.com/")).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/foo", dirty.ExpectFirst("a").Attr("href"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AllPseudoTagProtocolsNormalizeRelativeLinks() {
            Safelist safelist = new Safelist().AddTags("a").AddAttributes(":all", "href").AddProtocols(":all", "href", 
                "http", "https");
            Document dirty = Org.Jsoup.Jsoup.ParseBodyFragment("<a href='/foo'>Link</a>", "http://example.com/");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com/foo\">Link</a>", new Cleaner
                (safelist).Clean(dirty).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TagSpecificAttributesDoNotInheritAllPseudoTagProtocols() {
            Safelist safelist = new Safelist().AddTags("a").AddAttributes("a", "href").AddAttributes(":all", "href").AddProtocols
                (":all", "href", "http", "https");
            Document dirty = Org.Jsoup.Jsoup.ParseBodyFragment("<a href='/foo'>Link</a>", "http://example.com/");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"/foo\">Link</a>", new Cleaner(safelist).Clean
                (dirty).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void PreservesRelativeLinksIfConfigured() {
            String html = "<a href='/foo'>Link</a><img src='/bar'> <img src='javascript:alert()'>";
            String clean = Org.Jsoup.Jsoup.Clean(html, "http://example.com/", Safelist.BasicWithImages().PreserveRelativeLinks
                (true));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"/foo\">Link</a><img src=\"/bar\"> <img>", clean
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DropsHostlessUrls() {
            // http(s) URLs need a host after resolution. A one-slash URL resolves against the base when its scheme matches,
            // but remains hostless when its scheme differs; preserved links retain their source spelling after validation
            String html = "<a href='https:/foo/bar'>Cross scheme</a>" + "<a href='https://'>Empty host</a>" + "<a href='https://?query'>Query without host</a>";
            String clean = Org.Jsoup.Jsoup.Clean(html, "http://example.com/a/b", Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Cross scheme</a>" + "<a rel=\"nofollow\">Empty host</a>"
                 + "<a rel=\"nofollow\">Query without host</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ResolvesSameSchemeUrl() {
            String clean = Org.Jsoup.Jsoup.Clean("<a href='https:/foo/bar'>Link</a>", "https://example.com/a/b", Safelist
                .Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"https://example.com/foo/bar\">Link</a>", clean
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void ChecksPreservedLinks() {
            Safelist safelist = Safelist.Basic().PreserveRelativeLinks(true);
            Document httpBase = Org.Jsoup.Jsoup.ParseBodyFragment("<a href='https:/foo/bar'>Link</a>", "http://example.com/a/b"
                );
            Cleaner cleaner = new Cleaner(safelist);
            NUnit.Framework.Assert.IsFalse(cleaner.IsValid(httpBase));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Link</a>", cleaner.Clean(httpBase)
                .Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            String httpsOutput = Org.Jsoup.Jsoup.Clean("<a href='https:/foo/bar'>Link</a>", "https://example.com/a/b", 
                safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"https:/foo/bar\">Link</a>", httpsOutput, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DropsUnresolvableRelativeLinks() {
            // when not preserving
            String html = "<a href='/foo'>Link</a>";
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Link</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DropsJavascriptWhenRelativeLinks() {
            String html = "<a href='javascript:alert()'>One</a>";
            Safelist safelist = Safelist.Basic().PreserveRelativeLinks(true);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">One</a>", Org.Jsoup.Jsoup.Clean(html
                , safelist), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(html, safelist));
        }

        [NUnit.Framework.Test]
        public virtual void DropsConcealedJavascriptProtocolWhenRelativesLinksEnabled() {
            Safelist safelist = Safelist.Basic().PreserveRelativeLinks(true);
            String html = "<a href=\"&#0013;ja&Tab;va&Tab;script&#0010;:alert(1)\">Link</a>";
            String clean = Org.Jsoup.Jsoup.Clean(html, "https://", safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Link</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(html, safelist));
            String colon = "<a href=\"ja&Tab;va&Tab;script&colon;alert(1)\">Link</a>";
            String cleanColon = Org.Jsoup.Jsoup.Clean(colon, "https://", safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Link</a>", cleanColon, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(colon, safelist));
        }

        [NUnit.Framework.Test]
        public virtual void DropsConcealedJavascriptProtocolWhenRelativesLinksDisabled() {
            Safelist safelist = Safelist.Basic().PreserveRelativeLinks(false);
            String html = "<a href=\"ja&Tab;vas&#0013;cript:alert(1)\">Link</a>";
            String clean = Org.Jsoup.Jsoup.Clean(html, "https://", safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Link</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(html, safelist));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesCustomProtocols() {
            String html = "<img src='cid:12345' /> <img src='data:gzzt' />";
            String dropped = Org.Jsoup.Jsoup.Clean(html, Safelist.BasicWithImages());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img> <img>", dropped, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            String preserved = Org.Jsoup.Jsoup.Clean(html, Safelist.BasicWithImages().AddProtocols("img", "src", "cid"
                , "data"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<img src=\"cid:12345\"> <img src=\"data:gzzt\">", preserved
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAllPseudoTag() {
            String html = "<p class='foo' src='bar'><a class='qux'>link</a></p>";
            Safelist safelist = new Safelist().AddAttributes(":all", "class").AddAttributes("p", "style").AddTags("p", 
                "a");
            String clean = Org.Jsoup.Jsoup.Clean(html, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p class=\"foo\"><a class=\"qux\">link</a></p>", clean
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void AddsTagOnAttributesIfNotSet() {
            String html = "<p class='foo' src='bar'>One</p>";
            Safelist safelist = new Safelist().AddAttributes("p", "class");
            // ^^ safelist does not have explicit tag add for p, inferred from add attributes.
            String clean = Org.Jsoup.Jsoup.Clean(html, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p class=\"foo\">One</p>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void SupplyOutputSettings() {
            // test that one can override the default document output settings
            Document.OutputSettings os = new Document.OutputSettings();
            os.PrettyPrint(false);
            os.EscapeMode(Entities.EscapeMode.extended);
            os.Charset("ascii");
            String html = "<div><p>&bernou;</p></div>";
            String customOut = Org.Jsoup.Jsoup.Clean(html, "http://foo.com/", Safelist.Relaxed(), os);
            String defaultOut = Org.Jsoup.Jsoup.Clean(html, "http://foo.com/", Safelist.Relaxed());
            SharpenRuntime.Testing.JavaAssertions.AssertNotSame(defaultOut, customOut, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>&Bscr;</p></div>", customOut, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // entities now prefers shorted names if aliased
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div>\n" + " <p>ℬ</p>\n" + "</div>", defaultOut, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            os.Charset("ASCII");
            os.EscapeMode(Entities.EscapeMode.@base);
            String customOut2 = Org.Jsoup.Jsoup.Clean(html, "http://foo.com/", Safelist.Relaxed(), os);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<div><p>&#x212c;</p></div>", customOut2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesFramesets() {
            String dirty = "<html><head><script></script><noscript></noscript></head><frameset><frame src=\"foo\" /><frame src=\"foo\" /></frameset></html>";
            String clean = Org.Jsoup.Jsoup.Clean(dirty, Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // nothing good can come out of that
            Document dirtyDoc = Org.Jsoup.Jsoup.Parse(dirty);
            Document cleanDoc = new Cleaner(Safelist.Basic()).Clean(dirtyDoc);
            NUnit.Framework.Assert.IsNotNull(cleanDoc);
            NUnit.Framework.Assert.AreEqual(0, cleanDoc.Body().ChildNodeSize());
        }

        [NUnit.Framework.Test]
        public virtual void DropsScriptInsideNoscriptFallback() {
            String[] inputs = new String[] { "<noscript><script alert='xss'></noscript>", "<noscript><script>alert(1)</script></noscript>"
                , "<noscript><script><p>x</p></script></noscript>" };
            foreach (String dirty in inputs) {
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Jsoup.Clean(dirty, Safelist.Basic()), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
                SharpenRuntime.Testing.JavaAssertions.AssertEquals("", Org.Jsoup.Jsoup.Clean(dirty, Safelist.Relaxed()), failure => new NUnit.Framework.AssertionException(failure.Message
                    , failure.InnerException));
                NUnit.Framework.Assert.IsFalse(Org.Jsoup.Jsoup.IsValid(dirty, Safelist.Relaxed()));
            }
        }

        [NUnit.Framework.Test]
        public virtual void CleansInternationalText() {
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("привет", Org.Jsoup.Jsoup.Clean("привет", Safelist.None
                ()), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestScriptTagInSafeList() {
            Safelist safelist = Safelist.Relaxed();
            safelist.AddTags("script");
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid("Hello<script>alert('Doh')</script>World !", safelist
                ));
        }

        [NUnit.Framework.Test]
        public virtual void BailsIfRemovingProtocolThatsNotSet() {
            NUnit.Framework.Assert.Catch<ArgumentException>(() => {
                // a case that came up on the email list
                Safelist w = Safelist.None();
                // note no add tag, and removing protocol without adding first
                w.AddAttributes("a", "href");
                w.RemoveProtocols("a", "href", "javascript");
            }
            );
        }

        // with no protocols enforced, this was a noop. Now validates.
        [NUnit.Framework.Test]
        public virtual void HandlesControlCharactersAfterTagName() {
            String html = "<a/\u0006>";
            String clean = Org.Jsoup.Jsoup.Clean(html, Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\"></a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesAttributesWithNoValue() {
            // https://github.com/jhy/jsoup/issues/973
            String clean = Org.Jsoup.Jsoup.Clean("<a href>Clean</a>", Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"nofollow\">Clean</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNoHrefAttribute() {
            String dirty = "<a>One</a> <a href>Two</a>";
            Safelist relaxedWithAnchor = Safelist.Relaxed().AddProtocols("a", "href", "#");
            String clean = Org.Jsoup.Jsoup.Clean(dirty, relaxedWithAnchor);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a>One</a> <a>Two</a>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CleanerPreservesCaseVariantOfMatchingEnforcedAttribute() {
            Document dirty = Org.Jsoup.Jsoup.Parse("<a href='http://example.com/' REL='nofollow'>Link</a>", "", Org.Jsoup.Parser.Parser
                .HtmlParser().Settings(ParseSettings.preserveCase));
            Cleaner cleaner = new Cleaner(Safelist.Basic());
            Document clean = cleaner.Clean(dirty);
            Element link = clean.ExpectFirst("a");
            NUnit.Framework.Assert.IsTrue(link.HasAttr("REL"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("nofollow", link.Attr("REL"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            NUnit.Framework.Assert.IsTrue(cleaner.IsValid(dirty));
        }

        [NUnit.Framework.Test]
        public virtual void HandlesNestedQuotesInAttribute() {
            // https://github.com/jhy/jsoup/issues/1243 - no repro
            String orig = "<div style=\"font-family: 'Calibri'\">Will (not) fail</div>";
            Safelist allow = Safelist.Relaxed().AddAttributes("div", "style");
            String clean = Org.Jsoup.Jsoup.Clean(orig, allow);
            bool isValid = Org.Jsoup.Jsoup.IsValid(orig, allow);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(orig, TextUtil.StripNewlines(clean), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // only difference is pretty print wrap & indent
            NUnit.Framework.Assert.IsTrue(isValid);
        }

        [NUnit.Framework.Test]
        public virtual void CopiesOutputSettings() {
            Document orig = Org.Jsoup.Jsoup.Parse("<p>test<br></p>");
            orig.GetOutputSettings().GetSyntax(Document.OutputSettings.Syntax.xml);
            orig.GetOutputSettings().EscapeMode(Entities.EscapeMode.xhtml);
            Safelist safelist = Safelist.None().AddTags("p", "br");
            Document result = new Cleaner(safelist).Clean(orig);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(Document.OutputSettings.Syntax.xml, result.GetOutputSettings
                ().GetSyntax(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<p>test\n <br /></p>", result.Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservesSourcePosition() {
            Document orig = Org.Jsoup.Jsoup.Parse("<script>xss</script>\n <p id=1>Hello</p>", Org.Jsoup.Parser.Parser.
                HtmlParser().SetTrackPosition(true));
            Element p = orig.ExpectFirst("p");
            Org.Jsoup.Nodes.Range origRange = p.SourceRange();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2,2:22-2,10:30", origRange.ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1,1:0-1,1:0", orig.SourceRange().ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2,19:39-2,19:39", orig.EndSourceRange().ToString(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Org.Jsoup.Nodes.Range.AttributeRange attributeRange = p.Attributes().SourceRange("id");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("2,5:25-2,7:27=2,8:28-2,9:29", attributeRange.ToString(
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            Document clean = new Cleaner(Safelist.Relaxed().AddAttributes("p", "id")).Clean(orig);
            Element cleanP = clean.ExpectFirst("p");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("1", cleanP.Id(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Org.Jsoup.Nodes.Range cleanRange = cleanP.SourceRange();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(origRange, cleanRange, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(p.EndSourceRange(), cleanP.EndSourceRange(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(attributeRange, cleanP.Attributes().SourceRange("id"), 
                failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.TestCaseSource(nameof(CleansCaseSensitiveElementsArguments))]
        public virtual void CleansCaseSensitiveElements(bool preserveCase) {
            // https://github.com/jhy/jsoup/issues/2049
            String html = "<svg><feMerge baseFrequency=2><feMergeNode kernelMatrix=1 /><feMergeNode><clipPath /></feMergeNode><feMergeNode />";
            String[] tags = new String[] { "svg", "feMerge", "feMergeNode", "clipPath" };
            String[] attrs = new String[] { "kernelMatrix", "baseFrequency" };
            if (!preserveCase) {
                tags = SharpenRuntime.JavaStreams.Stream<String>(tags).Select((arg0) => arg0.ToLowerInvariant()).ToArray();
                attrs = SharpenRuntime.JavaStreams.Stream<String>(attrs).Select((arg0) => arg0.ToLowerInvariant()).ToArray
                    ();
            }
            Safelist safelist = Safelist.None().AddTags(tags).AddAttributes(":all", attrs);
            String clean = Org.Jsoup.Jsoup.Clean(html, safelist);
            String expected = "<svg>\n" + " <feMerge baseFrequency=\"2\">\n" + "  <feMergeNode kernelMatrix=\"1\" />\n"
                 + "  <feMergeNode>\n" + "   <clipPath />\n" + "  </feMergeNode>\n" + "  <feMergeNode />\n" + " </feMerge>\n"
                 + "</svg>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(expected, clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        private static readonly object[] CleansCaseSensitiveElementsArguments = new object[] { true, false };

        [NUnit.Framework.Test]
        public virtual void NofollowOnlyOnExternalLinks() {
            // We want to add nofollow to external links, but not to for relative links or those on the same site
            String html = "<a href='http://external.com/'>One</a> <a href='/relative/'>Two</a> <a href='../other/'>Three</a> <a href='http://example.com/bar'>Four</a>";
            Safelist basic = Safelist.Basic().PreserveRelativeLinks(true);
            String clean = Org.Jsoup.Jsoup.Clean(html, "http://example.com/", basic);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://external.com/\" rel=\"nofollow\">One</a> <a href=\"/relative/\">Two</a> <a href=\"../other/\">Three</a> <a href=\"http://example.com/bar\">Four</a>"
                , clean, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // If we don't pass in a base URI, still want to preserve the relative links.
            String clean2 = Org.Jsoup.Jsoup.Clean(html, basic);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://external.com/\" rel=\"nofollow\">One</a> <a href=\"/relative/\">Two</a> <a href=\"../other/\">Three</a> <a href=\"http://example.com/bar\" rel=\"nofollow\">Four</a>"
                , clean2, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // Four gets nofollowed because we didn't specify the base URI, so must assume it is external
            // Want it to be valid with relative links (and no base uri required / provided):
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid(html, basic));
            // test that it works in safelist.relaxed as well, which doesn't by default have rel=nofollow
            Safelist relaxed = Safelist.Relaxed().PreserveRelativeLinks(true).AddEnforcedAttribute("a", "rel", "nofollow"
                );
            String clean3 = Org.Jsoup.Jsoup.Clean(html, "http://example.com/", relaxed);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://external.com/\" rel=\"nofollow\">One</a> <a href=\"/relative/\">Two</a> <a href=\"../other/\">Three</a> <a href=\"http://example.com/bar\">Four</a>"
                , clean3, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            NUnit.Framework.Assert.IsTrue(Org.Jsoup.Jsoup.IsValid(html, relaxed));
            String clean4 = Org.Jsoup.Jsoup.Clean(html, relaxed);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://external.com/\" rel=\"nofollow\">One</a> <a href=\"/relative/\">Two</a> <a href=\"../other/\">Three</a> <a href=\"http://example.com/bar\" rel=\"nofollow\">Four</a>"
                , clean4, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void NofollowComparesLinkHosts() {
            Safelist basic = Safelist.Basic();
            // A hostname that extends the base hostname is still external
            String external = Org.Jsoup.Jsoup.Clean("<a href='https://example.com.test/path'>Link</a>", "https://example.com"
                , basic);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"https://example.com.test/path\" rel=\"nofollow\">Link</a>"
                , external, failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
            // The base URI path, scheme, and port do not make another URL on the same host external
            String @internal = Org.Jsoup.Jsoup.Clean("<a href='http://example.com:8080/other'>Link</a>", "https://example.com:8443/path/page"
                , basic);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com:8080/other\">Link</a>", @internal
                , failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanonicalizesEnforcedAttributes() {
            Document customDirty = Org.Jsoup.Jsoup.Parse("<a REL='external'>One</a>", "", Org.Jsoup.Parser.Parser.HtmlParser
                ().Settings(ParseSettings.preserveCase));
            Cleaner customCleaner = new Cleaner(Safelist.None().AddTags("a").AddEnforcedAttribute("a", "rel", "external"
                ));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a rel=\"external\">One</a>", customCleaner.Clean(customDirty
                ).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void CanonicalizesNofollowEnforcedAttribute() {
            Document dirty = Org.Jsoup.Jsoup.Parse("<a href='http://external.com/' REL='nofollow'>One</a>", "", Org.Jsoup.Parser.Parser
                .HtmlParser().Settings(ParseSettings.preserveCase));
            Cleaner cleaner = new Cleaner(Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://external.com/\" rel=\"nofollow\">One</a>"
                , cleaner.Clean(dirty).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void PreservesMatchingSourceNofollowWhenEnforcementSuppressed() {
            Document dirty = Org.Jsoup.Jsoup.Parse("<a href='http://example.com/foo' REL='nofollow'>One</a>", "http://example.com/"
                , Org.Jsoup.Parser.Parser.HtmlParser().Settings(ParseSettings.preserveCase));
            Cleaner cleaner = new Cleaner(Safelist.Basic());
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<a href=\"http://example.com/foo\" REL=\"nofollow\">One</a>"
                , cleaner.Clean(dirty).Body().Html(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DiscardsSvgScriptData() {
            // https://github.com/jhy/jsoup/issues/2320
            Safelist svgOk = Safelist.None().AddTags("svg");
            String cleaned = Org.Jsoup.Jsoup.Clean("<svg><script> a < b </script></svg>", svgOk);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<svg></svg>", cleaned, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CanSupplyConfiguredTagset() {
            // https://github.com/jhy/jsoup/issues/2326
            // by default, iframe is data
            String input = "<iframe>content is <data></iframe>";
            Safelist safelist = Safelist.Relaxed().AddTags("iframe");
            String clean = Org.Jsoup.Jsoup.Clean(input, safelist);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<iframe>content is <data></iframe>", clean, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            Document doc = Org.Jsoup.Jsoup.Parse(input);
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", doc.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            // data is not text
            // can change to text
            TagSet tags = TagSet.Html();
            Org.Jsoup.Parser.Tag iframe = tags.ValueOf("iframe", Org.Jsoup.Parser.Parser.NamespaceHtml);
            iframe.Clear(Org.Jsoup.Parser.Tag.Data).Set(Org.Jsoup.Parser.Tag.RcData);
            Document doc2 = Org.Jsoup.Jsoup.Parse(input, Org.Jsoup.Parser.Parser.HtmlParser().TagSet(tags));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("content is <data>", doc2.Text(), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<iframe>content is &lt;data&gt;</iframe>", doc2.Body()
                .Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // text nodes are escaped
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<iframe>content is &lt;data&gt;</iframe>", doc2.Body()
                .Html(), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
            // can use cleaner with updated tagset
            Cleaner cleaner = new Cleaner(Safelist.Relaxed());
            String clean2 = cleaner.Clean(doc2).Body().Html();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("content is &lt;data&gt;", clean2, failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MalformedRawtext() {
            Safelist policy = Safelist.Basic().AddTags("style");
            String input = "<style></t</style><img>";
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("<style></t</style>", Org.Jsoup.Jsoup.Clean(input, policy
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }
    }
}
