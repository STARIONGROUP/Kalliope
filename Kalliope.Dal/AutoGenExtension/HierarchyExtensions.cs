// -------------------------------------------------------------------------------------------------
// <copyright file="HierarchyExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="Hierarchy"/> class
    /// </summary>
    public static class HierarchyExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="Hierarchy"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Hierarchy"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="Hierarchy"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Absorption.Hierarchy poco, Kalliope.DTO.Hierarchy dto)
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

            var absorbedFactTypesToDelete = poco.AbsorbedFactTypes.Select(x => x.Id).Except(dto.AbsorbedFactTypes).ToList();
            identifiersOfObjectsToDelete.AddRange(absorbedFactTypesToDelete);
            foreach (var identifier in absorbedFactTypesToDelete)
            {
                var absorbedFactType = poco.AbsorbedFactTypes.Single(x => x.Id == identifier);
                poco.AbsorbedFactTypes.Remove(absorbedFactType);
            }

            var absorbedObjectTypesToDelete = poco.AbsorbedObjectTypes.Select(x => x.Id).Except(dto.AbsorbedObjectTypes).ToList();
            identifiersOfObjectsToDelete.AddRange(absorbedObjectTypesToDelete);
            foreach (var identifier in absorbedObjectTypesToDelete)
            {
                var absorbedObjectType = poco.AbsorbedObjectTypes.Single(x => x.Id == identifier);
                poco.AbsorbedObjectTypes.Remove(absorbedObjectType);
            }

            var associatedModelErrorsToDelete = poco.AssociatedModelErrors.Select(x => x.Id).Except(dto.AssociatedModelErrors).ToList();
            foreach (var identifier in associatedModelErrorsToDelete)
            {
                var modelError = poco.AssociatedModelErrors.Single(x => x.Id == identifier);
                poco.AssociatedModelErrors.Remove(modelError);
            }

            poco.DataValueName = dto.DataValueName;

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

            poco.Name = dto.Name;

            poco.ReferenceTypeSuffix = dto.ReferenceTypeSuffix;

            poco.RootElementName = dto.RootElementName;

            poco.SchemaFileTag = dto.SchemaFileTag;

            poco.XmlNamespace = dto.XmlNamespace;

            poco.XmlPrefix = dto.XmlPrefix;

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="Hierarchy"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Hierarchy"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="Hierarchy"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Absorption.Hierarchy poco, Kalliope.DTO.Hierarchy dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            var absorbedFactTypesIndex = 0;
            foreach (var identifier in dto.AbsorbedFactTypes)
            {
                if (absorbedFactTypesIndex < poco.AbsorbedFactTypes.Count && poco.AbsorbedFactTypes[absorbedFactTypesIndex].Id == identifier)
                {
                    absorbedFactTypesIndex++;
                    continue;
                }

                var existingIndex = poco.AbsorbedFactTypes.FindIndex(absorbedFactTypesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var absorbedFactType = poco.AbsorbedFactTypes[existingIndex];
                    poco.AbsorbedFactTypes.RemoveAt(existingIndex);
                    poco.AbsorbedFactTypes.Insert(absorbedFactTypesIndex, absorbedFactType);
                    absorbedFactTypesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var absorbedFactType = (AbsorbedFactType)lazyPoco.Value;
                    poco.AbsorbedFactTypes.Insert(absorbedFactTypesIndex, absorbedFactType);
                    absorbedFactTypesIndex++;
                }
            }

            var absorbedObjectTypesIndex = 0;
            foreach (var identifier in dto.AbsorbedObjectTypes)
            {
                if (absorbedObjectTypesIndex < poco.AbsorbedObjectTypes.Count && poco.AbsorbedObjectTypes[absorbedObjectTypesIndex].Id == identifier)
                {
                    absorbedObjectTypesIndex++;
                    continue;
                }

                var existingIndex = poco.AbsorbedObjectTypes.FindIndex(absorbedObjectTypesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var absorbedObjectType = poco.AbsorbedObjectTypes[existingIndex];
                    poco.AbsorbedObjectTypes.RemoveAt(existingIndex);
                    poco.AbsorbedObjectTypes.Insert(absorbedObjectTypesIndex, absorbedObjectType);
                    absorbedObjectTypesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var absorbedObjectType = (AbsorbedObjectType)lazyPoco.Value;
                    poco.AbsorbedObjectTypes.Insert(absorbedObjectTypesIndex, absorbedObjectType);
                    absorbedObjectTypesIndex++;
                }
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
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
