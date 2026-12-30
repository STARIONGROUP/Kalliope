// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPathValueExtensions.cs" company="Starion Group S.A.">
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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.Dal
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Absorption;
    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.CustomProperties;
    using Kalliope.Diagrams;

    /// <summary>
    /// A static class that provides extension methods for the <see cref="CalculatedPathValue"/> class
    /// </summary>
    public static class CalculatedPathValueExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="CalculatedPathValue"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="CalculatedPathValue"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="CalculatedPathValue"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.CalculatedPathValue poco, Kalliope.DTO.CalculatedPathValue dto)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            var identifiersOfObjectsToDelete = new List<string>();

            var aggregationContextPathedRolesToDelete = poco.AggregationContextPathedRoles.Select(x => x.Id).Except(dto.AggregationContextPathedRoles).ToList();
            foreach (var identifier in aggregationContextPathedRolesToDelete)
            {
                var pathedRole = poco.AggregationContextPathedRoles.Single(x => x.Id == identifier);
                poco.AggregationContextPathedRoles.Remove(pathedRole);
            }

            var aggregationContextPathRootsToDelete = poco.AggregationContextPathRoots.Select(x => x.Id).Except(dto.AggregationContextPathRoots).ToList();
            foreach (var identifier in aggregationContextPathRootsToDelete)
            {
                var rolePathObjectTypeRoot = poco.AggregationContextPathRoots.Single(x => x.Id == identifier);
                poco.AggregationContextPathRoots.Remove(rolePathObjectTypeRoot);
            }

            if (poco.AggregationContextRequiredError != null && poco.AggregationContextRequiredError.Id != dto.AggregationContextRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.AggregationContextRequiredError.Id);
                poco.AggregationContextRequiredError = null;
            }

            var associatedModelErrorsToDelete = poco.AssociatedModelErrors.Select(x => x.Id).Except(dto.AssociatedModelErrors).ToList();
            foreach (var identifier in associatedModelErrorsToDelete)
            {
                var modelError = poco.AssociatedModelErrors.Single(x => x.Id == identifier);
                poco.AssociatedModelErrors.Remove(modelError);
            }

            if (poco.ConsumptionRequiredError != null && poco.ConsumptionRequiredError.Id != dto.ConsumptionRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.ConsumptionRequiredError.Id);
                poco.ConsumptionRequiredError = null;
            }

            var extensionModelErrorsToDelete = poco.ExtensionModelErrors.Select(x => x.Id).Except(dto.ExtensionModelErrors).ToList();
            foreach (var identifier in extensionModelErrorsToDelete)
            {
                var modelError = poco.ExtensionModelErrors.Single(x => x.Id == identifier);
                poco.ExtensionModelErrors.Remove(modelError);
            }

            var extensionsToDelete = poco.Extensions.Select(x => x.Id).Except(dto.Extensions).ToList();
            identifiersOfObjectsToDelete.AddRange(extensionsToDelete);
            foreach (var identifier in extensionsToDelete)
            {
                var extension = poco.Extensions.Single(x => x.Id == identifier);
                poco.Extensions.Remove(extension);
            }

            if (poco.Function != null && poco.Function.Id != dto.Function)
            {
                poco.Function = null;
            }

            if (poco.FunctionRequiredError != null && poco.FunctionRequiredError.Id != dto.FunctionRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.FunctionRequiredError.Id);
                poco.FunctionRequiredError = null;
            }

            var inputsToDelete = poco.Inputs.Select(x => x.Id).Except(dto.Inputs).ToList();
            identifiersOfObjectsToDelete.AddRange(inputsToDelete);
            foreach (var identifier in inputsToDelete)
            {
                var calculatedPathValueInput = poco.Inputs.Single(x => x.Id == identifier);
                poco.Inputs.Remove(calculatedPathValueInput);
            }

            var parameterBindingErrorsToDelete = poco.ParameterBindingErrors.Select(x => x.Id).Except(dto.ParameterBindingErrors).ToList();
            identifiersOfObjectsToDelete.AddRange(parameterBindingErrorsToDelete);
            foreach (var identifier in parameterBindingErrorsToDelete)
            {
                var calculatedPathValueParameterBindingError = poco.ParameterBindingErrors.Single(x => x.Id == identifier);
                poco.ParameterBindingErrors.Remove(calculatedPathValueParameterBindingError);
            }

            poco.UniversalAggregationContext = dto.UniversalAggregationContext;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="CalculatedPathValue"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="CalculatedPathValue"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="CalculatedPathValue"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.CalculatedPathValue poco, Kalliope.DTO.CalculatedPathValue dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), $"the {nameof(dto)} may not be null");
            }

            if (cache == null)
            {
                throw new ArgumentNullException(nameof(cache), $"the {nameof(cache)} may not be null");
            }

            poco.AggregationContextPathedRoles.UpdateReferences(dto.AggregationContextPathedRoles, cache);

            poco.AggregationContextPathRoots.UpdateReferences(dto.AggregationContextPathRoots, cache);

            if (poco.AggregationContextRequiredError == null && !string.IsNullOrEmpty(dto.AggregationContextRequiredError) && cache.TryGetValue(dto.AggregationContextRequiredError, out var lazyAggregationContextRequiredError))
            {
                poco.AggregationContextRequiredError = (CalculatedPathValueRequiresAggregationContextError)lazyAggregationContextRequiredError.Value;
            }

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            if (poco.ConsumptionRequiredError == null && !string.IsNullOrEmpty(dto.ConsumptionRequiredError) && cache.TryGetValue(dto.ConsumptionRequiredError, out var lazyConsumptionRequiredError))
            {
                poco.ConsumptionRequiredError = (CalculatedPathValueMustBeConsumedError)lazyConsumptionRequiredError.Value;
            }

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.Function == null && !string.IsNullOrEmpty(dto.Function) && cache.TryGetValue(dto.Function, out var lazyFunction))
            {
                poco.Function = (Function)lazyFunction.Value;
            }

            if (poco.FunctionRequiredError == null && !string.IsNullOrEmpty(dto.FunctionRequiredError) && cache.TryGetValue(dto.FunctionRequiredError, out var lazyFunctionRequiredError))
            {
                poco.FunctionRequiredError = (CalculatedPathValueRequiresFunctionError)lazyFunctionRequiredError.Value;
            }

            poco.Inputs.UpdateReferences(dto.Inputs, cache);

            poco.ParameterBindingErrors.UpdateReferences(dto.ParameterBindingErrors, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="CalculatedPathValue"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="CalculatedPathValue"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.CalculatedPathValue poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.AggregationContextRequiredError != null)
            {
                modelThings.Add(poco.AggregationContextRequiredError);
            }

            if (poco.ConsumptionRequiredError != null)
            {
                modelThings.Add(poco.ConsumptionRequiredError);
            }

            modelThings.AddRange(poco.Extensions);

            if (poco.FunctionRequiredError != null)
            {
                modelThings.Add(poco.FunctionRequiredError);
            }

            modelThings.AddRange(poco.Inputs);

            modelThings.AddRange(poco.ParameterBindingErrors);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="CalculatedPathValue"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="CalculatedPathValue"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.CalculatedPathValue poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Inputs.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
