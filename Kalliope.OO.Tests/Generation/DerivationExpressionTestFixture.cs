// -------------------------------------------------------------------------------------------------
// <copyright file="DerivationExpressionTestFixture.cs" company="Starion Group S.A.">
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

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.OO.Generation;
    using Kalliope.OO.StructuralFeature;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the properties of a derived fact type in a file of an older version of NORMA, which has a derivation
    /// expression instead of a derivation path
    /// </summary>
    [TestFixture]
    public class DerivationExpressionTestFixture
    {
        /// <summary>
        /// Verifies that the storage and the completeness are those that NORMA gives to the derivation rule when it loads the file
        /// </summary>
        /// <param name="value">
        /// The value of the derivation expression, or null to keep the value in the file
        /// </param>
        /// <param name="storage">
        /// The expected <see cref="DerivationStorage"/>
        /// </param>
        /// <param name="completeness">
        /// The expected <see cref="DerivationCompleteness"/>
        /// </param>
        [TestCase(null, DerivationStorage.Stored, DerivationCompleteness.FullyDerived)]
        [TestCase(DerivationExpressionStorageType.Derived, DerivationStorage.NotStored, DerivationCompleteness.FullyDerived)]
        [TestCase(DerivationExpressionStorageType.DerivedAndStored, DerivationStorage.Stored, DerivationCompleteness.FullyDerived)]
        [TestCase(DerivationExpressionStorageType.PartiallyDerived, DerivationStorage.NotStored, DerivationCompleteness.PartiallyDerived)]
        [TestCase(DerivationExpressionStorageType.PartiallyDerivedAndStored, DerivationStorage.Stored, DerivationCompleteness.PartiallyDerived)]
        public void Verify_that_the_derivation_expression_is_used(DerivationExpressionStorageType? value, DerivationStorage storage, DerivationCompleteness completeness)
        {
            var ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "Talent.orm"));
            var factType = ormRoot.Model.FactTypes.Single(x => x.Name == "JSONSummarizesTalent");
#pragma warning disable CS0618 // the deprecated derivation expression is used in older files
            factType.DerivationExpression.DerivationStorage = value ?? factType.DerivationExpression.DerivationStorage;
#pragma warning restore CS0618

            var classes = new ClassGenerator(ormRoot.Model, new GeneratorSettings()).Generate();
            var properties = classes.SelectMany(x => x.UnfilteredProperties).Where(x => x.FactType == factType).ToList();

            Assert.That(properties, Is.Not.Empty);
            Assert.That(properties.Select(x => x.IsDerived), Is.All.True);
            Assert.That(properties.Select(x => x.DerivationStorage), Is.All.EqualTo(storage));
            Assert.That(properties.Select(x => x.DerivationCompleteness), Is.All.EqualTo(completeness));
            Assert.That(properties.Select(x => x.IsFullyDerived), Is.All.EqualTo(completeness == DerivationCompleteness.FullyDerived));
            Assert.That(properties.Select(x => x.IsPartiallyDerived), Is.All.EqualTo(completeness == DerivationCompleteness.PartiallyDerived));
        }
    }
}
