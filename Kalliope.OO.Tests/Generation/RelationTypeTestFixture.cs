// -------------------------------------------------------------------------------------------------
// <copyright file="RelationTypeTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.Tests
{
    using System.IO;
    using System.Linq;

    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="RelationType"/> of a property, which is a custom property of the fact type
    /// </summary>
    [TestFixture]
    public class RelationTypeTestFixture
    {
        /// <summary>
        /// Verifies that the name of the <see cref="RelationType"/> is not case-sensitive, and that the default value is used for any
        /// other value and for a fact type without the custom property
        /// </summary>
        /// <param name="value">
        /// The value of the custom property, or null to leave the custom property out
        /// </param>
        /// <param name="expected">
        /// The expected <see cref="RelationType"/>
        /// </param>
        [TestCase("Composite", RelationType.Composite)]
        [TestCase(" composite ", RelationType.Composite)]
        [TestCase("Aggregation", RelationType.Aggregation)]
        [TestCase("Unknown", RelationType.Aggregation)]
        [TestCase("", RelationType.Aggregation)]
        [TestCase(null, RelationType.Aggregation)]
        public void Verify_that_the_relation_type_is_read_from_the_custom_property(string value, RelationType expected)
        {
            var ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "Talent.orm"));
            var classes = new ClassGenerator(ormRoot.Model, new GeneratorSettings()).Generate(ormRoot.Model.ObjectTypes.OfType<EntityType>());
            var property = classes.SelectMany(x => x.Properties).OfType<ReferenceProperty<EntityType>>().First(x => !(x.FactType is ImpliedFactType));

            if (value != null)
            {
                property.FactType.Extensions.Add(new CustomProperty
                {
                    Value = value,
                    CustomPropertyDefinition = new CustomPropertyDefinition { Category = "KALLIOPE", Name = "RelationshipType" }
                });
            }

            Assert.That(property.RelationType, Is.EqualTo(expected));
        }
    }
}
