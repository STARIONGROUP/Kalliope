// -------------------------------------------------------------------------------------------------
// <copyright file="ParentCalculationModule.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ParentCalculationModule"/> is to set the references from an object to its parent
    /// </summary>
    public class ParentCalculationModule : ICalculationModule
    {
        /// <summary>
        /// Sets the <see cref="Definition.Container"/>, <see cref="Function.Model"/>, <see cref="FunctionParameter.Function"/>,
        /// <see cref="Reading.ReadingOrder"/> and <see cref="ValueRange.ValueConstraint"/> to the object that contains the object
        /// </summary>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        public void CalculateProperties(ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var modelThings = cache.Values.Select(x => x.Value).ToList();

            // a parent that was set by an earlier synchronization may no longer contain the object
            foreach (var modelThing in modelThings)
            {
                ClearParent(modelThing);
            }

            foreach (var modelThing in modelThings)
            {
                SetParent(modelThing);
            }
        }

        /// <summary>
        /// Clears the reference to the parent of an object
        /// </summary>
        /// <param name="modelThing">
        /// The object that may have a reference to its parent
        /// </param>
        private static void ClearParent(ModelThing modelThing)
        {
            switch (modelThing)
            {
                case Definition definition:
                    definition.Container = null;
                    break;
                case Function function:
                    function.Model = null;
                    break;
                case FunctionParameter functionParameter:
                    functionParameter.Function = null;
                    break;
                case Reading reading:
                    reading.ReadingOrder = null;
                    break;
                case ValueRange valueRange:
                    valueRange.ValueConstraint = null;
                    break;
            }
        }

        /// <summary>
        /// Sets the reference to the parent of the objects that are contained by an object
        /// </summary>
        /// <param name="modelThing">
        /// The object that may contain objects with a reference to their parent
        /// </param>
        private static void SetParent(ModelThing modelThing)
        {
            if (modelThing is OrmModelElement ormModelElement)
            {
                var definition = QueryDefinition(ormModelElement);

                if (definition != null)
                {
                    definition.Container = ormModelElement;
                }
            }

            switch (modelThing)
            {
                case OrmModel ormModel:
                    ormModel.Functions.ForEach(x => x.Model = ormModel);
                    break;
                case Function function:
                    function.Parameters.ForEach(x => x.Function = function);
                    break;
                case ReadingOrder readingOrder:
                    readingOrder.Readings.ForEach(x => x.ReadingOrder = readingOrder);
                    break;
                case ValueConstraint valueConstraint:
                    valueConstraint.ValueRanges.ForEach(x => x.ValueConstraint = valueConstraint);
                    break;
            }
        }

        /// <summary>
        /// Queries the <see cref="Definition"/> that is contained by an element
        /// </summary>
        /// <param name="ormModelElement">
        /// The element that may have a <see cref="Definition"/>
        /// </param>
        /// <returns>
        /// The <see cref="Definition"/>, or null when the element has none
        /// </returns>
        private static Definition QueryDefinition(OrmModelElement ormModelElement)
        {
            switch (ormModelElement)
            {
                case OrmModel ormModel:
                    return ormModel.Definition;
                case ObjectType objectType:
                    return objectType.Definition;
                case FactType factType:
                    return factType.Definition;
                case SetConstraint setConstraint:
                    return setConstraint.Definition;
                case SetComparisonConstraint setComparisonConstraint:
                    return setComparisonConstraint.Definition;
                case ValueConstraint valueConstraint:
                    return valueConstraint.Definition;
                case CardinalityConstraint cardinalityConstraint:
                    return cardinalityConstraint.Definition;
                case ElementGrouping elementGrouping:
                    return elementGrouping.Definition;
                default:
                    return null;
            }
        }
    }
}
