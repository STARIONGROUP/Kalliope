// -------------------------------------------------------------------------------------------------
// <copyright file="ModelErrorExtensionsTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Tests
{
    using System;
    using System.Linq;

    using Kalliope.Core;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="ModelErrorExtensions"/>
    /// </summary>
    [TestFixture]
    public class ModelErrorExtensionsTestFixture
    {
        /// <summary>
        /// Verifies that the name of the class is the name of the XML element, unless there are attributes with other names
        /// </summary>
        [Test]
        public void Verify_that_the_names_of_the_elements_are_queried()
        {
            Assert.That(typeof(FactTypeRequiresReadingError).QueryElementNames(), Is.Not.Empty.And.Ordered);
            Assert.That(typeof(EntityType).QueryElementNames(), Is.EqualTo(new[] { "EntityType" }));
        }

        /// <summary>
        /// Verifies that the references of all the model errors are ordered and refer to a property or only to a type
        /// </summary>
        [Test]
        public void Verify_that_the_references_are_queried()
        {
            foreach (var modelError in DomainModel.QueryModelErrors())
            {
                var references = modelError.QueryReferences();

                Assert.That(references, Is.Not.Empty, modelError.Name);
                Assert.That(references.Select(x => x.ElementName), Is.Unique, modelError.Name);
                Assert.That(references.Select(x => x.HasProperties), Is.EqualTo(references.Select(x => x.SingleProperties.Count > 0 || x.ListProperties.Count > 0)), modelError.Name);
            }
        }

        /// <summary>
        /// Verifies that only the properties of the model error itself are queried
        /// </summary>
        [Test]
        public void Verify_that_the_properties_of_the_model_error_itself_are_queried()
        {
            var modelError = typeof(CalculatedPathValueParameterBindingError);

            Assert.That(modelError.QueryReferenceProperties().Select(x => x.Name), Is.EqualTo(new[] { "Parameter" }));
            Assert.That(modelError.QueryIntegerProperties(), Is.Empty);
            Assert.That(() => modelError.VerifyThatPropertiesCanBeRead(), Throws.Nothing);
            Assert.That(() => typeof(ModelError).VerifyThatPropertiesCanBeRead(), Throws.TypeOf<NotSupportedException>());
        }
    }
}
