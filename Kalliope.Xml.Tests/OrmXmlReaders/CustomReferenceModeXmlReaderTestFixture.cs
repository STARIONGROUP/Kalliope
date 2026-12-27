// -------------------------------------------------------------------------------------------------
// <copyright file="CustomReferenceModeXmlReaderTestFixture.cs" company="Starion Group S.A.">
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
    using System.IO;
    using System.Linq;
    using System.Text;

    using Kalliope.Dal;
    using Kalliope.DTO;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests to verify that the format string and the default data type of a <see cref="CustomReferenceMode"/> are read
    /// </summary>
    [TestFixture]
    public class CustomReferenceModeXmlReaderTestFixture
    {
        /// <summary>
        /// Verifies that the format string is read, and that the kind that directly follows it is read as well
        /// </summary>
        /// <param name="customFormatString">
        /// The XML of the format string
        /// </param>
        /// <param name="expected">
        /// The expected format string
        /// </param>
        [TestCase("<orm:CustomFormatString>{0}{1}</orm:CustomFormatString>", "{0}{1}")]
        [TestCase("<orm:CustomFormatString>{0} &amp; {1}</orm:CustomFormatString>", "{0} & {1}")]
        [TestCase("<orm:CustomFormatString> {0} {1} </orm:CustomFormatString>", " {0} {1} ")]
        [TestCase("<orm:CustomFormatString></orm:CustomFormatString>", "")]
        [TestCase("<orm:CustomFormatString />", "")]
        [TestCase("", null)]
        public void Verify_that_the_format_string_and_the_kind_are_read(string customFormatString, string expected)
        {
            var content = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore'>"
                          + "<orm:ORMModel id='_M'><orm:CustomReferenceModes><orm:CustomReferenceMode id='_C' Name='.id'>"
                          + customFormatString
                          + "<orm:Kind ref='_K'/></orm:CustomReferenceMode></orm:CustomReferenceModes></orm:ORMModel></ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                var customReferenceMode = new OrmXmlReader { Strict = true }.Read(stream).OfType<CustomReferenceMode>().Single();

                Assert.That(customReferenceMode.CustomFormatString, Is.EqualTo(expected));
                Assert.That(customReferenceMode.Kind, Is.EqualTo("_K"));
            }
        }

        /// <summary>
        /// Verifies that the default data type is read, and that it refers to the data type in the object graph
        /// </summary>
        [Test]
        public void Verify_that_the_default_data_type_is_read()
        {
            var content = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore'>"
                          + "<orm:ORMModel id='_M'><orm:DataTypes><orm:VariableLengthTextDataType id='_D'/></orm:DataTypes>"
                          + "<orm:CustomReferenceModes><orm:CustomReferenceMode id='_C1' Name='.id'><orm:Kind ref='_K'/><orm:DefaultDataType ref='_D'/></orm:CustomReferenceMode>"
                          + "<orm:CustomReferenceMode id='_C2' Name='.nr'><orm:Kind ref='_K'/></orm:CustomReferenceMode></orm:CustomReferenceModes>"
                          + "<orm:ReferenceModeKinds><orm:ReferenceModeKind id='_K' FormatString='{0}_{1}' ReferenceModeType='Popular'/></orm:ReferenceModeKinds></orm:ORMModel></ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                var modelThings = new OrmXmlReader { Strict = true }.Read(stream).ToList();

                Assert.That(modelThings.OfType<CustomReferenceMode>().Select(x => x.DefaultDataType), Is.EqualTo(new[] { "_D", null }));

                var assembler = new Assembler();
                assembler.Synchronize(modelThings);

                var customReferenceMode = (Core.CustomReferenceMode)assembler.Cache["_C1"].Value;

                Assert.That(customReferenceMode.DefaultDataType, Is.SameAs(assembler.Cache["_D"].Value));
                Assert.That(customReferenceMode.Kind.Id, Is.EqualTo("_K"));
            }
        }

        /// <summary>
        /// Verifies that the default data type is not set when the element does not refer to a data type
        /// </summary>
        /// <param name="defaultDataType">
        /// The XML of the default data type
        /// </param>
        [TestCase("<orm:DefaultDataType/>")]
        [TestCase("<orm:DefaultDataType ref=''/>")]
        public void Verify_that_a_default_data_type_without_a_reference_is_not_set(string defaultDataType)
        {
            var content = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore'>"
                          + "<orm:ORMModel id='_M'><orm:CustomReferenceModes><orm:CustomReferenceMode id='_C' Name='.id'><orm:Kind ref='_K'/>"
                          + defaultDataType
                          + "</orm:CustomReferenceMode></orm:CustomReferenceModes></orm:ORMModel></ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(content)))
            {
                var customReferenceMode = new OrmXmlReader { Strict = true }.Read(stream).OfType<CustomReferenceMode>().Single();

                Assert.That(customReferenceMode.DefaultDataType, Is.Null);
                Assert.That(customReferenceMode.Kind, Is.EqualTo("_K"));
            }
        }

        /// <summary>
        /// Verifies that the format strings in a model that is saved by NORMA are available in the object graph
        /// </summary>
        [Test]
        public void Verify_that_the_format_strings_of_a_NORMA_model_are_available_in_the_object_graph()
        {
            var ormFileReader = new OrmFileReader { OrmXmlReader = new OrmXmlReader() };

            ormFileReader.Read(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NORMA", "Oial", "OialModel", "OIAL.orm"));

            var customReferenceModes = ormFileReader.Assembler.Cache.Values.Select(x => x.Value).OfType<Core.CustomReferenceMode>().ToList();

            Assert.That(customReferenceModes.Select(x => x.Name), Is.EquivalentTo(new[] { ".id", ".name" }));
            Assert.That(customReferenceModes.Select(x => x.CustomFormatString), Is.All.EqualTo("{0}{1}"));
        }
    }
}
