// -------------------------------------------------------------------------------------------------
// <copyright file="SubqueryParameterInputExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="SubqueryParameterInput"/> class
    /// </summary>
    public static class SubqueryParameterInputExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="SubqueryParameterInput"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="SubqueryParameterInput"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="SubqueryParameterInput"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.SubqueryParameterInput poco, Kalliope.DTO.SubqueryParameterInput dto)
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

            var associatedModelErrorsToDelete = poco.AssociatedModelErrors.Select(x => x.Id).Except(dto.AssociatedModelErrors).ToList();
            foreach (var identifier in associatedModelErrorsToDelete)
            {
                var modelError = poco.AssociatedModelErrors.Single(x => x.Id == identifier);
                poco.AssociatedModelErrors.Remove(modelError);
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

            if (poco.IncompatibleInputError != null && poco.IncompatibleInputError.Id != dto.IncompatibleInputError)
            {
                identifiersOfObjectsToDelete.Add(poco.IncompatibleInputError.Id);
                poco.IncompatibleInputError = null;
            }

            if (poco.InputFromCalculatedValue != null && poco.InputFromCalculatedValue.Id != dto.InputFromCalculatedValue)
            {
                poco.InputFromCalculatedValue = null;
            }

            if (poco.InputFromConstant != null && poco.InputFromConstant.Id != dto.InputFromConstant)
            {
                identifiersOfObjectsToDelete.Add(poco.InputFromConstant.Id);
                poco.InputFromConstant = null;
            }

            if (poco.InputFromPathedRole != null && poco.InputFromPathedRole.Id != dto.InputFromPathedRole)
            {
                poco.InputFromPathedRole = null;
            }

            if (poco.InputFromPathRoot != null && poco.InputFromPathRoot.Id != dto.InputFromPathRoot)
            {
                poco.InputFromPathRoot = null;
            }

            if (poco.Parameter != null && poco.Parameter.Id != dto.Parameter)
            {
                poco.Parameter = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="SubqueryParameterInput"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="SubqueryParameterInput"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="SubqueryParameterInput"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.SubqueryParameterInput poco, Kalliope.DTO.SubqueryParameterInput dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.IncompatibleInputError == null && !string.IsNullOrEmpty(dto.IncompatibleInputError) && cache.TryGetValue(dto.IncompatibleInputError, out var lazyIncompatibleInputError))
            {
                poco.IncompatibleInputError = (SubqueryParameterInputCompatibilityError)lazyIncompatibleInputError.Value;
            }

            if (poco.InputFromCalculatedValue == null && !string.IsNullOrEmpty(dto.InputFromCalculatedValue) && cache.TryGetValue(dto.InputFromCalculatedValue, out var lazyInputFromCalculatedValue))
            {
                poco.InputFromCalculatedValue = (CalculatedPathValue)lazyInputFromCalculatedValue.Value;
            }

            if (poco.InputFromConstant == null && !string.IsNullOrEmpty(dto.InputFromConstant) && cache.TryGetValue(dto.InputFromConstant, out var lazyInputFromConstant))
            {
                poco.InputFromConstant = (PathConstant)lazyInputFromConstant.Value;
            }

            if (poco.InputFromPathedRole == null && !string.IsNullOrEmpty(dto.InputFromPathedRole) && cache.TryGetValue(dto.InputFromPathedRole, out var lazyInputFromPathedRole))
            {
                poco.InputFromPathedRole = (PathedRole)lazyInputFromPathedRole.Value;
            }

            if (poco.InputFromPathRoot == null && !string.IsNullOrEmpty(dto.InputFromPathRoot) && cache.TryGetValue(dto.InputFromPathRoot, out var lazyInputFromPathRoot))
            {
                poco.InputFromPathRoot = (RolePathObjectTypeRoot)lazyInputFromPathRoot.Value;
            }

            if (poco.Parameter == null && !string.IsNullOrEmpty(dto.Parameter) && cache.TryGetValue(dto.Parameter, out var lazyParameter))
            {
                poco.Parameter = (QueryParameter)lazyParameter.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="SubqueryParameterInput"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="SubqueryParameterInput"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.SubqueryParameterInput poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Extensions);

            if (poco.IncompatibleInputError != null)
            {
                modelThings.Add(poco.IncompatibleInputError);
            }

            if (poco.InputFromConstant != null)
            {
                modelThings.Add(poco.InputFromConstant);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="SubqueryParameterInput"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="SubqueryParameterInput"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.SubqueryParameterInput poco, HashSet<string> identifiers)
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

            if (poco.InputFromConstant != null && identifiers.Contains(poco.InputFromConstant.Id))
            {
                poco.InputFromConstant = null;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
