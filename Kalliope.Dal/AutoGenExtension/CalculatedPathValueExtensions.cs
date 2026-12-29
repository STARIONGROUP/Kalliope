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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

            var aggregationContextPathedRolesIndex = 0;
            foreach (var identifier in dto.AggregationContextPathedRoles)
            {
                if (aggregationContextPathedRolesIndex < poco.AggregationContextPathedRoles.Count && poco.AggregationContextPathedRoles[aggregationContextPathedRolesIndex].Id == identifier)
                {
                    aggregationContextPathedRolesIndex++;
                    continue;
                }

                var existingIndex = poco.AggregationContextPathedRoles.FindIndex(aggregationContextPathedRolesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var pathedRole = poco.AggregationContextPathedRoles[existingIndex];
                    poco.AggregationContextPathedRoles.RemoveAt(existingIndex);
                    poco.AggregationContextPathedRoles.Insert(aggregationContextPathedRolesIndex, pathedRole);
                    aggregationContextPathedRolesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var pathedRole = (PathedRole)lazyPoco.Value;
                    poco.AggregationContextPathedRoles.Insert(aggregationContextPathedRolesIndex, pathedRole);
                    aggregationContextPathedRolesIndex++;
                }
            }

            var aggregationContextPathRootsIndex = 0;
            foreach (var identifier in dto.AggregationContextPathRoots)
            {
                if (aggregationContextPathRootsIndex < poco.AggregationContextPathRoots.Count && poco.AggregationContextPathRoots[aggregationContextPathRootsIndex].Id == identifier)
                {
                    aggregationContextPathRootsIndex++;
                    continue;
                }

                var existingIndex = poco.AggregationContextPathRoots.FindIndex(aggregationContextPathRootsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var rolePathObjectTypeRoot = poco.AggregationContextPathRoots[existingIndex];
                    poco.AggregationContextPathRoots.RemoveAt(existingIndex);
                    poco.AggregationContextPathRoots.Insert(aggregationContextPathRootsIndex, rolePathObjectTypeRoot);
                    aggregationContextPathRootsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var rolePathObjectTypeRoot = (RolePathObjectTypeRoot)lazyPoco.Value;
                    poco.AggregationContextPathRoots.Insert(aggregationContextPathRootsIndex, rolePathObjectTypeRoot);
                    aggregationContextPathRootsIndex++;
                }
            }

            if (poco.AggregationContextRequiredError == null && !string.IsNullOrEmpty(dto.AggregationContextRequiredError) && cache.TryGetValue(dto.AggregationContextRequiredError, out lazyPoco))
            {
                poco.AggregationContextRequiredError = (CalculatedPathValueRequiresAggregationContextError)lazyPoco.Value;
            }

            var associatedModelErrorsIndex = 0;
            foreach (var identifier in dto.AssociatedModelErrors)
            {
                if (associatedModelErrorsIndex < poco.AssociatedModelErrors.Count && poco.AssociatedModelErrors[associatedModelErrorsIndex].Id == identifier)
                {
                    associatedModelErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.AssociatedModelErrors.FindIndex(associatedModelErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelError = poco.AssociatedModelErrors[existingIndex];
                    poco.AssociatedModelErrors.RemoveAt(existingIndex);
                    poco.AssociatedModelErrors.Insert(associatedModelErrorsIndex, modelError);
                    associatedModelErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.AssociatedModelErrors.Insert(associatedModelErrorsIndex, modelError);
                    associatedModelErrorsIndex++;
                }
            }

            if (poco.ConsumptionRequiredError == null && !string.IsNullOrEmpty(dto.ConsumptionRequiredError) && cache.TryGetValue(dto.ConsumptionRequiredError, out lazyPoco))
            {
                poco.ConsumptionRequiredError = (CalculatedPathValueMustBeConsumedError)lazyPoco.Value;
            }

            var extensionModelErrorsIndex = 0;
            foreach (var identifier in dto.ExtensionModelErrors)
            {
                if (extensionModelErrorsIndex < poco.ExtensionModelErrors.Count && poco.ExtensionModelErrors[extensionModelErrorsIndex].Id == identifier)
                {
                    extensionModelErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.ExtensionModelErrors.FindIndex(extensionModelErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelError = poco.ExtensionModelErrors[existingIndex];
                    poco.ExtensionModelErrors.RemoveAt(existingIndex);
                    poco.ExtensionModelErrors.Insert(extensionModelErrorsIndex, modelError);
                    extensionModelErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.ExtensionModelErrors.Insert(extensionModelErrorsIndex, modelError);
                    extensionModelErrorsIndex++;
                }
            }

            var extensionsIndex = 0;
            foreach (var identifier in dto.Extensions)
            {
                if (extensionsIndex < poco.Extensions.Count && poco.Extensions[extensionsIndex].Id == identifier)
                {
                    extensionsIndex++;
                    continue;
                }

                var existingIndex = poco.Extensions.FindIndex(extensionsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var extension = poco.Extensions[existingIndex];
                    poco.Extensions.RemoveAt(existingIndex);
                    poco.Extensions.Insert(extensionsIndex, extension);
                    extensionsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var extension = (Extension)lazyPoco.Value;
                    poco.Extensions.Insert(extensionsIndex, extension);
                    extensionsIndex++;
                }
            }

            if (poco.Function == null && !string.IsNullOrEmpty(dto.Function) && cache.TryGetValue(dto.Function, out lazyPoco))
            {
                poco.Function = (Function)lazyPoco.Value;
            }

            if (poco.FunctionRequiredError == null && !string.IsNullOrEmpty(dto.FunctionRequiredError) && cache.TryGetValue(dto.FunctionRequiredError, out lazyPoco))
            {
                poco.FunctionRequiredError = (CalculatedPathValueRequiresFunctionError)lazyPoco.Value;
            }

            var inputsIndex = 0;
            foreach (var identifier in dto.Inputs)
            {
                if (inputsIndex < poco.Inputs.Count && poco.Inputs[inputsIndex].Id == identifier)
                {
                    inputsIndex++;
                    continue;
                }

                var existingIndex = poco.Inputs.FindIndex(inputsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var calculatedPathValueInput = poco.Inputs[existingIndex];
                    poco.Inputs.RemoveAt(existingIndex);
                    poco.Inputs.Insert(inputsIndex, calculatedPathValueInput);
                    inputsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValueInput = (CalculatedPathValueInput)lazyPoco.Value;
                    poco.Inputs.Insert(inputsIndex, calculatedPathValueInput);
                    inputsIndex++;
                }
            }

            var parameterBindingErrorsIndex = 0;
            foreach (var identifier in dto.ParameterBindingErrors)
            {
                if (parameterBindingErrorsIndex < poco.ParameterBindingErrors.Count && poco.ParameterBindingErrors[parameterBindingErrorsIndex].Id == identifier)
                {
                    parameterBindingErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.ParameterBindingErrors.FindIndex(parameterBindingErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var calculatedPathValueParameterBindingError = poco.ParameterBindingErrors[existingIndex];
                    poco.ParameterBindingErrors.RemoveAt(existingIndex);
                    poco.ParameterBindingErrors.Insert(parameterBindingErrorsIndex, calculatedPathValueParameterBindingError);
                    parameterBindingErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var calculatedPathValueParameterBindingError = (CalculatedPathValueParameterBindingError)lazyPoco.Value;
                    poco.ParameterBindingErrors.Insert(parameterBindingErrorsIndex, calculatedPathValueParameterBindingError);
                    parameterBindingErrorsIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
