// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorXmlReaderGeneratorTestFixture.cs" company="Starion Group S.A.">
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
    using System;
    using System.IO;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Generator.Generators;
    using Kalliope.Generator.Helpers;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="ModelErrorXmlReaderGenerator"/>
    /// </summary>
    [TestFixture]
    public class ModelErrorXmlReaderGeneratorTestFixture
    {
        /// <summary>
        /// The <see cref="ModelErrorXmlReaderGenerator"/> that is tested
        /// </summary>
        private ModelErrorXmlReaderGenerator generator;

        /// <summary>
        /// The directory to which the readers are generated
        /// </summary>
        private DirectoryInfo outputDirectory;

        /// <summary>
        /// Creates the <see cref="ModelErrorXmlReaderGenerator"/> and the output directory
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.outputDirectory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory).CreateSubdirectory("AutoGenModelErrorReaders");

            this.generator = new ModelErrorXmlReaderGenerator();
            this.generator.LoadTemplates();
        }

        /// <summary>
        /// Verifies that a reader is generated for each model error that can be read, and the factory
        /// </summary>
        [Test]
        public void Verify_that_the_readers_and_the_factory_are_generated()
        {
            this.generator.Generate(this.outputDirectory);

            Assert.That(this.outputDirectory.EnumerateFiles("*.cs").Count(), Is.EqualTo(DomainModel.QueryModelErrors().Count + 1));
        }

        /// <summary>
        /// Verifies that a generated reader is as expected
        /// </summary>
        /// <param name="name">
        /// The name of the model error
        /// </param>
        [TestCase("CalculatedPathValueParameterBindingError")]
        [TestCase("CompatibleRolePlayerTypeError")]
        [TestCase("ExclusionContradictsEqualityError")]
        [TestCase("FrequencyConstraintContradictsInternalUniquenessConstraintError")]
        public void Verify_that_a_generated_reader_is_as_expected(string name)
        {
            var modelError = DomainModel.QueryModelErrors().Single(x => x.Name == name);

            var expected = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Expected", "AutoGenModelErrorReaders", $"{name}XmlReader.cs"));

            Assert.That(StringNormalization.NormalizeLineEndings(this.generator.GenerateReader(modelError)), Is.EqualTo(StringNormalization.NormalizeLineEndings(expected)));
        }

        /// <summary>
        /// Verifies that a reference to a type or a property that does not exist is reported, instead of code that does not compile
        /// </summary>
        /// <param name="typeName">
        /// The name of the type that has the error
        /// </param>
        /// <param name="propertyName">
        /// The name of the property that refers to the error
        /// </param>
        [TestCase("DoesNotExist", "ReadingRequiredError")]
        [TestCase("FactType", "DoesNotExist")]
        [TestCase("FactType", "ImpliedInternalUniquenessConstraintError")]
        [TestCase("FactType", "Roles")]
        public void Verify_that_an_incorrect_reference_is_reported(string typeName, string propertyName)
        {
            var attribute = new ModelErrorReferenceAttribute("Fact", typeName, propertyName);

            Assert.That(() => new ModelErrorReference(typeof(FactTypeRequiresReadingError), attribute), Throws.TypeOf<InvalidOperationException>());
        }

        /// <summary>
        /// Verifies that a model error with a property that cannot be read is reported
        /// </summary>
        [Test]
        public void Verify_that_a_property_that_cannot_be_read_is_reported()
        {
            Assert.That(() => this.generator.GenerateReader(typeof(ModelError)), Throws.TypeOf<NotSupportedException>());
        }

        /// <summary>
        /// Verifies that the generated factory is as expected
        /// </summary>
        [Test]
        public void Verify_that_the_generated_factory_is_as_expected()
        {
            var expected = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "Expected", "AutoGenModelErrorReaders", "ModelErrorXmlReaderFactory.cs"));

            Assert.That(StringNormalization.NormalizeLineEndings(this.generator.GenerateFactory(DomainModel.QueryModelErrors())), Is.EqualTo(StringNormalization.NormalizeLineEndings(expected)));
        }
    }
}
