// -------------------------------------------------------------------------------------------------
// <copyright file="OrmFormatTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2022-2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Xml.Tests
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;

    using Kalliope.DTO;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests to verify that files with a format that is not supported are rejected with an error that says why
    /// </summary>
    [TestFixture]
    public class OrmFormatTestFixture
    {
        /// <summary>
        /// Verifies that a file is rejected, and that the message says why, with and without validation
        /// </summary>
        /// <param name="content">
        /// The content of the file
        /// </param>
        /// <param name="reason">
        /// A part of the message that is specific for the reason
        /// </param>
        [TestCase("<r:ORM2 xmlns:r='http://schemas.neumont.edu/ORM/2006-01/ORMRoot'/>", "The ORM format with namespace 'http://schemas.neumont.edu/ORM/2006-01/ORMRoot' is not supported")]
        [TestCase("<r:ORM2 xmlns:r='http://schemas.neumont.edu/ORM/ORMRoot'/>", "The ORM format with namespace 'http://schemas.neumont.edu/ORM/ORMRoot' is not supported")]
        [TestCase("<ORM2/>", "The ORM format with namespace '' is not supported")]
        [TestCase("<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot'><o:ORMModel xmlns:o='http://schemas.neumont.edu/ORM/2006-01/ORMCore'/></ormRoot:ORM2>", "The ORM model format with namespace 'http://schemas.neumont.edu/ORM/2006-01/ORMCore' is not supported")]
        [TestCase("<o:ORMModel xmlns:o='http://schemas.neumont.edu/ORM/2006-04/ORMCore'/>", "The file has an ORMModel as root element")]
        [TestCase("<o:Other xmlns:o='http://schemas.neumont.edu/ORM/2006-04/ORMCore'/>", "The file is not an ORM file: the root element is 'o:Other'")]
        [TestCase("<html><body/></html>", "The file is not an ORM file: the root element is 'html'")]
        [TestCase("$DcilFile$", "The file is not an ORM file, it cannot be read as XML")]
        [TestCase(" ", "The file is not an ORM file, it cannot be read as XML")]
        public void Verify_that_a_file_with_another_format_is_rejected(string content, string reason)
        {
            Assert.That(() => Read(content), Throws.TypeOf<UnsupportedOrmFormatException>().With.Message.StartsWith(reason));
            Assert.That(() => Read(content, true), Throws.TypeOf<UnsupportedOrmFormatException>().With.Message.StartsWith(reason));
        }

        /// <summary>
        /// Verifies that the original error is available when the content is not XML
        /// </summary>
        [Test]
        public void Verify_that_the_xml_error_is_available_when_the_content_is_not_XML()
        {
            Assert.That(() => Read("$DcilFile$"), Throws.TypeOf<UnsupportedOrmFormatException>().With.InnerException.TypeOf<XmlException>());
        }

        /// <summary>
        /// Verifies that damaged XML in an ORM file is reported as such, and not as a format that is not supported
        /// </summary>
        [Test]
        public void Verify_that_damaged_XML_after_the_root_element_is_reported_as_an_XML_error()
        {
            Assert.That(() => Read("<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot'><broken>"), Throws.TypeOf<XmlException>());
        }

        /// <summary>
        /// Verifies that a supported file is read whichever namespace prefixes it uses
        /// </summary>
        /// <param name="content">
        /// The content of the file
        /// </param>
        [TestCase("<!-- comment --><ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot'><orm:ORMModel xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore' id='_M'/></ormRoot:ORM2>")]
        [TestCase("<x:ORM2 xmlns:x='http://schemas.neumont.edu/ORM/2006-04/ORMRoot'><y:ORMModel xmlns:y='http://schemas.neumont.edu/ORM/2006-04/ORMCore' id='_M'/></x:ORM2>")]
        [TestCase("<ORM2 xmlns='http://schemas.neumont.edu/ORM/2006-04/ORMRoot'><ORMModel xmlns='http://schemas.neumont.edu/ORM/2006-04/ORMCore' id='_M'/></ORM2>")]
        public void Verify_that_a_supported_file_is_read_with_any_namespace_prefix(string content)
        {
            var modelThings = Read(content);

            Assert.That(modelThings.OfType<OrmRoot>().Single().Model, Is.EqualTo("_M"));
            Assert.That(modelThings.OfType<OrmModel>().Single().Id, Is.EqualTo("_M"));
        }

        /// <summary>
        /// Reads the provided content
        /// </summary>
        /// <param name="content">
        /// The content of the file
        /// </param>
        /// <param name="validate">
        /// a value indicating whether the content is validated
        /// </param>
        /// <returns>
        /// The <see cref="ModelThing"/>s that are read
        /// </returns>
        private static List<ModelThing> Read(string content, bool validate = false)
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                return new OrmXmlReader().Read(stream, validate).ToList();
            }
        }
    }
}
