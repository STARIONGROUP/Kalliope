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

            var dataTypesIndex = 0;
            foreach (var identifier in dto.DataTypes)
            {
                if (dataTypesIndex < poco.DataTypes.Count && poco.DataTypes[dataTypesIndex].Id == identifier)
                {
                    dataTypesIndex++;
                    continue;
                }

                var existingIndex = poco.DataTypes.FindIndex(dataTypesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var dataType = poco.DataTypes[existingIndex];
                    poco.DataTypes.RemoveAt(existingIndex);
                    poco.DataTypes.Insert(dataTypesIndex, dataType);
                    dataTypesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var dataType = (DataType)lazyPoco.Value;
                    poco.DataTypes.Insert(dataTypesIndex, dataType);
                    dataTypesIndex++;
                }
            }

            if (poco.Definition == null && !string.IsNullOrEmpty(dto.Definition) && cache.TryGetValue(dto.Definition, out lazyPoco))
            {
                poco.Definition = (Definition)lazyPoco.Value;
            }

            var errorsIndex = 0;
            foreach (var identifier in dto.Errors)
            {
                if (errorsIndex < poco.Errors.Count && poco.Errors[errorsIndex].Id == identifier)
                {
                    errorsIndex++;
                    continue;
                }

                var existingIndex = poco.Errors.FindIndex(errorsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelError = poco.Errors[existingIndex];
                    poco.Errors.RemoveAt(existingIndex);
                    poco.Errors.Insert(errorsIndex, modelError);
                    errorsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelError = (ModelError)lazyPoco.Value;
                    poco.Errors.Insert(errorsIndex, modelError);
                    errorsIndex++;
                }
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

            var functionsIndex = 0;
            foreach (var identifier in dto.Functions)
            {
                if (functionsIndex < poco.Functions.Count && poco.Functions[functionsIndex].Id == identifier)
                {
                    functionsIndex++;
                    continue;
                }

                var existingIndex = poco.Functions.FindIndex(functionsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var function = poco.Functions[existingIndex];
                    poco.Functions.RemoveAt(existingIndex);
                    poco.Functions.Insert(functionsIndex, function);
                    functionsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var function = (Function)lazyPoco.Value;
                    poco.Functions.Insert(functionsIndex, function);
                    functionsIndex++;
                }
            }

            var generalRulesIndex = 0;
            foreach (var identifier in dto.GeneralRules)
            {
                if (generalRulesIndex < poco.GeneralRules.Count && poco.GeneralRules[generalRulesIndex].Id == identifier)
                {
                    generalRulesIndex++;
                    continue;
                }

                var existingIndex = poco.GeneralRules.FindIndex(generalRulesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var generalRule = poco.GeneralRules[existingIndex];
                    poco.GeneralRules.RemoveAt(existingIndex);
                    poco.GeneralRules.Insert(generalRulesIndex, generalRule);
                    generalRulesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var generalRule = (GeneralRule)lazyPoco.Value;
                    poco.GeneralRules.Insert(generalRulesIndex, generalRule);
                    generalRulesIndex++;
                }
            }

            if (poco.Note == null && !string.IsNullOrEmpty(dto.Note) && cache.TryGetValue(dto.Note, out lazyPoco))
            {
                poco.Note = (Note)lazyPoco.Value;
            }

            var notesIndex = 0;
            foreach (var identifier in dto.Notes)
            {
                if (notesIndex < poco.Notes.Count && poco.Notes[notesIndex].Id == identifier)
                {
                    notesIndex++;
                    continue;
                }

                var existingIndex = poco.Notes.FindIndex(notesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var modelNote = poco.Notes[existingIndex];
                    poco.Notes.RemoveAt(existingIndex);
                    poco.Notes.Insert(notesIndex, modelNote);
                    notesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var modelNote = (ModelNote)lazyPoco.Value;
                    poco.Notes.Insert(notesIndex, modelNote);
                    notesIndex++;
                }
            }

            var objectTypesIndex = 0;
            foreach (var identifier in dto.ObjectTypes)
            {
                if (objectTypesIndex < poco.ObjectTypes.Count && poco.ObjectTypes[objectTypesIndex].Id == identifier)
                {
                    objectTypesIndex++;
                    continue;
                }

                var existingIndex = poco.ObjectTypes.FindIndex(objectTypesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var objectType = poco.ObjectTypes[existingIndex];
                    poco.ObjectTypes.RemoveAt(existingIndex);
                    poco.ObjectTypes.Insert(objectTypesIndex, objectType);
                    objectTypesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var objectType = (ObjectType)lazyPoco.Value;
                    poco.ObjectTypes.Insert(objectTypesIndex, objectType);
                    objectTypesIndex++;
                }
            }

            var recognizedPhrasesIndex = 0;
            foreach (var identifier in dto.RecognizedPhrases)
            {
                if (recognizedPhrasesIndex < poco.RecognizedPhrases.Count && poco.RecognizedPhrases[recognizedPhrasesIndex].Id == identifier)
                {
                    recognizedPhrasesIndex++;
                    continue;
                }

                var existingIndex = poco.RecognizedPhrases.FindIndex(recognizedPhrasesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var recognizedPhrase = poco.RecognizedPhrases[existingIndex];
                    poco.RecognizedPhrases.RemoveAt(existingIndex);
                    poco.RecognizedPhrases.Insert(recognizedPhrasesIndex, recognizedPhrase);
                    recognizedPhrasesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var recognizedPhrase = (RecognizedPhrase)lazyPoco.Value;
                    poco.RecognizedPhrases.Insert(recognizedPhrasesIndex, recognizedPhrase);
                    recognizedPhrasesIndex++;
                }
            }

            var referenceModeKindsIndex = 0;
            foreach (var identifier in dto.ReferenceModeKinds)
            {
                if (referenceModeKindsIndex < poco.ReferenceModeKinds.Count && poco.ReferenceModeKinds[referenceModeKindsIndex].Id == identifier)
                {
                    referenceModeKindsIndex++;
                    continue;
                }

                var existingIndex = poco.ReferenceModeKinds.FindIndex(referenceModeKindsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var referenceModeKind = poco.ReferenceModeKinds[existingIndex];
                    poco.ReferenceModeKinds.RemoveAt(existingIndex);
                    poco.ReferenceModeKinds.Insert(referenceModeKindsIndex, referenceModeKind);
                    referenceModeKindsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var referenceModeKind = (ReferenceModeKind)lazyPoco.Value;
                    poco.ReferenceModeKinds.Insert(referenceModeKindsIndex, referenceModeKind);
                    referenceModeKindsIndex++;
                }
            }

            var referenceModesIndex = 0;
            foreach (var identifier in dto.ReferenceModes)
            {
                if (referenceModesIndex < poco.ReferenceModes.Count && poco.ReferenceModes[referenceModesIndex].Id == identifier)
                {
                    referenceModesIndex++;
                    continue;
                }

                var existingIndex = poco.ReferenceModes.FindIndex(referenceModesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var referenceMode = poco.ReferenceModes[existingIndex];
                    poco.ReferenceModes.RemoveAt(existingIndex);
                    poco.ReferenceModes.Insert(referenceModesIndex, referenceMode);
                    referenceModesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var referenceMode = (ReferenceMode)lazyPoco.Value;
                    poco.ReferenceModes.Insert(referenceModesIndex, referenceMode);
                    referenceModesIndex++;
                }
            }

            var setComparisonConstraintsIndex = 0;
            foreach (var identifier in dto.SetComparisonConstraints)
            {
                if (setComparisonConstraintsIndex < poco.SetComparisonConstraints.Count && poco.SetComparisonConstraints[setComparisonConstraintsIndex].Id == identifier)
                {
                    setComparisonConstraintsIndex++;
                    continue;
                }

                var existingIndex = poco.SetComparisonConstraints.FindIndex(setComparisonConstraintsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var setComparisonConstraint = poco.SetComparisonConstraints[existingIndex];
                    poco.SetComparisonConstraints.RemoveAt(existingIndex);
                    poco.SetComparisonConstraints.Insert(setComparisonConstraintsIndex, setComparisonConstraint);
                    setComparisonConstraintsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setComparisonConstraint = (SetComparisonConstraint)lazyPoco.Value;
                    poco.SetComparisonConstraints.Insert(setComparisonConstraintsIndex, setComparisonConstraint);
                    setComparisonConstraintsIndex++;
                }
            }

            var setConstraintsIndex = 0;
            foreach (var identifier in dto.SetConstraints)
            {
                if (setConstraintsIndex < poco.SetConstraints.Count && poco.SetConstraints[setConstraintsIndex].Id == identifier)
                {
                    setConstraintsIndex++;
                    continue;
                }

                var existingIndex = poco.SetConstraints.FindIndex(setConstraintsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var setConstraint = poco.SetConstraints[existingIndex];
                    poco.SetConstraints.RemoveAt(existingIndex);
                    poco.SetConstraints.Insert(setConstraintsIndex, setConstraint);
                    setConstraintsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var setConstraint = (SetConstraint)lazyPoco.Value;
                    poco.SetConstraints.Insert(setConstraintsIndex, setConstraint);
                    setConstraintsIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
