// -------------------------------------------------------------------------------------------------
// <copyright file="OrmDiagramExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="OrmDiagram"/> class
    /// </summary>
    public static class OrmDiagramExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="OrmDiagram"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmDiagram"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="OrmDiagram"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Diagrams.OrmDiagram poco, Kalliope.DTO.OrmDiagram dto)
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

            poco.AutoPopulateShapes = dto.AutoPopulateShapes;

            poco.BaseFontName = dto.BaseFontName;

            poco.BaseFontSize = dto.BaseFontSize;

            poco.DisplayReadingDirection = dto.DisplayReadingDirection;

            poco.DisplayReverseReadings = dto.DisplayReverseReadings;

            poco.DisplayRoleNames = dto.DisplayRoleNames;

            var extensionsToDelete = poco.Extensions.Select(x => x.Id).Except(dto.Extensions).ToList();
            identifiersOfObjectsToDelete.AddRange(extensionsToDelete);
            foreach (var identifier in extensionsToDelete)
            {
                var extension = poco.Extensions.Single(x => x.Id == identifier);
                poco.Extensions.Remove(extension);
            }

            var externalConstraintShapesToDelete = poco.ExternalConstraintShapes.Select(x => x.Id).Except(dto.ExternalConstraintShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(externalConstraintShapesToDelete);
            foreach (var identifier in externalConstraintShapesToDelete)
            {
                var externalConstraintShape = poco.ExternalConstraintShapes.Single(x => x.Id == identifier);
                poco.ExternalConstraintShapes.Remove(externalConstraintShape);
            }

            var factTypeShapesToDelete = poco.FactTypeShapes.Select(x => x.Id).Except(dto.FactTypeShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(factTypeShapesToDelete);
            foreach (var identifier in factTypeShapesToDelete)
            {
                var factTypeShape = poco.FactTypeShapes.Single(x => x.Id == identifier);
                poco.FactTypeShapes.Remove(factTypeShape);
            }

            var frequencyConstraintShapesToDelete = poco.FrequencyConstraintShapes.Select(x => x.Id).Except(dto.FrequencyConstraintShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(frequencyConstraintShapesToDelete);
            foreach (var identifier in frequencyConstraintShapesToDelete)
            {
                var frequencyConstraintShape = poco.FrequencyConstraintShapes.Single(x => x.Id == identifier);
                poco.FrequencyConstraintShapes.Remove(frequencyConstraintShape);
            }

            poco.IsCompleteView = dto.IsCompleteView;

            var modelNoteShapesToDelete = poco.ModelNoteShapes.Select(x => x.Id).Except(dto.ModelNoteShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(modelNoteShapesToDelete);
            foreach (var identifier in modelNoteShapesToDelete)
            {
                var modelNoteShape = poco.ModelNoteShapes.Single(x => x.Id == identifier);
                poco.ModelNoteShapes.Remove(modelNoteShape);
            }

            poco.Name = dto.Name;

            var objectTypeShapesToDelete = poco.ObjectTypeShapes.Select(x => x.Id).Except(dto.ObjectTypeShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(objectTypeShapesToDelete);
            foreach (var identifier in objectTypeShapesToDelete)
            {
                var objectTypeShape = poco.ObjectTypeShapes.Single(x => x.Id == identifier);
                poco.ObjectTypeShapes.Remove(objectTypeShape);
            }

            var ringConstraintShapesToDelete = poco.RingConstraintShapes.Select(x => x.Id).Except(dto.RingConstraintShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(ringConstraintShapesToDelete);
            foreach (var identifier in ringConstraintShapesToDelete)
            {
                var ringConstraintShape = poco.RingConstraintShapes.Single(x => x.Id == identifier);
                poco.RingConstraintShapes.Remove(ringConstraintShape);
            }

            if (poco.Subject != null && poco.Subject.Id != dto.Subject)
            {
                poco.Subject = null;
            }

            var valueComparisonConstraintShapesToDelete = poco.ValueComparisonConstraintShapes.Select(x => x.Id).Except(dto.ValueComparisonConstraintShapes).ToList();
            identifiersOfObjectsToDelete.AddRange(valueComparisonConstraintShapesToDelete);
            foreach (var identifier in valueComparisonConstraintShapesToDelete)
            {
                var valueComparisonConstraintShape = poco.ValueComparisonConstraintShapes.Single(x => x.Id == identifier);
                poco.ValueComparisonConstraintShapes.Remove(valueComparisonConstraintShape);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="OrmDiagram"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmDiagram"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="OrmDiagram"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Diagrams.OrmDiagram poco, Kalliope.DTO.OrmDiagram dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.ExternalConstraintShapes.UpdateReferences(dto.ExternalConstraintShapes, cache);

            poco.FactTypeShapes.UpdateReferences(dto.FactTypeShapes, cache);

            poco.FrequencyConstraintShapes.UpdateReferences(dto.FrequencyConstraintShapes, cache);

            poco.ModelNoteShapes.UpdateReferences(dto.ModelNoteShapes, cache);

            poco.ObjectTypeShapes.UpdateReferences(dto.ObjectTypeShapes, cache);

            poco.RingConstraintShapes.UpdateReferences(dto.RingConstraintShapes, cache);

            if (poco.Subject == null && !string.IsNullOrEmpty(dto.Subject) && cache.TryGetValue(dto.Subject, out var lazySubject))
            {
                poco.Subject = (OrmModel)lazySubject.Value;
            }

            poco.ValueComparisonConstraintShapes.UpdateReferences(dto.ValueComparisonConstraintShapes, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="OrmDiagram"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmDiagram"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Diagrams.OrmDiagram poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.Extensions);

            modelThings.AddRange(poco.ExternalConstraintShapes);

            modelThings.AddRange(poco.FactTypeShapes);

            modelThings.AddRange(poco.FrequencyConstraintShapes);

            modelThings.AddRange(poco.ModelNoteShapes);

            modelThings.AddRange(poco.ObjectTypeShapes);

            modelThings.AddRange(poco.RingConstraintShapes);

            modelThings.AddRange(poco.ValueComparisonConstraintShapes);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="OrmDiagram"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmDiagram"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Diagrams.OrmDiagram poco, HashSet<string> identifiers)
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

            poco.ExternalConstraintShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.FactTypeShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.FrequencyConstraintShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ModelNoteShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ObjectTypeShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.RingConstraintShapes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ValueComparisonConstraintShapes.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
