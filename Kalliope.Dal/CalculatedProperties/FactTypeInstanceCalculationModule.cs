// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeInstanceCalculationModule.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="FactTypeInstanceCalculationModule"/> is to calculate the properties of the <see cref="FactTypeInstance"/>s
    /// </summary>
    public class FactTypeInstanceCalculationModule : ICalculationModule
    {
        /// <summary>
        /// Sets the <see cref="FactTypeInstance.ObjectifyingInstance"/> of every <see cref="FactTypeInstance"/> that is referred to by
        /// an <see cref="ObjectTypeInstance"/>
        /// </summary>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        public void CalculateProperties(ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var modelThings = cache.Values.Select(x => x.Value).ToList();

            // a reference that was set by an earlier synchronization may no longer apply, also when the object that has it is not synchronized
            foreach (var factTypeInstance in modelThings.OfType<FactTypeInstance>())
            {
                factTypeInstance.ObjectifyingInstance = null;
            }

            foreach (var objectifyingInstance in modelThings.OfType<ObjectTypeInstance>().Where(x => x.ObjectifiedInstance != null))
            {
                objectifyingInstance.ObjectifiedInstance.ObjectifyingInstance = objectifyingInstance;
            }
        }
    }
}
