// -------------------------------------------------------------------------------------------------
// <copyright file="UnaryPropertyTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.Tests.Generation
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the boolean property of a unary fact type
    /// </summary>
    [TestFixture]
    public class UnaryPropertyTestFixture
    {
        /// <summary>
        /// Verifies that a unary fact type has one boolean property, and that its negation has none
        /// </summary>
        [Test]
        public void Verify_that_a_unary_fact_type_has_a_boolean_property()
        {
            var properties = GenerateClasses(Load("DynamicRulesAndDefaults.orm")).Single(x => x.Name == "Ticket").Properties.OfType<UnaryProperty>().ToList();

            Assert.That(properties.Select(x => x.Name), Is.EqualTo(new[] { "IsArchived", "IsOpen", "IsUrgent" }));
            Assert.That(properties.Select(x => x.DataType), Is.All.EqualTo("bool"));
            Assert.That(properties.Select(x => x.OrmDataType), Is.All.TypeOf<TrueOrFalseLogicalDataType>());
            Assert.That(properties.Select(x => x.IsImplicitBooleanValue), Is.All.True);
            Assert.That(properties.Select(x => x.IsEnumerable), Is.All.False);
            Assert.That(properties.Select(x => x.IsPartOfIdentifier), Is.All.False);
            Assert.That(properties.Select(x => x.UniqueId), Is.Unique);
        }

        /// <summary>
        /// Verifies that the value is only mandatory when the pattern requires it. An obligation can be violated
        /// </summary>
        /// <param name="pattern">
        /// The <see cref="UnaryValuePattern"/>
        /// </param>
        /// <param name="expected">
        /// The expected <see cref="Multiplicity"/>
        /// </param>
        [TestCase(UnaryValuePattern.OptionalWithoutNegation, Multiplicity.ZeroToOne)]
        [TestCase(UnaryValuePattern.OptionalWithoutNegationDefaultTrue, Multiplicity.ZeroToOne)]
        [TestCase(UnaryValuePattern.OptionalWithNegation, Multiplicity.ZeroToOne)]
        [TestCase(UnaryValuePattern.RequiredWithNegation, Multiplicity.ExactlyOne)]
        [TestCase(UnaryValuePattern.RequiredWithNegationDefaultTrue, Multiplicity.ExactlyOne)]
        [TestCase(UnaryValuePattern.RequiredWithNegationDefaultFalse, Multiplicity.ExactlyOne)]
        [TestCase(UnaryValuePattern.DeonticRequiredWithNegation, Multiplicity.ZeroToOne)]
        public void Verify_that_the_pattern_determines_whether_the_value_is_mandatory(UnaryValuePattern pattern, Multiplicity expected)
        {
            var ormRoot = Load("DynamicRulesAndDefaults.orm");
            ormRoot.Model.FactTypes.Single(x => x.Name == "TicketIsOpen").UnaryPattern = pattern;

            var property = GenerateClasses(ormRoot).Single(x => x.Name == "Ticket").Properties.Single(x => x.Name == "IsOpen");

            Assert.That(property.Multiplicity, Is.EqualTo(expected));
            Assert.That(property.IsMandatory, Is.EqualTo(expected == Multiplicity.ExactlyOne));
        }

        /// <summary>
        /// Verifies that another name is used when a fact type has no reading
        /// </summary>
        /// <param name="roleName">
        /// The name of the role
        /// </param>
        /// <param name="factTypeName">
        /// The name of the fact type
        /// </param>
        /// <param name="expected">
        /// The expected name of the property
        /// </param>
        [TestCase("smoker", "PersonSmokes", "Smoker")]
        [TestCase("", "PersonSmokes", "PersonSmokes")]
        [TestCase(null, null, "Person")]
        public void Verify_that_a_unary_fact_type_without_a_reading_has_a_property(string roleName, string factTypeName, string expected)
        {
            var ormRoot = Load("HandMade.orm");
            var factType = ormRoot.Model.FactTypes.Single(x => x.Name == "PersonSmokes");
            factType.Name = factTypeName;
            factType.Roles.Cast<Role>().Single().Name = roleName;

            Assert.That(factType.ReadingOrders, Is.Empty);

            var property = GenerateClasses(ormRoot).SelectMany(x => x.Properties).OfType<UnaryProperty>().Single(x => x.FactType == factType);

            Assert.That(property.Name, Is.EqualTo(expected));
            Assert.That(property.DataType, Is.EqualTo("bool"));
        }

        /// <summary>
        /// Verifies that an older file, in which a unary fact type has a role that is played by an implicit boolean value type, gives the
        /// same properties as the current format, also when the fact type is objectified
        /// </summary>
        /// <param name="fileName">
        /// The name of the older file
        /// </param>
        [TestCase("ORM_Lab2.orm")]
        [TestCase("Talent.orm")]
        [TestCase("Tests.Test5.Compare.orm")]
        public void Verify_that_an_older_file_has_the_same_properties(string fileName)
        {
            var expected = QueryProperties(Load(fileName));
            var ormRoot = Load(fileName);

            ConvertUnaryFactTypes(ormRoot.Model);

            Assert.That(expected.Where(x => x.IsBoolean), Is.Not.Empty);
            Assert.That(QueryProperties(ormRoot), Is.EquivalentTo(expected));
        }

        /// <summary>
        /// Converts the unary fact types to the current format, as NORMA does when it loads an older file
        /// </summary>
        /// <param name="model">
        /// The model
        /// </param>
        private static void ConvertUnaryFactTypes(OrmModel model)
        {
            foreach (var valueType in model.ObjectTypes.Where(x => x.IsImplicitBooleanValue).ToList())
            {
                var booleanRole = valueType.PlayedRoles.Single();
                var factType = model.FactTypes.Single(x => x.Roles.Contains(booleanRole));

                factType.Roles.Remove(booleanRole);
                factType.UnaryPattern = UnaryValuePattern.OptionalWithNegation;
                model.ObjectTypes.Remove(valueType);

                var unaryRole = factType.Roles.Cast<Role>().Single();

                foreach (var impliedFactType in model.FactTypes.OfType<ImpliedFactType>().Where(x => x.ImpliedByObjectification.NestedFactType == factType))
                {
                    var objectifiedUnaryRole = impliedFactType.Roles.OfType<ObjectifiedUnaryRole>().Single();
                    impliedFactType.Roles[impliedFactType.Roles.IndexOf(objectifiedUnaryRole)] = new RoleProxy { TargetRole = unaryRole };
                    objectifiedUnaryRole.RolePlayer.PlayedRoles.Remove(objectifiedUnaryRole);
                }
            }
        }

        /// <summary>
        /// Queries the names and the types of the properties of all classes
        /// </summary>
        /// <param name="ormRoot">
        /// The <see cref="OrmRoot"/>
        /// </param>
        /// <returns>
        /// The class, the name, the type and whether it is a unary fact type, of each property
        /// </returns>
        private static List<(string Class, string Name, string DataType, bool IsBoolean)> QueryProperties(OrmRoot ormRoot)
        {
            return GenerateClasses(ormRoot)
                .SelectMany(x => x.Properties.Select(y => (x.Name, y.Name, y.DataType, y is ValueTypeProperty { IsImplicitBooleanValue: true })))
                .ToList();
        }

        /// <summary>
        /// Generates the classes of a model
        /// </summary>
        /// <param name="ormRoot">
        /// The <see cref="OrmRoot"/>
        /// </param>
        /// <returns>
        /// The classes
        /// </returns>
        private static List<Class> GenerateClasses(OrmRoot ormRoot)
        {
            return new ClassGenerator(ormRoot.Model, new GeneratorSettings()).Generate();
        }

        /// <summary>
        /// Loads a model
        /// </summary>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        /// <returns>
        /// The <see cref="OrmRoot"/>
        /// </returns>
        private static OrmRoot Load(string fileName)
        {
            return OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", fileName));
        }
    }
}
