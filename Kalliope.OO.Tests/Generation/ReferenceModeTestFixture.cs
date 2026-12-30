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
    using System.IO;
    using System.Linq;

    using Kalliope.Core;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the reference mode of a property that refers to a subtype
    /// </summary>
    [TestFixture]
    public class ReferenceModeTestFixture
    {
        /// <summary>
        /// Verifies that a subtype has the reference mode of the supertype that identifies it, also when only a deprecated property
        /// of the subtype fact says so. The deprecated IsPrimary does not apply to a subtype that has its own identifier
        /// </summary>
        /// <param name="providesPreferredIdentifier">
        /// The value of <see cref="SubtypeFact.ProvidesPreferredIdentifier"/>
        /// </param>
        /// <param name="preferredIdentificationPath">
        /// The value of the deprecated PreferredIdentificationPath
        /// </param>
        /// <param name="isPrimary">
        /// The value of the deprecated IsPrimary
        /// </param>
        /// <param name="hasIdentifier">
        /// A value indicating whether the subtype has its own identifier
        /// </param>
        /// <param name="expected">
        /// The expected reference mode, which is ID for the supertype and Code for the subtype
        /// </param>
        [TestCase(true, false, false, false, "ID")]
        [TestCase(false, true, false, false, "ID")]
        [TestCase(false, false, true, false, "ID")]
        [TestCase(false, false, true, true, "Code")]
        [TestCase(false, false, false, false, "Code")]
        public void Verify_that_a_subtype_has_the_reference_mode_of_the_supertype_that_identifies_it(bool providesPreferredIdentifier, bool preferredIdentificationPath, bool isPrimary, bool hasIdentifier, string expected)
        {
            var ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "IT Management data model.orm"));
            var subtypeFact = ormRoot.Model.FactTypes.OfType<SubtypeFact>().Single(x => x.Name == "ManagerIsASubtypeOfWorker");
            var subtype = (EntityType)subtypeFact.Roles.OfType<SubtypeMetaRole>().Single().RolePlayer;

            subtype.ReferenceMode = "Code";
            subtype.PreferredIdentifier = hasIdentifier ? new UniquenessConstraint() : null;
            subtypeFact.ProvidesPreferredIdentifier = providesPreferredIdentifier;
#pragma warning disable CS0618 // the deprecated properties are used in older files
            subtypeFact.PreferredIdentificationPath = preferredIdentificationPath;
            subtypeFact.IsPrimary = isPrimary;
#pragma warning restore CS0618

            var classes = new ClassGenerator(ormRoot.Model, new GeneratorSettings()).Generate(ormRoot.Model.ObjectTypes.OfType<EntityType>());
            var properties = classes.SelectMany(x => x.Properties).OfType<ReferenceProperty<EntityType>>().Where(x => x.ObjectType == subtype).ToList();

            Assert.That(properties, Is.Not.Empty);
            Assert.That(properties.Select(x => x.ReferenceMode), Is.All.EqualTo(expected));
        }
    }
}
