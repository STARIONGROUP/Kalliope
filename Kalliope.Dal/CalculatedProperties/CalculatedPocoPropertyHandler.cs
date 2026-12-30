// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPocoPropertyHandler.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;

    /// <summary>
    /// Handles the calculation of calculated properties after the model has been completely assembled as POCO's
    /// </summary>
    public class CalculatedPocoPropertyHandler
    {
        /// <summary>
        /// The Cache that contains all the <see cref="Core.ModelThing"/>s
        /// </summary>
        private readonly ConcurrentDictionary<string, Lazy<Core.ModelThing>> cache;

        /// <summary>
        /// Creates a new instance of the CalculatedPocoPropertyHandler class
        /// </summary>
        /// <param name="cache">
        /// The Cache that contains all the <see cref="Core.ModelThing"/>s
        /// </param>
        public CalculatedPocoPropertyHandler(ConcurrentDictionary<string, Lazy<Core.ModelThing>> cache)
        {
            this.cache = cache;
        }

        /// <summary>
        /// Gets the <see cref="ICalculationModule"/>s, in the order in which they are executed. The <see cref="ConstraintCalculationModule"/>
        /// uses the result of the <see cref="SubtypeFactCalculationModule"/>
        /// </summary>
        public IReadOnlyList<ICalculationModule> CalculationModules { get; } = new ICalculationModule[]
        {
            new SubtypeFactCalculationModule(),
            new ConstraintCalculationModule(),
            new FactTypeCalculationModule(),
            new FactTypeInstanceCalculationModule(),
            new ParentCalculationModule(),
            new RoleCalculationModule()
        };

        /// <summary>
        /// Calculates all the properties that have to be calculated
        /// </summary>
        public void CalculateProperties()
        {
            foreach (var calculationModule in this.CalculationModules)
            {
                calculationModule.CalculateProperties(this.cache);
            }
        }
    }
}
