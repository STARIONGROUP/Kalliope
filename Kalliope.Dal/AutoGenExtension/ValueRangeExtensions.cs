// -------------------------------------------------------------------------------------------------
// <copyright file="ValueRangeExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ValueRange"/> class
    /// </summary>
    public static class ValueRangeExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ValueRange"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueRange"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ValueRange"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ValueRange poco, Kalliope.DTO.ValueRange dto)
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

            poco.InvariantMaxValue = dto.InvariantMaxValue;

            poco.InvariantMinValue = dto.InvariantMinValue;

            poco.MaxInclusion = dto.MaxInclusion;

            poco.MaxValue = dto.MaxValue;

            if (poco.MaxValueMismatchError != null && poco.MaxValueMismatchError.Id != dto.MaxValueMismatchError)
            {
                identifiersOfObjectsToDelete.Add(poco.MaxValueMismatchError.Id);
                poco.MaxValueMismatchError = null;
            }

            poco.MinInclusion = dto.MinInclusion;

            poco.MinValue = dto.MinValue;

            if (poco.MinValueMismatchError != null && poco.MinValueMismatchError.Id != dto.MinValueMismatchError)
            {
                identifiersOfObjectsToDelete.Add(poco.MinValueMismatchError.Id);
                poco.MinValueMismatchError = null;
            }

            if (poco.OutOfRangeError != null && poco.OutOfRangeError.Id != dto.OutOfRangeError)
            {
                identifiersOfObjectsToDelete.Add(poco.OutOfRangeError.Id);
                poco.OutOfRangeError = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ValueRange"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueRange"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ValueRange"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ValueRange poco, Kalliope.DTO.ValueRange dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.MaxValueMismatchError == null && !string.IsNullOrEmpty(dto.MaxValueMismatchError) && cache.TryGetValue(dto.MaxValueMismatchError, out var lazyMaxValueMismatchError))
            {
                poco.MaxValueMismatchError = (MaxValueMismatchError)lazyMaxValueMismatchError.Value;
            }

            if (poco.MinValueMismatchError == null && !string.IsNullOrEmpty(dto.MinValueMismatchError) && cache.TryGetValue(dto.MinValueMismatchError, out var lazyMinValueMismatchError))
            {
                poco.MinValueMismatchError = (MinValueMismatchError)lazyMinValueMismatchError.Value;
            }

            if (poco.OutOfRangeError == null && !string.IsNullOrEmpty(dto.OutOfRangeError) && cache.TryGetValue(dto.OutOfRangeError, out var lazyOutOfRangeError))
            {
                poco.OutOfRangeError = (ValueRangeOutOfRangeError)lazyOutOfRangeError.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ValueRange"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueRange"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ValueRange poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Extensions);

            if (poco.MaxValueMismatchError != null)
            {
                modelThings.Add(poco.MaxValueMismatchError);
            }

            if (poco.MinValueMismatchError != null)
            {
                modelThings.Add(poco.MinValueMismatchError);
            }

            if (poco.OutOfRangeError != null)
            {
                modelThings.Add(poco.OutOfRangeError);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ValueRange"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ValueRange"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ValueRange poco, HashSet<string> identifiers)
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
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
