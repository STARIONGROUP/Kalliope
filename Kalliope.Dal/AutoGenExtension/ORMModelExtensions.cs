// -------------------------------------------------------------------------------------------------
// <copyright file="OrmModelExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="OrmModel"/> class
    /// </summary>
    public static class OrmModelExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="OrmModel"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmModel"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="OrmModel"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.OrmModel poco, Kalliope.DTO.OrmModel dto)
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

            var dataTypesToDelete = poco.DataTypes.Select(x => x.Id).Except(dto.DataTypes).ToList();
            identifiersOfObjectsToDelete.AddRange(dataTypesToDelete);
            foreach (var identifier in dataTypesToDelete)
            {
                var dataType = poco.DataTypes.Single(x => x.Id == identifier);
                poco.DataTypes.Remove(dataType);
            }

            if (poco.Definition != null && poco.Definition.Id != dto.Definition)
            {
                identifiersOfObjectsToDelete.Add(poco.Definition.Id);
                poco.Definition = null;
            }

            var errorsToDelete = poco.Errors.Select(x => x.Id).Except(dto.Errors).ToList();
            identifiersOfObjectsToDelete.AddRange(errorsToDelete);
            foreach (var identifier in errorsToDelete)
            {
                var modelError = poco.Errors.Single(x => x.Id == identifier);
                poco.Errors.Remove(modelError);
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

            var factTypesToDelete = poco.FactTypes.Select(x => x.Id).Except(dto.FactTypes).ToList();
            identifiersOfObjectsToDelete.AddRange(factTypesToDelete);
            foreach (var identifier in factTypesToDelete)
            {
                var factType = poco.FactTypes.Single(x => x.Id == identifier);
                poco.FactTypes.Remove(factType);
            }

            var functionsToDelete = poco.Functions.Select(x => x.Id).Except(dto.Functions).ToList();
            identifiersOfObjectsToDelete.AddRange(functionsToDelete);
            foreach (var identifier in functionsToDelete)
            {
                var function = poco.Functions.Single(x => x.Id == identifier);
                poco.Functions.Remove(function);
            }

            var generalRulesToDelete = poco.GeneralRules.Select(x => x.Id).Except(dto.GeneralRules).ToList();
            identifiersOfObjectsToDelete.AddRange(generalRulesToDelete);
            foreach (var identifier in generalRulesToDelete)
            {
                var generalRule = poco.GeneralRules.Single(x => x.Id == identifier);
                poco.GeneralRules.Remove(generalRule);
            }

            poco.Name = dto.Name;

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            var notesToDelete = poco.Notes.Select(x => x.Id).Except(dto.Notes).ToList();
            identifiersOfObjectsToDelete.AddRange(notesToDelete);
            foreach (var identifier in notesToDelete)
            {
                var modelNote = poco.Notes.Single(x => x.Id == identifier);
                poco.Notes.Remove(modelNote);
            }

            var objectTypesToDelete = poco.ObjectTypes.Select(x => x.Id).Except(dto.ObjectTypes).ToList();
            identifiersOfObjectsToDelete.AddRange(objectTypesToDelete);
            foreach (var identifier in objectTypesToDelete)
            {
                var objectType = poco.ObjectTypes.Single(x => x.Id == identifier);
                poco.ObjectTypes.Remove(objectType);
            }

            var recognizedPhrasesToDelete = poco.RecognizedPhrases.Select(x => x.Id).Except(dto.RecognizedPhrases).ToList();
            identifiersOfObjectsToDelete.AddRange(recognizedPhrasesToDelete);
            foreach (var identifier in recognizedPhrasesToDelete)
            {
                var recognizedPhrase = poco.RecognizedPhrases.Single(x => x.Id == identifier);
                poco.RecognizedPhrases.Remove(recognizedPhrase);
            }

            var referenceModeKindsToDelete = poco.ReferenceModeKinds.Select(x => x.Id).Except(dto.ReferenceModeKinds).ToList();
            identifiersOfObjectsToDelete.AddRange(referenceModeKindsToDelete);
            foreach (var identifier in referenceModeKindsToDelete)
            {
                var referenceModeKind = poco.ReferenceModeKinds.Single(x => x.Id == identifier);
                poco.ReferenceModeKinds.Remove(referenceModeKind);
            }

            var referenceModesToDelete = poco.ReferenceModes.Select(x => x.Id).Except(dto.ReferenceModes).ToList();
            identifiersOfObjectsToDelete.AddRange(referenceModesToDelete);
            foreach (var identifier in referenceModesToDelete)
            {
                var referenceMode = poco.ReferenceModes.Single(x => x.Id == identifier);
                poco.ReferenceModes.Remove(referenceMode);
            }

            var setComparisonConstraintsToDelete = poco.SetComparisonConstraints.Select(x => x.Id).Except(dto.SetComparisonConstraints).ToList();
            identifiersOfObjectsToDelete.AddRange(setComparisonConstraintsToDelete);
            foreach (var identifier in setComparisonConstraintsToDelete)
            {
                var setComparisonConstraint = poco.SetComparisonConstraints.Single(x => x.Id == identifier);
                poco.SetComparisonConstraints.Remove(setComparisonConstraint);
            }

            var setConstraintsToDelete = poco.SetConstraints.Select(x => x.Id).Except(dto.SetConstraints).ToList();
            identifiersOfObjectsToDelete.AddRange(setConstraintsToDelete);
            foreach (var identifier in setConstraintsToDelete)
            {
                var setConstraint = poco.SetConstraints.Single(x => x.Id == identifier);
                poco.SetConstraints.Remove(setConstraint);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="OrmModel"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmModel"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="OrmModel"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.OrmModel poco, Kalliope.DTO.OrmModel dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.DataTypes.UpdateReferences(dto.DataTypes, cache);

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out var lazyDefinition))
            {
                poco.Definition = (Definition)lazyDefinition.Value;
            }

            poco.Errors.UpdateReferences(dto.Errors, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.FactTypes.UpdateReferences(dto.FactTypes, cache);

            poco.Functions.UpdateReferences(dto.Functions, cache);

            poco.GeneralRules.UpdateReferences(dto.GeneralRules, cache);

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }

            poco.Notes.UpdateReferences(dto.Notes, cache);

            poco.ObjectTypes.UpdateReferences(dto.ObjectTypes, cache);

            poco.RecognizedPhrases.UpdateReferences(dto.RecognizedPhrases, cache);

            poco.ReferenceModeKinds.UpdateReferences(dto.ReferenceModeKinds, cache);

            poco.ReferenceModes.UpdateReferences(dto.ReferenceModes, cache);

            poco.SetComparisonConstraints.UpdateReferences(dto.SetComparisonConstraints, cache);

            poco.SetConstraints.UpdateReferences(dto.SetConstraints, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="OrmModel"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmModel"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.OrmModel poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.DataTypes);

            if (poco.Definition != null)
            {
                modelThings.Add(poco.Definition);
            }

            modelThings.AddRange(poco.Errors);

            modelThings.AddRange(poco.Extensions);

            modelThings.AddRange(poco.FactTypes);

            modelThings.AddRange(poco.Functions);

            modelThings.AddRange(poco.GeneralRules);

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            modelThings.AddRange(poco.Notes);

            modelThings.AddRange(poco.ObjectTypes);

            modelThings.AddRange(poco.RecognizedPhrases);

            modelThings.AddRange(poco.ReferenceModeKinds);

            modelThings.AddRange(poco.ReferenceModes);

            modelThings.AddRange(poco.SetComparisonConstraints);

            modelThings.AddRange(poco.SetConstraints);

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="OrmModel"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="OrmModel"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.OrmModel poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.DataTypes.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Definition != null && identifiers.Contains(poco.Definition.Id))
            {
                poco.Definition = null;
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            poco.FactTypes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Functions.RemoveAll(x => identifiers.Contains(x.Id));

            poco.GeneralRules.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }

            poco.Notes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ObjectTypes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.RecognizedPhrases.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ReferenceModeKinds.RemoveAll(x => identifiers.Contains(x.Id));

            poco.ReferenceModes.RemoveAll(x => identifiers.Contains(x.Id));

            poco.SetComparisonConstraints.RemoveAll(x => identifiers.Contains(x.Id));

            poco.SetConstraints.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
