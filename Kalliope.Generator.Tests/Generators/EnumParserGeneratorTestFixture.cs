// -------------------------------------------------------------------------------------------------
// <copyright file="EnumParserGeneratorTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Tests.Generators
{
    using System.IO;
    using System.Linq;

    using Kalliope.Generator.Generators;
    using Kalliope.Generator.Helpers;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="EnumParserGenerator"/>
    /// </summary>
    [TestFixture]
    public class EnumParserGeneratorTestFixture
    {
        /// <summary>
        /// The <see cref="EnumParserGenerator"/> that is tested
        /// </summary>
        private EnumParserGenerator generator;

        /// <summary>
        /// The directory to which the parsers are generated
        /// </summary>
        private DirectoryInfo outputDirectory;

        /// <summary>
        /// Creates the <see cref="EnumParserGenerator"/> and the output directory
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.outputDirectory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory).CreateSubdirectory("AutoGenEnumParsers");

            this.generator = new EnumParserGenerator();
            this.generator.LoadTemplates();
        }

        /// <summary>
        /// Verifies that a parser is generated for each enumeration, and the methods of the XML readers
        /// </summary>
        [Test]
        public void Verify_that_the_parsers_and_the_reader_are_generated()
        {
            this.generator.Generate(this.outputDirectory);

            Assert.That(this.outputDirectory.EnumerateFiles("*.cs").Count(), Is.EqualTo(DomainModel.QueryEnumerations().Count + 1));
        }

        /// <summary>
        /// Verifies that a generated parser is as expected: for names with a different length, for names that are distinguished by a
        /// character, and for names that are C# keywords
        /// </summary>
        /// <param name="name">
        /// The name of the enumeration
        /// </param>
        [TestCase("ConstraintModality")]
        [TestCase("NameGeneratorUninitializedBoolean")]
        [TestCase("RingConstraintType")]
        public void Verify_that_a_generated_parser_is_as_expected(string name)
        {
            var enumeration = DomainModel.QueryEnumerations().Single(x => x.Name == name);

            var expected = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Expected", "AutoGenEnumParsers", $"{name}Parser.cs"));

            Assert.That(StringNormalization.NormalizeLineEndings(this.generator.GenerateParser(enumeration)), Is.EqualTo(StringNormalization.NormalizeLineEndings(expected)));
        }

        /// <summary>
        /// Verifies that the generated methods of the XML readers are as expected
        /// </summary>
        [Test]
        public void Verify_that_the_generated_methods_of_the_readers_are_as_expected()
        {
            var expected = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Expected", "AutoGenEnumParsers", "ModelThingXmlReader.cs"));

            Assert.That(StringNormalization.NormalizeLineEndings(this.generator.GenerateReader(DomainModel.QueryEnumerations())), Is.EqualTo(StringNormalization.NormalizeLineEndings(expected)));
        }
    }
}
