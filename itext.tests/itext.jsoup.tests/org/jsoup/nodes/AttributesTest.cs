/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.Collections.Generic;
using iText.Sharpen.Runtime;

namespace Org.Jsoup.Nodes {
    /// <summary>Tests for Attributes.</summary>
    /// <author>Jonathan Hedley</author>
    [NUnit.Framework.Category("UnitTest")]
    public class AttributesTest {
        [NUnit.Framework.Test]
        public virtual void Html() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("Tot", (String)"a&p");
            a.Put("Hello", (String)"There");
            a.Put("data-name", (String)"Jsoup");
            NUnit.Framework.Assert.AreEqual(3, a.Size());
            NUnit.Framework.Assert.IsTrue(a.HasKey("Tot"));
            NUnit.Framework.Assert.IsTrue(a.HasKey("Hello"));
            NUnit.Framework.Assert.IsTrue(a.HasKey("data-name"));
            NUnit.Framework.Assert.IsFalse(a.HasKey("tot"));
            NUnit.Framework.Assert.IsTrue(a.HasKeyIgnoreCase("tot"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("There", a.GetIgnoreCase("hEllo"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            IDictionary<String, String> dataset = a.GetDataset();
            NUnit.Framework.Assert.AreEqual(1, dataset.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Jsoup", iText.Sharpen.Runtime.JavaMap.Get(dataset
                , "name"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("", a.Get("tot"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a&p", a.Get("Tot"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a&p", a.GetIgnoreCase("tot"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" Tot=\"a&amp;p\" Hello=\"There\" data-name=\"Jsoup\""
                , a.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(a.Html(), a.ToString(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void MakesRepairedHtmlAttributeNameUnique() {
            // valid names are preserved and repaired collisions receive an underscore prefix
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("A=B", (String)"one");
            attributes.Put("a_b", (String)"two");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" _A_B=\"one\" a_b=\"two\"", attributes.Html(), 
                _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorRemovable() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("Tot", (String)"a&p");
            a.Put("Hello", (String)"There");
            a.Put("data-name", (String)"Jsoup");
            NUnit.Framework.Assert.IsTrue(a.HasKey("Tot"));
            JavaIterator<Org.Jsoup.Nodes.Attribute> iterator = iText.Sharpen.Runtime.JavaCollections.Iterator(a);
            Org.Jsoup.Nodes.Attribute attr = iterator.Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Tot", attr.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iterator.Remove();
            NUnit.Framework.Assert.AreEqual(2, a.Size());
            attr = iterator.Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Hello", attr.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("There", attr.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            // make sure that's flowing to the underlying attributes object
            NUnit.Framework.Assert.AreEqual(2, a.Size());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("There", a.Get("Hello"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(a.HasKey("Tot"));
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorUpdateable() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("Tot", (String)"a&p");
            a.Put("Hello", (String)"There");
            NUnit.Framework.Assert.IsFalse(a.HasKey("Foo"));
            JavaIterator<Org.Jsoup.Nodes.Attribute> iterator = iText.Sharpen.Runtime.JavaCollections.Iterator(a);
            Org.Jsoup.Nodes.Attribute attr = iterator.Next();
            attr.SetKey("Foo");
            attr = iterator.Next();
            attr.SetKey("Bar");
            attr.SetValue((String)"Qux");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("a&p", a.Get("Foo"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Qux", a.Get("Bar"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(a.HasKey("Tot"));
            NUnit.Framework.Assert.IsFalse(a.HasKey("Hello"));
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorHasNext() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("Tot", (String)"1");
            a.Put("Hello", (String)"2");
            a.Put("data-name", (String)"3");
            int seen = 0;
            foreach (Org.Jsoup.Nodes.Attribute attribute in a) {
                seen++;
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(seen.ToString(), attribute.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
            }
            NUnit.Framework.Assert.AreEqual(3, seen);
        }

        [NUnit.Framework.Test]
        public virtual void TestIterator() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            String[][] datas = new String[][] { new String[] { "Tot", "raul" }, new String[] { "Hello", "pismuth" }, new 
                String[] { "data-name", "Jsoup" } };
            foreach (String[] atts in datas) {
                a.Put(atts[0], (String)atts[1]);
            }
            JavaIterator<Org.Jsoup.Nodes.Attribute> iterator = iText.Sharpen.Runtime.JavaCollections.Iterator(a);
            NUnit.Framework.Assert.IsTrue(iterator.HasNext());
            int i = 0;
            foreach (Org.Jsoup.Nodes.Attribute attribute in a) {
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(datas[i][0], attribute.Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(datas[i][1], attribute.Value, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                    , _failure_.InnerException));
                i++;
            }
            NUnit.Framework.Assert.AreEqual(datas.Length, i);
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorSkipsInternal() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("One", (String)"One");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("baseUri"), (String)"example.com");
            a.Put("Two", (String)"Two");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("another"), (String)"example.com");
            JavaIterator<Org.Jsoup.Nodes.Attribute> it = iText.Sharpen.Runtime.JavaCollections.Iterator(a);
            NUnit.Framework.Assert.IsTrue(it.HasNext());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", it.Next().Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsTrue(it.HasNext());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", it.Next().Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            NUnit.Framework.Assert.IsFalse(it.HasNext());
            int seen = 0;
            foreach (Org.Jsoup.Nodes.Attribute attribute in a) {
                seen++;
            }
            NUnit.Framework.Assert.AreEqual(2, seen);
        }

        [NUnit.Framework.Test]
        public virtual void IteratorThrows() {
            Org.Jsoup.Nodes.Attributes attrs = new Org.Jsoup.Nodes.Attributes();
            attrs.Put("One", (String)"one").Put("Two", (String)"two");
            JavaIterator<Org.Jsoup.Nodes.Attribute> it = iText.Sharpen.Runtime.JavaCollections.Iterator(attrs);
            int seen = 0;
            while (it.HasNext()) {
                it.Next();
                seen++;
            }
            NUnit.Framework.Assert.IsFalse(it.HasNext());
            NUnit.Framework.Assert.AreEqual(2, seen);
            bool threw = false;
            try {
                Org.Jsoup.Nodes.Attribute next = it.Next();
                NUnit.Framework.Assert.IsNotNull(next);
            }
            catch (NullReferenceException) {
                // not hit
                threw = true;
            }
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void TestListSkipsInternal() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("One", (String)"One");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("baseUri"), (String)"example.com");
            a.Put("Two", (String)"Two");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("another"), (String)"example.com");
            IList<Org.Jsoup.Nodes.Attribute> attributes = a.AsList();
            NUnit.Framework.Assert.AreEqual(2, attributes.Count);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("One", attributes[0].Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Two", attributes[1].Key, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void HtmlSkipsInternals() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("One", (String)"One");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("baseUri"), (String)"example.com");
            a.Put("Two", (String)"Two");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("another"), (String)"example.com");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" One=\"One\" Two=\"Two\"", a.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorEmpty() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            JavaIterator<Org.Jsoup.Nodes.Attribute> iterator = iText.Sharpen.Runtime.JavaCollections.Iterator(a);
            NUnit.Framework.Assert.IsFalse(iterator.HasNext());
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorRemove() {
            String html = "<div 1=1 2=2 3=3 4=4>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.ExpectFirst("div");
            Org.Jsoup.Nodes.Attributes attrs = el.Attributes();
            JavaIterator<Org.Jsoup.Nodes.Attribute> iter = iText.Sharpen.Runtime.JavaCollections.Iterator(attrs);
            int seen = 0;
            while (iter.HasNext()) {
                seen++;
                Org.Jsoup.Nodes.Attribute attr = iter.Next();
                iter.Remove();
            }
            NUnit.Framework.Assert.AreEqual(4, seen);
            NUnit.Framework.Assert.AreEqual(0, attrs.Size());
            NUnit.Framework.Assert.AreEqual(0, el.AttributesSize());
        }

        [NUnit.Framework.Test]
        public virtual void TestIteratorRemoveConcurrentException() {
            String html = "<div 1=1 2=2 3=3 4=4>";
            Document doc = Org.Jsoup.Jsoup.Parse(html);
            Element el = doc.ExpectFirst("div");
            Org.Jsoup.Nodes.Attributes attrs = el.Attributes();
            JavaIterator<Org.Jsoup.Nodes.Attribute> iter = iText.Sharpen.Runtime.JavaCollections.Iterator(attrs);
            int seen = 0;
            bool threw = false;
            try {
                while (iter.HasNext()) {
                    seen++;
                    Org.Jsoup.Nodes.Attribute next = iter.Next();
                    el.RemoveAttr(next.Key);
                }
            }
            catch (InvalidOperationException) {
                threw = true;
            }
            NUnit.Framework.Assert.AreEqual(1, seen);
            NUnit.Framework.Assert.IsTrue(threw);
        }

        [NUnit.Framework.Test]
        public virtual void RemoveCaseSensitive() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("Tot", (String)"a&p");
            a.Put("tot", (String)"one");
            a.Put("Hello", (String)"There");
            a.Put("hello", (String)"There");
            a.Put("data-name", (String)"Jsoup");
            NUnit.Framework.Assert.AreEqual(5, a.Size());
            a.Remove("Tot");
            a.Remove("Hello");
            NUnit.Framework.Assert.AreEqual(3, a.Size());
            NUnit.Framework.Assert.IsTrue(a.HasKey("tot"));
            NUnit.Framework.Assert.IsFalse(a.HasKey("Tot"));
        }

        [NUnit.Framework.Test]
        public virtual void TestSetKeyConsistency() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("a", (String)"a");
            foreach (Org.Jsoup.Nodes.Attribute at in a) {
                at.SetKey("b");
            }
            NUnit.Framework.Assert.IsFalse(a.HasKey("a"), "Attribute 'a' not correctly removed");
            NUnit.Framework.Assert.IsTrue(a.HasKey("b"), "Attribute 'b' not present after renaming");
        }

        [NUnit.Framework.Test]
        public virtual void TestBoolean() {
            Org.Jsoup.Nodes.Attributes ats = new Org.Jsoup.Nodes.Attributes();
            ats.Put("a", (String)"a");
            ats.Put("B", (String)"b");
            ats.Put("c", null);
            NUnit.Framework.Assert.IsTrue(ats.HasDeclaredValueForKey("a"));
            NUnit.Framework.Assert.IsFalse(ats.HasDeclaredValueForKey("A"));
            NUnit.Framework.Assert.IsTrue(ats.HasDeclaredValueForKeyIgnoreCase("A"));
            NUnit.Framework.Assert.IsFalse(ats.HasDeclaredValueForKey("c"));
            NUnit.Framework.Assert.IsFalse(ats.HasDeclaredValueForKey("C"));
            NUnit.Framework.Assert.IsFalse(ats.HasDeclaredValueForKeyIgnoreCase("C"));
        }

        [NUnit.Framework.Test]
        public virtual void TestSizeWhenHasInternal() {
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put("One", (String)"One");
            a.Put("Two", (String)"Two");
            NUnit.Framework.Assert.AreEqual(2, a.Size());
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("baseUri"), (String)"example.com");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("another"), (String)"example.com");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("last"), (String)"example.com");
            a.Remove(Org.Jsoup.Nodes.Attributes.InternalKey("last"));
            NUnit.Framework.Assert.AreEqual(2, a.Size());
            NUnit.Framework.Assert.AreEqual(2, a.AsList().Count);
        }

        // excluded from lists
        [NUnit.Framework.Test]
        public virtual void SourceRangesUseVisibleAttributeSlots() {
            Element source = Org.Jsoup.Jsoup.Parse("<p one=1 two=2>", Org.Jsoup.Parser.Parser.HtmlParser().SetTrackPosition
                (true)).ExpectFirst("p");
            Org.Jsoup.Nodes.Range.AttributeRange oneRange = source.Attributes().SourceRange("one");
            Org.Jsoup.Nodes.Range.AttributeRange twoRange = source.Attributes().SourceRange("two");
            Org.Jsoup.Nodes.Attributes a = new Org.Jsoup.Nodes.Attributes();
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("before"), (String)"x");
            a.Put("one", (String)"1");
            a.Put(Org.Jsoup.Nodes.Attributes.InternalKey("middle"), (String)"y");
            a.Put("two", (String)"2");
            a.SourceRange("one", oneRange);
            a.SourceRange("two", twoRange);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(oneRange, a.SourceRange("one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, a.SourceRange("two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            a.Remove(Org.Jsoup.Nodes.Attributes.InternalKey("before"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(oneRange, a.SourceRange("one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, a.SourceRange("two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            a.Remove(Org.Jsoup.Nodes.Attributes.InternalKey("middle"));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(oneRange, a.SourceRange("one"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, a.SourceRange("two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            a.Remove("one");
            NUnit.Framework.Assert.IsFalse(a.SourceRange("one").IsTracked());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(twoRange, a.SourceRange("two"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void TestBooleans() {
            // want unknown=null, and known like async=null, async="", and async=async to collapse
            String html = "<a foo bar=\"\" async=async qux=qux defer=deferring ismap inert=\"\">";
            Element el = Org.Jsoup.Jsoup.Parse(html).SelectFirst("a");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" foo bar=\"\" async qux=\"qux\" defer=\"deferring\" ismap inert"
                , el.Attributes().Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message, _failure_.InnerException)
                );
        }

        [NUnit.Framework.Test]
        public virtual void BooleanNullAttributesConsistent() {
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("key", null);
            Org.Jsoup.Nodes.Attribute attribute = iText.Sharpen.Runtime.JavaCollections.Iterator(attributes).Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("key", attribute.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" key", attributes.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BooleanEmptyString() {
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("checked", (String)"");
            Org.Jsoup.Nodes.Attribute attribute = iText.Sharpen.Runtime.JavaCollections.Iterator(attributes).Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("checked", attribute.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" checked", attributes.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void BooleanCaseInsensitive() {
            Org.Jsoup.Nodes.Attributes attributes = new Org.Jsoup.Nodes.Attributes();
            attributes.Put("checked", (String)"CHECKED");
            Org.Jsoup.Nodes.Attribute attribute = iText.Sharpen.Runtime.JavaCollections.Iterator(attributes).Next();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("checked", attribute.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(" checked", attributes.Html(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void EqualsIsOrderInsensitive() {
            Org.Jsoup.Nodes.Attributes one = new Org.Jsoup.Nodes.Attributes().Add("Key1", (String)"Val1").Add("Key2", 
                (String)"Val2").Add("Key3", null);
            Org.Jsoup.Nodes.Attributes two = new Org.Jsoup.Nodes.Attributes().Add("Key1", (String)"Val1").Add("Key2", 
                (String)"Val2").Add("Key3", null);
            Org.Jsoup.Nodes.Attributes three = new Org.Jsoup.Nodes.Attributes().Add("Key2", (String)"Val2").Add("Key3"
                , null).Add("Key1", (String)"Val1");
            Org.Jsoup.Nodes.Attributes four = new Org.Jsoup.Nodes.Attributes().Add("Key1", (String)"Val1").Add("Key2", 
                (String)"Val2").Add("Key3", null).Add("Key4", (String)"Val4");
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(one, one.Clone(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(one, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(two, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(one, three, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(two, three, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(three, three, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(three, three.Clone(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(four, four, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(four, four.Clone(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(one, four, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CloneAttributes() {
            Org.Jsoup.Nodes.Attributes one = new Org.Jsoup.Nodes.Attributes().Add("Key1", (String)"Val1").Add("Key2", 
                (String)"Val2").Add("Key3", null);
            Org.Jsoup.Nodes.Attributes two = one.Clone();
            NUnit.Framework.Assert.AreEqual(3, two.Size());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals("Val2", two.Get("Key2"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(one, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            two.Add("Key4", (String)"Val4");
            NUnit.Framework.Assert.AreEqual(4, two.Size());
            NUnit.Framework.Assert.AreEqual(3, one.Size());
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotEquals(one, two, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void CloneGetsUniqueUserDataMap() {
            Org.Jsoup.Nodes.Attributes one = new Org.Jsoup.Nodes.Attributes();
            String data = "Hello";
            one.UserData("data", data);
            Org.Jsoup.Nodes.Attributes two = one.Clone();
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertSame(two.UserData("data"), one.UserData("data"), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertNotSame(two.UserData(), one.UserData(), _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void DontCloneNullUserData() {
            // https://github.com/jhy/jsoup/issues/2356
            Element span1 = Org.Jsoup.Jsoup.Parse("<span id=1></span>").ExpectFirst("span");
            Org.Jsoup.Nodes.Attributes attrs1 = span1.Attributes();
            NUnit.Framework.Assert.IsFalse(attrs1.IsEmpty());
            span1.RemoveAttr("id");
            NUnit.Framework.Assert.IsTrue(attrs1.IsEmpty());
            Element span2 = ((Element)span1.Clone());
            Org.Jsoup.Nodes.Attributes attrs2 = span2.Attributes();
            NUnit.Framework.Assert.IsTrue(attrs2.IsEmpty());
        }

        [NUnit.Framework.Test]
        public virtual void SizeDoesNotIncludeInternal() {
            Element el = new Element("el");
            Org.Jsoup.Nodes.Attributes attrs = el.Attributes();
            NUnit.Framework.Assert.AreEqual(0, attrs.Size());
            NUnit.Framework.Assert.IsTrue(attrs.IsEmpty());
            attrs.UserData("foo", "bar");
            attrs.Put(Org.Jsoup.Nodes.Attributes.InternalKey("qux"), (String)"bar");
            NUnit.Framework.Assert.AreEqual(0, attrs.Size());
            NUnit.Framework.Assert.AreEqual(2, attrs.size);
            NUnit.Framework.Assert.IsTrue(attrs.IsEmpty());
            attrs.Put("foo", (String)"bar");
            attrs.Put("qux", (String)"bar");
            NUnit.Framework.Assert.AreEqual(2, attrs.Size());
            NUnit.Framework.Assert.AreEqual(4, attrs.size);
            el.ClearAttributes();
            NUnit.Framework.Assert.AreEqual(0, attrs.Size());
            NUnit.Framework.Assert.AreEqual(2, attrs.size);
            // we keep the internals
            NUnit.Framework.Assert.IsTrue(attrs.IsEmpty());
        }
    }
}
