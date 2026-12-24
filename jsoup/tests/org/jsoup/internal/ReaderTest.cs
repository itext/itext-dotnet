/*
This file is part of jsoup, see LICENSE in the root of the repository.
It may contain modifications beyond the original version.
*/
using System;
using System.IO;
using System.Text;
using Org.Jsoup.Parser;

namespace Org.Jsoup.Internal {
    [NUnit.Framework.Category("UnitTest")]
    public class ReaderTest {
        [NUnit.Framework.Test]
        public virtual void ReaderOfStringAndFile() {
            // make sure that reading from a String and from a File produce the same bytes
            String path = Org.Jsoup.Integration.ParseTest.GetPath("/fuzztests/garble.html");
            byte[] bytes = File.ReadAllBytes(path);
            String fromBytes = iText.Sharpen.Runtime.JavaString.FromBytes(bytes, Encoding.UTF8);
            StreamReader streamReader = GetReader(path);
            String fromStream = GetString(streamReader);
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(fromBytes, fromStream, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
            StreamReader reader2 = GetReader(path);
            CharacterReader cr = new CharacterReader(reader2);
            String fullRead = cr.ConsumeTo('X');
            // does not exist in input
            iText.Sharpen.Runtime.Testing.JavaAssertions.AssertEquals(fromBytes, fullRead, _failure_ => new NUnit.Framework.AssertionException(_failure_.Message
                , _failure_.InnerException));
        }

        private static String GetString(StreamReader streamReader) {
            // read streamreader to a string:
            StringBuilder builder = new StringBuilder();
            char[] cbuffer = new char[1024];
            int read;
            while ((read = iText.Sharpen.Runtime.JavaIO.Read(streamReader, cbuffer)) != -1) {
                builder.Append(cbuffer, 0, read);
            }
            return builder.ToString();
        }

        private static StreamReader GetReader(String path) {
            // set up a chain as in when we parse: simplebufferedinput -> controllableinputstream -> simplestreamreader -> characterreader
            SimpleBufferedInput input = new SimpleBufferedInput(iText.Sharpen.Runtime.JavaFiles.NewInputStream(path));
            ControllableInputStream stream = ControllableInputStream.Wrap(input, 0);
            return new StreamReader(stream, Encoding.UTF8);
        }
    }
}
