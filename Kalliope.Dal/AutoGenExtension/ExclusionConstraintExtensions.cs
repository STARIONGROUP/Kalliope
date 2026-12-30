// -------------------------------------------------------------------------------------------------
// <copyright file="ExclusionConstraintExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ExclusionConstraint"/> class
    /// </summary>
    public static class ExclusionConstraintExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ExclusionConstraint"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ExclusionConstraint"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ExclusionConstraint"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ExclusionConstraint poco, Kalliope.DTO.ExclusionConstraint dto)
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

            if (poco.ArityMismatchError != null && poco.ArityMismatchError.Id != dto.ArityMismatchError)
            {
                identifiersOfObjectsToDelete.Add(poco.ArityMismatchError.Id);
                poco.ArityMismatchError = null;
            }

            var associatedModelErrorsToDelete = poco.AssociatedModelErrors.Select(x => x.Id).Except(dto.AssociatedModelErrors).ToList();
            foreach (var identifier in associatedModelErrorsToDelete)
            {
                var modelError = poco.AssociatedModelErrors.Single(x => x.Id == identifier);
                poco.AssociatedModelErrors.Remove(modelError);
            }

            var compatibleRolePlayerTypeErrorsToDelete = poco.CompatibleRolePlayerTypeErrors.Select(x => x.Id).Except(dto.CompatibleRolePlayerTypeErrors).ToList();
            identifiersOfObjectsToDelete.AddRange(compatibleRolePlayerTypeErrorsToDelete);
            foreach (var identifier in compatibleRolePlayerTypeErrorsToDelete)
            {
                var compatibleRolePlayerTypeError = poco.CompatibleRolePlayerTypeErrors.Single(x => x.Id == identifier);
                poco.CompatibleRolePlayerTypeErrors.Remove(compatibleRolePlayerTypeError);
            }

            var contradictionErrorToDelete = poco.ContradictionError.Select(x => x.Id).Except(dto.ContradictionError).ToList();
            foreach (var identifier in contradictionErrorToDelete)
            {
                var contradictionError = poco.ContradictionError.Single(x => x.Id == identifier);
                poco.ContradictionError.Remove(contradictionError);
            }

            if (poco.ControlledByUnaryFactType != null && poco.ControlledByUnaryFactType.Id != dto.ControlledByUnaryFactType)
            {
                poco.ControlledByUnaryFactType = null;
            }

            if (poco.Definition != null && poco.Definition.Id != dto.Definition)
            {
                identifiersOfObjectsToDelete.Add(poco.Definition.Id);
                poco.Definition = null;
            }

            if (poco.DuplicateNameError != null && poco.DuplicateNameError.Id != dto.DuplicateNameError)
            {
                poco.DuplicateNameError = null;
            }

            if (poco.EqualityOrSubsetImpliedByMandatoryError != null && poco.EqualityOrSubsetImpliedByMandatoryError.Id != dto.EqualityOrSubsetImpliedByMandatoryError)
            {
                identifiersOfObjectsToDelete.Add(poco.EqualityOrSubsetImpliedByMandatoryError.Id);
                poco.EqualityOrSubsetImpliedByMandatoryError = null;
            }

            if (poco.ExclusionContradictsEqualityError != null && poco.ExclusionContradictsEqualityError.Id != dto.ExclusionContradictsEqualityError)
            {
                poco.ExclusionContradictsEqualityError = null;
            }

            if (poco.ExclusionContradictsMandatoryError != null && poco.ExclusionContradictsMandatoryError.Id != dto.ExclusionContradictsMandatoryError)
            {
                poco.ExclusionContradictsMandatoryError = null;
            }

            if (poco.ExclusionContradictsSubsetError != null && poco.ExclusionContradictsSubsetError.Id != dto.ExclusionContradictsSubsetError)
            {
                poco.ExclusionContradictsSubsetError = null;
            }

            if (poco.ExclusiveOrMandatoryConstraint != null && poco.ExclusiveOrMandatoryConstraint.Id != dto.ExclusiveOrMandatoryConstraint)
            {
                poco.ExclusiveOrMandatoryConstraint = null;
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
            foreach (var identifier in factTypesToDelete)
            {
                var factType = poco.FactTypes.Single(x => x.Id == identifier);
                poco.FactTypes.Remove(factType);
            }

            if (poco.ImplicationError != null && poco.ImplicationError.Id != dto.ImplicationError)
            {
                poco.ImplicationError = null;
            }

            poco.Modality = dto.Modality;

            poco.Name = dto.Name;

            if (poco.Note != null && poco.Note.Id != dto.Note)
            {
                identifiersOfObjectsToDelete.Add(poco.Note.Id);
                poco.Note = null;
            }

            var roleSequencesToDelete = poco.RoleSequences.Select(x => x.Id).Except(dto.RoleSequences).ToList();
            identifiersOfObjectsToDelete.AddRange(roleSequencesToDelete);
            foreach (var identifier in roleSequencesToDelete)
            {
                var setComparisonConstraintRoleSequence = poco.RoleSequences.Single(x => x.Id == identifier);
                poco.RoleSequences.Remove(setComparisonConstraintRoleSequence);
            }

            if (poco.TooFewRoleSequencesError != null && poco.TooFewRoleSequencesError.Id != dto.TooFewRoleSequencesError)
            {
                identifiersOfObjectsToDelete.Add(poco.TooFewRoleSequencesError.Id);
                poco.TooFewRoleSequencesError = null;
            }

            if (poco.TooManyRoleSequencesError != null && poco.TooManyRoleSequencesError.Id != dto.TooManyRoleSequencesError)
            {
                identifiersOfObjectsToDelete.Add(poco.TooManyRoleSequencesError.Id);
                poco.TooManyRoleSequencesError = null;
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ExclusionConstraint"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ExclusionConstraint"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ExclusionConstraint"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ExclusionConstraint poco, Kalliope.DTO.ExclusionConstraint dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            if (poco.ArityMismatchError == null && !string.IsNullOrEmpty(dto.ArityMismatchError) && cache.TryGetValue(dto.ArityMismatchError, out var lazyArityMismatchError))
            {
                poco.ArityMismatchError = (ExternalConstraintRoleSequenceArityMismatchError)lazyArityMismatchError.Value;
            }

            poco.AssociatedModelErrors.UpdateReferences(dto.AssociatedModelErrors, cache);

            poco.CompatibleRolePlayerTypeErrors.UpdateReferences(dto.CompatibleRolePlayerTypeErrors, cache);

            poco.ContradictionError.UpdateReferences(dto.ContradictionError, cache);

            if (poco.ControlledByUnaryFactType == null && !string.IsNullOrEmpty(dto.ControlledByUnaryFactType) && cache.TryGetValue(dto.ControlledByUnaryFactType, out var lazyControlledByUnaryFactType))
            {
                poco.ControlledByUnaryFactType = (FactType)lazyControlledByUnaryFactType.Value;
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out var lazyDefinition))
            {
                poco.Definition = (Definition)lazyDefinition.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out var lazyDuplicateNameError))
            {
                poco.DuplicateNameError = (ConstraintDuplicateNameError)lazyDuplicateNameError.Value;
            }

            if (poco.EqualityOrSubsetImpliedByMandatoryError == null && !string.IsNullOrEmpty(dto.EqualityOrSubsetImpliedByMandatoryError) && cache.TryGetValue(dto.EqualityOrSubsetImpliedByMandatoryError, out var lazyEqualityOrSubsetImpliedByMandatoryError))
            {
                poco.EqualityOrSubsetImpliedByMandatoryError = (EqualityOrSubsetImpliedByMandatoryError)lazyEqualityOrSubsetImpliedByMandatoryError.Value;
            }

            if (poco.ExclusionContradictsEqualityError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsEqualityError) && cache.TryGetValue(dto.ExclusionContradictsEqualityError, out var lazyExclusionContradictsEqualityError))
            {
                poco.ExclusionContradictsEqualityError = (ExclusionContradictsEqualityError)lazyExclusionContradictsEqualityError.Value;
            }

            if (poco.ExclusionContradictsMandatoryError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsMandatoryError) && cache.TryGetValue(dto.ExclusionContradictsMandatoryError, out var lazyExclusionContradictsMandatoryError))
            {
                poco.ExclusionContradictsMandatoryError = (ExclusionContradictsMandatoryError)lazyExclusionContradictsMandatoryError.Value;
            }

            if (poco.ExclusionContradictsSubsetError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsSubsetError) && cache.TryGetValue(dto.ExclusionContradictsSubsetError, out var lazyExclusionContradictsSubsetError))
            {
                poco.ExclusionContradictsSubsetError = (ExclusionContradictsSubsetError)lazyExclusionContradictsSubsetError.Value;
            }

            if (poco.ExclusiveOrMandatoryConstraint == null && !string.IsNullOrEmpty(dto.ExclusiveOrMandatoryConstraint) && cache.TryGetValue(dto.ExclusiveOrMandatoryConstraint, out var lazyExclusiveOrMandatoryConstraint))
            {
                poco.ExclusiveOrMandatoryConstraint = (MandatoryConstraint)lazyExclusiveOrMandatoryConstraint.Value;
            }

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            poco.FactTypes.UpdateReferences(dto.FactTypes, cache);

            if (poco.ImplicationError == null && !string.IsNullOrEmpty(dto.ImplicationError) && cache.TryGetValue(dto.ImplicationError, out var lazyImplicationError))
            {
                poco.ImplicationError = (ImplicationError)lazyImplicationError.Value;
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out var lazyNote))
            {
                poco.Note = (Note)lazyNote.Value;
            }

            poco.RoleSequences.UpdateReferences(dto.RoleSequences, cache);

            if (poco.TooFewRoleSequencesError == null && !string.IsNullOrEmpty(dto.TooFewRoleSequencesError) && cache.TryGetValue(dto.TooFewRoleSequencesError, out var lazyTooFewRoleSequencesError))
            {
                poco.TooFewRoleSequencesError = (TooFewRoleSequencesError)lazyTooFewRoleSequencesError.Value;
            }

            if (poco.TooManyRoleSequencesError == null && !string.IsNullOrEmpty(dto.TooManyRoleSequencesError) && cache.TryGetValue(dto.TooManyRoleSequencesError, out var lazyTooManyRoleSequencesError))
            {
                poco.TooManyRoleSequencesError = (TooManyRoleSequencesError)lazyTooManyRoleSequencesError.Value;
            }
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="ExclusionConstraint"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ExclusionConstraint"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.ExclusionConstraint poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            if (poco.ArityMismatchError != null)
            {
                modelThings.Add(poco.ArityMismatchError);
            }

            modelThings.AddRange(poco.CompatibleRolePlayerTypeErrors);

            if (poco.Definition != null)
            {
                modelThings.Add(poco.Definition);
            }

            if (poco.EqualityOrSubsetImpliedByMandatoryError != null)
            {
                modelThings.Add(poco.EqualityOrSubsetImpliedByMandatoryError);
            }

            modelThings.AddRange(poco.Extensions);

            if (poco.Note != null)
            {
                modelThings.Add(poco.Note);
            }

            modelThings.AddRange(poco.RoleSequences);

            if (poco.TooFewRoleSequencesError != null)
            {
                modelThings.Add(poco.TooFewRoleSequencesError);
            }

            if (poco.TooManyRoleSequencesError != null)
            {
                modelThings.Add(poco.TooManyRoleSequencesError);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="ExclusionConstraint"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ExclusionConstraint"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.ExclusionConstraint poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            if (poco.Definition != null && identifiers.Contains(poco.Definition.Id))
            {
                poco.Definition = null;
            }

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.Note != null && identifiers.Contains(poco.Note.Id))
            {
                poco.Note = null;
            }

            poco.RoleSequences.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
