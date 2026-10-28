/*
This file is part of jsoup, see NOTICE.txt in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;

namespace Org.Jsoup.Internal {
    public class NamespaceBindingsTest {
        [NUnit.Framework.Test]
        public virtual void RestoresBindingsAfterNestedScopes() {
            NamespaceBindings bindings = new NamespaceBindings();
            bindings.Put("xml", Org.Jsoup.Parser.Parser.NamespaceXml);
            bindings.Put("p", "/base");
            bindings.PushScope();
            bindings.ApplyDeclarations(new Org.Jsoup.Nodes.Attributes().Put("xmlns:p", (String)"/one"));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/one", bindings.Get("p"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            bindings.PushScope();
            bindings.ApplyDeclarations(new Org.Jsoup.Nodes.Attributes().Put("xmlns:p", (String)""));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("", bindings.Get("p"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            bindings.Put("q", "/two");
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/two", bindings.Get("q"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            bindings.PopScope();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/one", bindings.Get("p"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertNull(bindings.Get("q"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            bindings.PopScope();
            SharpenRuntime.Testing.JavaAssertions.AssertEquals("/base", bindings.Get("p"), failure => new NUnit.Framework.AssertionException(failure.Message
                , failure.InnerException));
            SharpenRuntime.Testing.JavaAssertions.AssertEquals(Org.Jsoup.Parser.Parser.NamespaceXml, bindings.Get("xml"
                ), failure => new NUnit.Framework.AssertionException(failure.Message, failure.InnerException));
        }

        [NUnit.Framework.Test]
        public virtual void StateGrowsLinearlyWithScopeDepth() {
            // each scope retains one marker and only its changed bindings
            int depth = 1_000;
            NamespaceBindings bindings = new NamespaceBindings();
            bindings.Put("xml", Org.Jsoup.Parser.Parser.NamespaceXml);
            for (int i = 0; i < depth; i++) {
                bindings.PushScope();
                bindings.Put("p" + i, "urn:" + i);
            }
            bindings.Put("p999", "urn:999");
            // unchanged bindings don't add change records
            NUnit.Framework.Assert.AreEqual(depth + 1, bindings.BindingCount());
            NUnit.Framework.Assert.AreEqual(depth * 2, bindings.ChangeCount());
            for (int i = 0; i < depth; i++) {
                bindings.PopScope();
            }
            NUnit.Framework.Assert.AreEqual(1, bindings.BindingCount());
            NUnit.Framework.Assert.AreEqual(0, bindings.ChangeCount());
        }

        [NUnit.Framework.Test]
        public virtual void RecognizesNamespaceDeclarations() {
            NUnit.Framework.Assert.IsTrue(NamespaceBindings.IsDeclaration("xmlns"));
            NUnit.Framework.Assert.IsTrue(NamespaceBindings.IsDeclaration("xmlns:p"));
            NUnit.Framework.Assert.IsFalse(NamespaceBindings.IsDeclaration("xml:lang"));
        }
    }
}
