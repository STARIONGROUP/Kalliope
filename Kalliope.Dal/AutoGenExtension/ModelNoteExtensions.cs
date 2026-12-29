// -------------------------------------------------------------------------------------------------
// <copyright file="ModelNoteExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ModelNote"/> class
    /// </summary>
    public static class ModelNoteExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ModelNote"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ModelNote"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ModelNote"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ModelNote poco, Kalliope.DTO.ModelNote dto)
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

            var elementsToDelete = poco.Elements.Select(x => x.Id).Except(dto.Elements).ToList();
            foreach (var identifier in elementsToDelete)
            {
                var ormModelElement = poco.Elements.Single(x => x.Id == identifier);
                poco.Elements.Remove(ormModelElement);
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

            var objectTypesToDelete = poco.ObjectTypes.Select(x => x.Id).Except(dto.ObjectTypes).ToList();
            foreach (var identifier in objectTypesToDelete)
            {
                var objectType = poco.ObjectTypes.Single(x => x.Id == identifier);
                poco.ObjectTypes.Remove(objectType);
            }

            var setComparisonConstraintsToDelete = poco.SetComparisonConstraints.Select(x => x.Id).Except(dto.SetComparisonConstraints).ToList();
            foreach (var identifier in setComparisonConstraintsToDelete)
            {
                var setComparisonConstraint = poco.SetComparisonConstraints.Single(x => x.Id == identifier);
                poco.SetComparisonConstraints.Remove(setComparisonConstraint);
            }

            var setConstraintsToDelete = poco.SetConstraints.Select(x => x.Id).Except(dto.SetConstraints).ToList();
            foreach (var identifier in setConstraintsToDelete)
            {
                var setConstraint = poco.SetConstraints.Single(x => x.Id == identifier);
                poco.SetConstraints.Remove(setConstraint);
            }

            poco.Text = dto.Text;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ModelNote"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ModelNote"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ModelNote"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ModelNote poco, Kalliope.DTO.ModelNote dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            var elementsIndex = 0;
            foreach (var identifier in dto.Elements)
            {
                if (elementsIndex < poco.Elements.Count && poco.Elements[elementsIndex].Id == identifier)
                {
                    elementsIndex++;
                    continue;
                }

                var existingIndex = poco.Elements.FindIndex(elementsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var ormModelElement = poco.Elements[existingIndex];
                    poco.Elements.RemoveAt(existingIndex);
                    poco.Elements.Insert(elementsIndex, ormModelElement);
                    elementsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var ormModelElement = (OrmModelElement)lazyPoco.Value;
                    poco.Elements.Insert(elementsIndex, ormModelElement);
                    elementsIndex++;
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
