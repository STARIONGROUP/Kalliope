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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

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

            var externalConstraintShapesIndex = 0;
            foreach (var identifier in dto.ExternalConstraintShapes)
            {
                if (externalConstraintShapesIndex < poco.ExternalConstraintShapes.Count && poco.ExternalConstraintShapes[externalConstraintShapesIndex].Id == identifier)
                {
                    externalConstraintShapesIndex++;
                    continue;
                }

                var existingIndex = poco.ExternalConstraintShapes.FindIndex(externalConstraintShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var externalConstraintShape = poco.ExternalConstraintShapes[existingIndex];
                    poco.ExternalConstraintShapes.RemoveAt(existingIndex);
                    poco.ExternalConstraintShapes.Insert(externalConstraintShapesIndex, externalConstraintShape);
                    externalConstraintShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var externalConstraintShape = (ExternalConstraintShape)lazyPoco.Value;
                    poco.ExternalConstraintShapes.Insert(externalConstraintShapesIndex, externalConstraintShape);
                    externalConstraintShapesIndex++;
                }
            }

            var factTypeShapesIndex = 0;
            foreach (var identifier in dto.FactTypeShapes)
            {
                if (factTypeShapesIndex < poco.FactTypeShapes.Count && poco.FactTypeShapes[factTypeShapesIndex].Id == identifier)
                {
                    factTypeShapesIndex++;
                    continue;
                }

                var existingIndex = poco.FactTypeShapes.FindIndex(factTypeShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var factTypeShape = poco.FactTypeShapes[existingIndex];
                    poco.FactTypeShapes.RemoveAt(existingIndex);
                    poco.FactTypeShapes.Insert(factTypeShapesIndex, factTypeShape);
                    factTypeShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var factTypeShape = (FactTypeShape)lazyPoco.Value;
                    poco.FactTypeShapes.Insert(factTypeShapesIndex, factTypeShape);
                    factTypeShapesIndex++;
                }
            }

            var frequencyConstraintShapesIndex = 0;
            foreach (var identifier in dto.FrequencyConstraintShapes)
            {
                if (frequencyConstraintShapesIndex < poco.FrequencyConstraintShapes.Count && poco.FrequencyConstraintShapes[frequencyConstraintShapesIndex].Id == identifier)
                {
                    frequencyConstraintShapesIndex++;
                    continue;
                }

                var existingIndex = poco.FrequencyConstraintShapes.FindIndex(frequencyConstraintShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var frequencyConstraintShape = poco.FrequencyConstraintShapes[existingIndex];
                    poco.FrequencyConstraintShapes.RemoveAt(existingIndex);
                    poco.FrequencyConstraintShapes.Insert(frequencyConstraintShapesIndex, frequencyConstraintShape);
                    frequencyConstraintShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var frequencyConstraintShape = (FrequencyConstraintShape)lazyPoco.Value;
                    poco.FrequencyConstraintShapes.Insert(frequencyConstraintShapesIndex, frequencyConstraintShape);
                    frequencyConstraintShapesIndex++;
                }
            }

            var modelNoteShapesIndex = 0;
            foreach (var identifier in dto.ModelNoteShapes)
            {
                if (modelNoteShapesIndex < poco.ModelNoteShapes.Count && poco.ModelNoteShapes[modelNoteShapesIndex].Id == identifier)
                {
                    modelNoteShapesIndex++;
                    continue;
                }

                var existingIndex = poco.ModelNoteShapes.FindIndex(modelNoteShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelNoteShape = poco.ModelNoteShapes[existingIndex];
                    poco.ModelNoteShapes.RemoveAt(existingIndex);
                    poco.ModelNoteShapes.Insert(modelNoteShapesIndex, modelNoteShape);
                    modelNoteShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelNoteShape = (ModelNoteShape)lazyPoco.Value;
                    poco.ModelNoteShapes.Insert(modelNoteShapesIndex, modelNoteShape);
                    modelNoteShapesIndex++;
                }
            }

            var objectTypeShapesIndex = 0;
            foreach (var identifier in dto.ObjectTypeShapes)
            {
                if (objectTypeShapesIndex < poco.ObjectTypeShapes.Count && poco.ObjectTypeShapes[objectTypeShapesIndex].Id == identifier)
                {
                    objectTypeShapesIndex++;
                    continue;
                }

                var existingIndex = poco.ObjectTypeShapes.FindIndex(objectTypeShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var objectTypeShape = poco.ObjectTypeShapes[existingIndex];
                    poco.ObjectTypeShapes.RemoveAt(existingIndex);
                    poco.ObjectTypeShapes.Insert(objectTypeShapesIndex, objectTypeShape);
                    objectTypeShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var objectTypeShape = (ObjectTypeShape)lazyPoco.Value;
                    poco.ObjectTypeShapes.Insert(objectTypeShapesIndex, objectTypeShape);
                    objectTypeShapesIndex++;
                }
            }

            var ringConstraintShapesIndex = 0;
            foreach (var identifier in dto.RingConstraintShapes)
            {
                if (ringConstraintShapesIndex < poco.RingConstraintShapes.Count && poco.RingConstraintShapes[ringConstraintShapesIndex].Id == identifier)
                {
                    ringConstraintShapesIndex++;
                    continue;
                }

                var existingIndex = poco.RingConstraintShapes.FindIndex(ringConstraintShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var ringConstraintShape = poco.RingConstraintShapes[existingIndex];
                    poco.RingConstraintShapes.RemoveAt(existingIndex);
                    poco.RingConstraintShapes.Insert(ringConstraintShapesIndex, ringConstraintShape);
                    ringConstraintShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var ringConstraintShape = (RingConstraintShape)lazyPoco.Value;
                    poco.RingConstraintShapes.Insert(ringConstraintShapesIndex, ringConstraintShape);
                    ringConstraintShapesIndex++;
                }
            }

            if (poco.Subject == null && !string.IsNullOrEmpty(dto.Subject) && cache.TryGetValue(dto.Subject, out lazyPoco))
            {
                poco.Subject = (OrmModel)lazyPoco.Value;
            }

            var valueComparisonConstraintShapesIndex = 0;
            foreach (var identifier in dto.ValueComparisonConstraintShapes)
            {
                if (valueComparisonConstraintShapesIndex < poco.ValueComparisonConstraintShapes.Count && poco.ValueComparisonConstraintShapes[valueComparisonConstraintShapesIndex].Id == identifier)
                {
                    valueComparisonConstraintShapesIndex++;
                    continue;
                }

                var existingIndex = poco.ValueComparisonConstraintShapes.FindIndex(valueComparisonConstraintShapesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var valueComparisonConstraintShape = poco.ValueComparisonConstraintShapes[existingIndex];
                    poco.ValueComparisonConstraintShapes.RemoveAt(existingIndex);
                    poco.ValueComparisonConstraintShapes.Insert(valueComparisonConstraintShapesIndex, valueComparisonConstraintShape);
                    valueComparisonConstraintShapesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var valueComparisonConstraintShape = (ValueComparisonConstraintShape)lazyPoco.Value;
                    poco.ValueComparisonConstraintShapes.Insert(valueComparisonConstraintShapesIndex, valueComparisonConstraintShape);
                    valueComparisonConstraintShapesIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
