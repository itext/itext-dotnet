using iText.IO.Resolver.Resource;
using iText.Test;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;

namespace itext.io.tests.itext.io.resolver.resource
{


    namespace iText.IO.Resolver.Resource
    {
        [NUnit.Framework.Category("UnitTest")]
        internal class RequestSettingsManuallyPortedTest : ExtendedITextTest
        {
            [NUnit.Framework.Test]
            public void copyConstructorTest()
            {
                RequestSettings original = new RequestSettings()
                .WithConnectTimeout(1000)
                .WithReadTimeout(2000)
                .WithResourceSizeByteLimit(5_000_000)
                .WithRedirectIterationLimit(5)
                .WithUrlFilter(url => url.Host.Equals("example.com"))
                .WithRedirectFilter((from, to) => from.Host.Equals(to.Host),
                        (from, to) => "Redirect from " + from + " to " + to + " is not allowed")
                .WithRequestHeader("Header1", "Value1")
                .WithRequestContent(new byte[] { 1, 2, 3 })
                .WithSslContext((sender, certificate, chain, sslPolicyErrors) => true);
                RequestSettings copy = new RequestSettings(original);

                Assert.AreEqual(original.GetConnectTimeout(), copy.GetConnectTimeout());
                Assert.AreEqual(original.GetReadTimeout(), copy.GetReadTimeout());
                Assert.AreEqual(original.GetResourceSizeByteLimit(), copy.GetResourceSizeByteLimit());
                Assert.AreEqual(original.GetMaxRedirects(), copy.GetMaxRedirects());
                Assert.AreEqual(original.GetUrlFilter(), copy.GetUrlFilter());
                Assert.AreEqual(original.GetRedirectFilter(), copy.GetRedirectFilter());
                Assert.AreEqual(original.GetRedirectMessageFunction(), copy.GetRedirectMessageFunction());
                Assert.AreEqual(original.GetRequestHeaders(), copy.GetRequestHeaders());
                Assert.AreEqual(original.GetSslContext(), copy.GetSslContext());
                Assert.AreEqual(original.GetRequestContent(), copy.GetRequestContent());

                copy.WithRequestContent(new byte[] { 4, 5, 6 });
                Assert.AreNotEqual(original.GetRequestContent(), copy.GetRequestContent());

                Assert.AreNotEqual(original, copy);
                Assert.AreNotEqual(original.GetHashCode(), copy.GetHashCode());

                copy.WithRequestHeader("Header1", "Value2");
                Assert.AreNotEqual(original.GetRequestHeaders(), copy.GetRequestHeaders());
                Assert.AreNotEqual(original, copy);
            }
        }
    }
}
