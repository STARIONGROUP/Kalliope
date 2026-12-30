// -------------------------------------------------------------------------------------------------
// <copyright file="ReferenceModeTestFixture.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Kalliope.Core;
    using Kalliope.OO.Extensions;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for what a class and a property get from the supertype that identifies a subtype
    /// </summary>
    [TestFixture]
    public class ReferenceModeTestFixture
    {
        private OrmRoot ormRoot;

        /// <summary>
        /// Loads the model, in which the supertype Worker identifies the Manager
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "IT Management data model.orm"));
        }

        /// <summary>
        /// Verifies that a property that refers to a subtype has the reference mode of the supertype that identifies it, or that of the
        /// subtype when no supertype identifies it
        /// </summary>
        /// <param name="providesPreferredIdentifier">
        /// The value of <see cref="SubtypeFact.ProvidesPreferredIdentifier"/>
        /// </param>
        /// <param name="expected">
        /// The expected reference mode, which is ID for the supertype and Code for the subtype
        /// </param>
        [TestCase(true, "ID")]
        [TestCase(false, "Code")]
        public void Verify_that_a_property_has_the_reference_mode_of_the_supertype_that_identifies_the_subtype(bool providesPreferredIdentifier, string expected)
        {
            var subtypeFact = this.QuerySubtypeFact("ManagerIsASubtypeOfWorker");
            var subtype = this.QueryEntityType("Manager");
            subtype.ReferenceMode = "Code";
            subtypeFact.ProvidesPreferredIdentifier = providesPreferredIdentifier;

            var properties = this.GenerateClasses().SelectMany(x => x.Properties).OfType<ReferenceProperty<EntityType>>().Where(x => x.ObjectType == subtype).ToList();

            Assert.That(properties, Is.Not.Empty);
            Assert.That(properties.Select(x => x.ReferenceMode), Is.All.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that the type that identifies a subtype is found over several levels, up to the first type with an identifier
        /// </summary>
        /// <param name="name">
        /// The name of the subtype
        /// </param>
        /// <param name="expected">
        /// The name of the identifying type
        /// </param>
        [TestCase("Hardware Item", "Asset")]
        [TestCase("Configuration Item", "Asset")]
        [TestCase("Manager", "Worker")]
        [TestCase("Worker", "Worker")]
        public void Verify_that_the_identifying_type_is_found_over_several_levels(string name, string expected)
        {
            var identifyingType = this.QueryEntityType(name).QueryIdentifyingType(this.ormRoot.Model);

            Assert.That(identifyingType.Name, Is.EqualTo(expected));
            Assert.That(identifyingType.ReferenceMode, Is.EqualTo("ID"));
        }

        /// <summary>
        /// Verifies that subtypes that identify each other, which is an error in a model, do not prevent the search
        /// </summary>
        [Test]
        public void Verify_that_a_cycle_of_subtypes_does_not_prevent_the_search()
        {
            var subtype = this.QueryEntityType("Hardware Item");
            this.QuerySubtypeFact("Configuration ItemIsASubtypeOfAsset").Roles.OfType<SupertypeMetaRole>().Single().RolePlayer = subtype;

            Assert.That(subtype.QueryIdentifyingType(this.ormRoot.Model), Is.Not.Null);
        }

        /// <summary>
        /// Verifies that the main supertype of a class is the supertype that identifies it
        /// </summary>
        /// <param name="providesPreferredIdentifier">
        /// The value of <see cref="SubtypeFact.ProvidesPreferredIdentifier"/>
        /// </param>
        /// <param name="expected">
        /// The name of the expected supertype, or null when there is none
        /// </param>
        [TestCase(true, "Worker")]
        [TestCase(false, null)]
        public void Verify_that_the_main_supertype_identifies_the_subtype(bool providesPreferredIdentifier, string expected)
        {
            this.QuerySubtypeFact("ManagerIsASubtypeOfWorker").ProvidesPreferredIdentifier = providesPreferredIdentifier;

            var manager = this.GenerateClasses().Single(x => x.Name == "Manager");

            Assert.That(manager.IsSubType, Is.True);
            Assert.That(manager.HasBaseClass, Is.EqualTo(providesPreferredIdentifier));
            Assert.That(manager.MainSuperType?.Name, Is.EqualTo(expected));
        }

        /// <summary>
        /// Verifies that the identifier of a class with two supertypes comes from the supertype that identifies it, whatever the order of
        /// the supertypes is
        /// </summary>
        /// <param name="identifyingFact">
        /// The name of the <see cref="SubtypeFact"/> that provides the identifier
        /// </param>
        /// <param name="expected">
        /// The name of the class that has the identifier
        /// </param>
        [TestCase("ManagerIsASubtypeOfWorker", "Worker")]
        [TestCase("LaborIsASubtypeOfService", "Service")]
        public void Verify_that_the_identifier_comes_from_the_identifying_supertype(string identifyingFact, string expected)
        {
            var manager = this.QueryEntityType("Manager");
            var laborFact = this.QuerySubtypeFact("LaborIsASubtypeOfService");
            var laborRole = laborFact.Roles.OfType<SubtypeMetaRole>().Single();
            laborRole.RolePlayer.PlayedRoles.Remove(laborRole);
            laborRole.RolePlayer = manager;
            manager.PlayedRoles.Add(laborRole);

            foreach (var subtypeFact in new[] { laborFact, this.QuerySubtypeFact("ManagerIsASubtypeOfWorker") })
            {
                subtypeFact.ProvidesPreferredIdentifier = subtypeFact.Name == identifyingFact;
            }

            var managerClass = this.GenerateClasses().Single(x => x.Name == "Manager");

            Assert.That(managerClass.SuperClasses, Has.Count.EqualTo(2));
            Assert.That(managerClass.MainSuperType.Name, Is.EqualTo(expected));
            Assert.That(managerClass.IdentifierPropertiesIncludingSuperTypes, Is.Not.Empty);
            Assert.That(managerClass.IdentifierPropertiesIncludingSuperTypes, Is.EqualTo(managerClass.MainSuperType.IdentifierPropertiesIncludingSuperTypes));
        }

        /// <summary>
        /// Generates the classes of the model
        /// </summary>
        /// <returns>
        /// The classes
        /// </returns>
        private List<Class> GenerateClasses()
        {
            return new ClassGenerator(this.ormRoot.Model, new GeneratorSettings()).Generate(this.ormRoot.Model.ObjectTypes.OfType<EntityType>());
        }

        /// <summary>
        /// Queries a <see cref="SubtypeFact"/> of the model
        /// </summary>
        /// <param name="name">
        /// The name
        /// </param>
        /// <returns>
        /// The <see cref="SubtypeFact"/>
        /// </returns>
        private SubtypeFact QuerySubtypeFact(string name)
        {
            return this.ormRoot.Model.FactTypes.OfType<SubtypeFact>().Single(x => x.Name == name);
        }

        /// <summary>
        /// Queries an <see cref="EntityType"/> of the model
        /// </summary>
        /// <param name="name">
        /// The name
        /// </param>
        /// <returns>
        /// The <see cref="EntityType"/>
        /// </returns>
        private EntityType QueryEntityType(string name)
        {
            return this.ormRoot.Model.ObjectTypes.OfType<EntityType>().Single(x => x.Name == name);
        }
    }
}
