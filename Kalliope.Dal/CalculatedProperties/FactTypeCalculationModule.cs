// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeCalculationModule.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal.CalculatedProperties
{
    using System;
    using System.Collections.Concurrent;
    using System.Linq;

    using Kalliope.Core;

    /// <summary>
    /// The purpose of the <see cref="FactTypeCalculationModule"/> is to calculate the references to a unary <see cref="FactType"/> from
    /// the elements that are used for its negation
    /// </summary>
    public class FactTypeCalculationModule : ICalculationModule
    {
        /// <summary>
        /// Sets the <see cref="FactType.PositiveUnaryFactType"/>, the <see cref="ExclusionConstraint.ControlledByUnaryFactType"/> and the
        /// <see cref="MandatoryConstraint.ClosesUnaryFactType"/> of the elements that a unary <see cref="FactType"/> uses for its negation
        /// </summary>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        public void CalculateProperties(ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var modelThings = cache.Values.Select(x => x.Value).ToList();
            var factTypes = modelThings.OfType<FactType>().ToList();

            // a reference that was set by an earlier synchronization may no longer apply, also when the object that has it is not synchronized
            foreach (var factType in factTypes)
            {
                factType.PositiveUnaryFactType = null;
            }

            foreach (var exclusionConstraint in modelThings.OfType<ExclusionConstraint>())
            {
                exclusionConstraint.ControlledByUnaryFactType = null;
            }

            foreach (var mandatoryConstraint in modelThings.OfType<MandatoryConstraint>())
            {
                mandatoryConstraint.ClosesUnaryFactType = null;
            }

            foreach (var factType in factTypes)
            {
                if (factType.NegationUnaryFactType != null)
                {
                    factType.NegationUnaryFactType.PositiveUnaryFactType = factType;
                }

                if (factType.NegationExclusionConstraint != null)
                {
                    factType.NegationExclusionConstraint.ControlledByUnaryFactType = factType;
                }

                if (factType.NegationMandatoryConstraint != null)
                {
                    factType.NegationMandatoryConstraint.ClosesUnaryFactType = factType;
                }
            }
        }
    }
}
