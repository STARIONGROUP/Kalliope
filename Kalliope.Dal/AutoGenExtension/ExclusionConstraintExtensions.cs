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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

            if (poco.ArityMismatchError == null && !string.IsNullOrEmpty(dto.ArityMismatchError) && cache.TryGetValue(dto.ArityMismatchError, out lazyPoco))
            {
                poco.ArityMismatchError = (ExternalConstraintRoleSequenceArityMismatchError)lazyPoco.Value;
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

            var compatibleRolePlayerTypeErrorsIndex = 0;
            foreach (var identifier in dto.CompatibleRolePlayerTypeErrors)
            {
                if (compatibleRolePlayerTypeErrorsIndex < poco.CompatibleRolePlayerTypeErrors.Count && poco.CompatibleRolePlayerTypeErrors[compatibleRolePlayerTypeErrorsIndex].Id == identifier)
                {
                    compatibleRolePlayerTypeErrorsIndex++;
                    continue;
                }

                var existingIndex = poco.CompatibleRolePlayerTypeErrors.FindIndex(compatibleRolePlayerTypeErrorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var compatibleRolePlayerTypeError = poco.CompatibleRolePlayerTypeErrors[existingIndex];
                    poco.CompatibleRolePlayerTypeErrors.RemoveAt(existingIndex);
                    poco.CompatibleRolePlayerTypeErrors.Insert(compatibleRolePlayerTypeErrorsIndex, compatibleRolePlayerTypeError);
                    compatibleRolePlayerTypeErrorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var compatibleRolePlayerTypeError = (CompatibleRolePlayerTypeError)lazyPoco.Value;
                    poco.CompatibleRolePlayerTypeErrors.Insert(compatibleRolePlayerTypeErrorsIndex, compatibleRolePlayerTypeError);
                    compatibleRolePlayerTypeErrorsIndex++;
                }
            }

            var contradictionErrorIndex = 0;
            foreach (var identifier in dto.ContradictionError)
            {
                if (contradictionErrorIndex < poco.ContradictionError.Count && poco.ContradictionError[contradictionErrorIndex].Id == identifier)
                {
                    contradictionErrorIndex++;
                    continue;
                }

                var existingIndex = poco.ContradictionError.FindIndex(contradictionErrorIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var contradictionError = poco.ContradictionError[existingIndex];
                    poco.ContradictionError.RemoveAt(existingIndex);
                    poco.ContradictionError.Insert(contradictionErrorIndex, contradictionError);
                    contradictionErrorIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var contradictionError = (ContradictionError)lazyPoco.Value;
                    poco.ContradictionError.Insert(contradictionErrorIndex, contradictionError);
                    contradictionErrorIndex++;
                }
            }

            if (poco.ControlledByUnaryFactType == null && !string.IsNullOrEmpty(dto.ControlledByUnaryFactType) && cache.TryGetValue(dto.ControlledByUnaryFactType, out lazyPoco))
            {
                poco.ControlledByUnaryFactType = (FactType)lazyPoco.Value;
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out lazyPoco))
            {
                poco.Definition = (Definition)lazyPoco.Value;
            }

            if (poco.DuplicateNameError == null && !string.IsNullOrEmpty(dto.DuplicateNameError) && cache.TryGetValue(dto.DuplicateNameError, out lazyPoco))
            {
                poco.DuplicateNameError = (ConstraintDuplicateNameError)lazyPoco.Value;
            }

            if (poco.EqualityOrSubsetImpliedByMandatoryError == null && !string.IsNullOrEmpty(dto.EqualityOrSubsetImpliedByMandatoryError) && cache.TryGetValue(dto.EqualityOrSubsetImpliedByMandatoryError, out lazyPoco))
            {
                poco.EqualityOrSubsetImpliedByMandatoryError = (EqualityOrSubsetImpliedByMandatoryError)lazyPoco.Value;
            }

            if (poco.ExclusionContradictsEqualityError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsEqualityError) && cache.TryGetValue(dto.ExclusionContradictsEqualityError, out lazyPoco))
            {
                poco.ExclusionContradictsEqualityError = (ExclusionContradictsEqualityError)lazyPoco.Value;
            }

            if (poco.ExclusionContradictsMandatoryError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsMandatoryError) && cache.TryGetValue(dto.ExclusionContradictsMandatoryError, out lazyPoco))
            {
                poco.ExclusionContradictsMandatoryError = (ExclusionContradictsMandatoryError)lazyPoco.Value;
            }

            if (poco.ExclusionContradictsSubsetError == null && !string.IsNullOrEmpty(dto.ExclusionContradictsSubsetError) && cache.TryGetValue(dto.ExclusionContradictsSubsetError, out lazyPoco))
            {
                poco.ExclusionContradictsSubsetError = (ExclusionContradictsSubsetError)lazyPoco.Value;
            }

            if (poco.ExclusiveOrMandatoryConstraint == null && !string.IsNullOrEmpty(dto.ExclusiveOrMandatoryConstraint) && cache.TryGetValue(dto.ExclusiveOrMandatoryConstraint, out lazyPoco))
            {
                poco.ExclusiveOrMandatoryConstraint = (MandatoryConstraint)lazyPoco.Value;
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

            var factTypesIndex = 0;
            foreach (var identifier in dto.FactTypes)
            {
                if (factTypesIndex < poco.FactTypes.Count && poco.FactTypes[factTypesIndex].Id == identifier)
                {
                    factTypesIndex++;
                    continue;
                }

                var existingIndex = poco.FactTypes.FindIndex(factTypesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var factType = poco.FactTypes[existingIndex];
                    poco.FactTypes.RemoveAt(existingIndex);
                    poco.FactTypes.Insert(factTypesIndex, factType);
                    factTypesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var factType = (FactType)lazyPoco.Value;
                    poco.FactTypes.Insert(factTypesIndex, factType);
                    factTypesIndex++;
                }
            }

            if (poco.ImplicationError == null && !string.IsNullOrEmpty(dto.ImplicationError) && cache.TryGetValue(dto.ImplicationError, out lazyPoco))
            {
                poco.ImplicationError = (ImplicationError)lazyPoco.Value;
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var roleSequencesIndex = 0;
            foreach (var identifier in dto.RoleSequences)
            {
                if (roleSequencesIndex < poco.RoleSequences.Count && poco.RoleSequences[roleSequencesIndex].Id == identifier)
                {
                    roleSequencesIndex++;
                    continue;
                }

                var existingIndex = poco.RoleSequences.FindIndex(roleSequencesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var setComparisonConstraintRoleSequence = poco.RoleSequences[existingIndex];
                    poco.RoleSequences.RemoveAt(existingIndex);
                    poco.RoleSequences.Insert(roleSequencesIndex, setComparisonConstraintRoleSequence);
                    roleSequencesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setComparisonConstraintRoleSequence = (SetComparisonConstraintRoleSequence)lazyPoco.Value;
                    poco.RoleSequences.Insert(roleSequencesIndex, setComparisonConstraintRoleSequence);
                    roleSequencesIndex++;
                }
            }

            if (poco.TooFewRoleSequencesError == null && !string.IsNullOrEmpty(dto.TooFewRoleSequencesError) && cache.TryGetValue(dto.TooFewRoleSequencesError, out lazyPoco))
            {
                poco.TooFewRoleSequencesError = (TooFewRoleSequencesError)lazyPoco.Value;
            }

            if (poco.TooManyRoleSequencesError == null && !string.IsNullOrEmpty(dto.TooManyRoleSequencesError) && cache.TryGetValue(dto.TooManyRoleSequencesError, out lazyPoco))
            {
                poco.TooManyRoleSequencesError = (TooManyRoleSequencesError)lazyPoco.Value;
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
