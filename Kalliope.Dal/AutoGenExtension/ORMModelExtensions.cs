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

            Lazy<Kalliope.Core.ModelThing> lazyPoco;

            var associatedModelErrorsToAdd = dto.AssociatedModelErrors.Except(poco.AssociatedModelErrors.Select(x => x.Id));
            foreach (var identifier in associatedModelErrorsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.AssociatedModelErrors.Add(modelError);
                }
            }

            var dataTypesToAdd = dto.DataTypes.Except(poco.DataTypes.Select(x => x.Id));
            foreach (var identifier in dataTypesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var dataType = (DataType)lazyPoco.Value;
                    poco.DataTypes.Add(dataType);
                }
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out lazyPoco))
            {
                poco.Definition = (Definition)lazyPoco.Value;
            }

            var errorsToAdd = dto.Errors.Except(poco.Errors.Select(x => x.Id));
            foreach (var identifier in errorsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.Errors.Add(modelError);
                }
            }

            var extensionModelErrorsToAdd = dto.ExtensionModelErrors.Except(poco.ExtensionModelErrors.Select(x => x.Id));
            foreach (var identifier in extensionModelErrorsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.ExtensionModelErrors.Add(modelError);
                }
            }

            var extensionsToAdd = dto.Extensions.Except(poco.Extensions.Select(x => x.Id));
            foreach (var identifier in extensionsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var extension = (Extension)lazyPoco.Value;
                    poco.Extensions.Add(extension);
                }
            }

            var factTypesToAdd = dto.FactTypes.Except(poco.FactTypes.Select(x => x.Id));
            foreach (var identifier in factTypesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var factType = (FactType)lazyPoco.Value;
                    poco.FactTypes.Add(factType);
                }
            }

            var functionsToAdd = dto.Functions.Except(poco.Functions.Select(x => x.Id));
            foreach (var identifier in functionsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var function = (Function)lazyPoco.Value;
                    poco.Functions.Add(function);
                }
            }

            var generalRulesToAdd = dto.GeneralRules.Except(poco.GeneralRules.Select(x => x.Id));
            foreach (var identifier in generalRulesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var generalRule = (GeneralRule)lazyPoco.Value;
                    poco.GeneralRules.Add(generalRule);
                }
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var notesToAdd = dto.Notes.Except(poco.Notes.Select(x => x.Id));
            foreach (var identifier in notesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelNote = (ModelNote)lazyPoco.Value;
                    poco.Notes.Add(modelNote);
                }
            }

            var objectTypesToAdd = dto.ObjectTypes.Except(poco.ObjectTypes.Select(x => x.Id));
            foreach (var identifier in objectTypesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var objectType = (ObjectType)lazyPoco.Value;
                    poco.ObjectTypes.Add(objectType);
                }
            }

            var recognizedPhrasesToAdd = dto.RecognizedPhrases.Except(poco.RecognizedPhrases.Select(x => x.Id));
            foreach (var identifier in recognizedPhrasesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var recognizedPhrase = (RecognizedPhrase)lazyPoco.Value;
                    poco.RecognizedPhrases.Add(recognizedPhrase);
                }
            }

            var referenceModeKindsToAdd = dto.ReferenceModeKinds.Except(poco.ReferenceModeKinds.Select(x => x.Id));
            foreach (var identifier in referenceModeKindsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var referenceModeKind = (ReferenceModeKind)lazyPoco.Value;
                    poco.ReferenceModeKinds.Add(referenceModeKind);
                }
            }

            var referenceModesToAdd = dto.ReferenceModes.Except(poco.ReferenceModes.Select(x => x.Id));
            foreach (var identifier in referenceModesToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var referenceMode = (ReferenceMode)lazyPoco.Value;
                    poco.ReferenceModes.Add(referenceMode);
                }
            }

            var setComparisonConstraintsToAdd = dto.SetComparisonConstraints.Except(poco.SetComparisonConstraints.Select(x => x.Id));
            foreach (var identifier in setComparisonConstraintsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setComparisonConstraint = (SetComparisonConstraint)lazyPoco.Value;
                    poco.SetComparisonConstraints.Add(setComparisonConstraint);
                }
            }

            var setConstraintsToAdd = dto.SetConstraints.Except(poco.SetConstraints.Select(x => x.Id));
            foreach (var identifier in setConstraintsToAdd)
            {
                if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setConstraint = (SetConstraint)lazyPoco.Value;
                    poco.SetConstraints.Add(setConstraint);
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
