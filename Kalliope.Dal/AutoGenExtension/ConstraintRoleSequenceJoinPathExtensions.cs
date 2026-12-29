// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleSequenceJoinPathExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="ConstraintRoleSequenceJoinPath"/> class
    /// </summary>
    public static class ConstraintRoleSequenceJoinPathExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="ConstraintRoleSequenceJoinPath"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ConstraintRoleSequenceJoinPath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ConstraintRoleSequenceJoinPath"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.ConstraintRoleSequenceJoinPath poco, Kalliope.DTO.ConstraintRoleSequenceJoinPath dto)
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

            poco.IsAutomatic = dto.IsAutomatic;

            var joinPathProjectionsToDelete = poco.JoinPathProjections.Select(x => x.Id).Except(dto.JoinPathProjections).ToList();
            identifiersOfObjectsToDelete.AddRange(joinPathProjectionsToDelete);
            foreach (var identifier in joinPathProjectionsToDelete)
            {
                var constraintRoleSequenceJoinPathProjection = poco.JoinPathProjections.Single(x => x.Id == identifier);
                poco.JoinPathProjections.Remove(constraintRoleSequenceJoinPathProjection);
            }

            var leadRolePathsToDelete = poco.LeadRolePaths.Select(x => x.Id).Except(dto.LeadRolePaths).ToList();
            foreach (var identifier in leadRolePathsToDelete)
            {
                var leadRolePath = poco.LeadRolePaths.Single(x => x.Id == identifier);
                poco.LeadRolePaths.Remove(leadRolePath);
            }

            var ownedLeadRolePathsToDelete = poco.OwnedLeadRolePaths.Select(x => x.Id).Except(dto.OwnedLeadRolePaths).ToList();
            identifiersOfObjectsToDelete.AddRange(ownedLeadRolePathsToDelete);
            foreach (var identifier in ownedLeadRolePathsToDelete)
            {
                var leadRolePath = poco.OwnedLeadRolePaths.Single(x => x.Id == identifier);
                poco.OwnedLeadRolePaths.Remove(leadRolePath);
            }

            var ownedSubqueriesToDelete = poco.OwnedSubqueries.Select(x => x.Id).Except(dto.OwnedSubqueries).ToList();
            identifiersOfObjectsToDelete.AddRange(ownedSubqueriesToDelete);
            foreach (var identifier in ownedSubqueriesToDelete)
            {
                var subquery = poco.OwnedSubqueries.Single(x => x.Id == identifier);
                poco.OwnedSubqueries.Remove(subquery);
            }

            if (poco.ProjectionRequiredError != null && poco.ProjectionRequiredError.Id != dto.ProjectionRequiredError)
            {
                identifiersOfObjectsToDelete.Add(poco.ProjectionRequiredError.Id);
                poco.ProjectionRequiredError = null;
            }

            var sharedLeadRolePathsToDelete = poco.SharedLeadRolePaths.Select(x => x.Id).Except(dto.SharedLeadRolePaths).ToList();
            foreach (var identifier in sharedLeadRolePathsToDelete)
            {
                var leadRolePath = poco.SharedLeadRolePaths.Single(x => x.Id == identifier);
                poco.SharedLeadRolePaths.Remove(leadRolePath);
            }

            var sharedSubqueriesToDelete = poco.SharedSubqueries.Select(x => x.Id).Except(dto.SharedSubqueries).ToList();
            foreach (var identifier in sharedSubqueriesToDelete)
            {
                var subquery = poco.SharedSubqueries.Single(x => x.Id == identifier);
                poco.SharedSubqueries.Remove(subquery);
            }

            if (poco.SingleLeadRolePath != null && poco.SingleLeadRolePath.Id != dto.SingleLeadRolePath)
            {
                poco.SingleLeadRolePath = null;
            }

            if (poco.SingleOwnedLeadRolePath != null && poco.SingleOwnedLeadRolePath.Id != dto.SingleOwnedLeadRolePath)
            {
                poco.SingleOwnedLeadRolePath = null;
            }

            var subqueriesToDelete = poco.Subqueries.Select(x => x.Id).Except(dto.Subqueries).ToList();
            foreach (var identifier in subqueriesToDelete)
            {
                var subquery = poco.Subqueries.Single(x => x.Id == identifier);
                poco.Subqueries.Remove(subquery);
            }

            return identifiersOfObjectsToDelete;
        }

        /// <summary>
        /// Updates the Reference properties of the <see cref="ConstraintRoleSequenceJoinPath"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="ConstraintRoleSequenceJoinPath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="ConstraintRoleSequenceJoinPath"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.ConstraintRoleSequenceJoinPath poco, Kalliope.DTO.ConstraintRoleSequenceJoinPath dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            var joinPathProjectionsIndex = 0;
            foreach (var identifier in dto.JoinPathProjections)
            {
                if (joinPathProjectionsIndex < poco.JoinPathProjections.Count && poco.JoinPathProjections[joinPathProjectionsIndex].Id == identifier)
                {
                    joinPathProjectionsIndex++;
                    continue;
                }

                var existingIndex = poco.JoinPathProjections.FindIndex(joinPathProjectionsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var constraintRoleSequenceJoinPathProjection = poco.JoinPathProjections[existingIndex];
                    poco.JoinPathProjections.RemoveAt(existingIndex);
                    poco.JoinPathProjections.Insert(joinPathProjectionsIndex, constraintRoleSequenceJoinPathProjection);
                    joinPathProjectionsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var constraintRoleSequenceJoinPathProjection = (ConstraintRoleSequenceJoinPathProjection)lazyPoco.Value;
                    poco.JoinPathProjections.Insert(joinPathProjectionsIndex, constraintRoleSequenceJoinPathProjection);
                    joinPathProjectionsIndex++;
                }
            }

            var leadRolePathsIndex = 0;
            foreach (var identifier in dto.LeadRolePaths)
            {
                if (leadRolePathsIndex < poco.LeadRolePaths.Count && poco.LeadRolePaths[leadRolePathsIndex].Id == identifier)
                {
                    leadRolePathsIndex++;
                    continue;
                }

                var existingIndex = poco.LeadRolePaths.FindIndex(leadRolePathsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var leadRolePath = poco.LeadRolePaths[existingIndex];
                    poco.LeadRolePaths.RemoveAt(existingIndex);
                    poco.LeadRolePaths.Insert(leadRolePathsIndex, leadRolePath);
                    leadRolePathsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var leadRolePath = (LeadRolePath)lazyPoco.Value;
                    poco.LeadRolePaths.Insert(leadRolePathsIndex, leadRolePath);
                    leadRolePathsIndex++;
                }
            }

            var ownedLeadRolePathsIndex = 0;
            foreach (var identifier in dto.OwnedLeadRolePaths)
            {
                if (ownedLeadRolePathsIndex < poco.OwnedLeadRolePaths.Count && poco.OwnedLeadRolePaths[ownedLeadRolePathsIndex].Id == identifier)
                {
                    ownedLeadRolePathsIndex++;
                    continue;
                }

                var existingIndex = poco.OwnedLeadRolePaths.FindIndex(ownedLeadRolePathsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var leadRolePath = poco.OwnedLeadRolePaths[existingIndex];
                    poco.OwnedLeadRolePaths.RemoveAt(existingIndex);
                    poco.OwnedLeadRolePaths.Insert(ownedLeadRolePathsIndex, leadRolePath);
                    ownedLeadRolePathsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var leadRolePath = (LeadRolePath)lazyPoco.Value;
                    poco.OwnedLeadRolePaths.Insert(ownedLeadRolePathsIndex, leadRolePath);
                    ownedLeadRolePathsIndex++;
                }
            }

            var ownedSubqueriesIndex = 0;
            foreach (var identifier in dto.OwnedSubqueries)
            {
                if (ownedSubqueriesIndex < poco.OwnedSubqueries.Count && poco.OwnedSubqueries[ownedSubqueriesIndex].Id == identifier)
                {
                    ownedSubqueriesIndex++;
                    continue;
                }

                var existingIndex = poco.OwnedSubqueries.FindIndex(ownedSubqueriesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var subquery = poco.OwnedSubqueries[existingIndex];
                    poco.OwnedSubqueries.RemoveAt(existingIndex);
                    poco.OwnedSubqueries.Insert(ownedSubqueriesIndex, subquery);
                    ownedSubqueriesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var subquery = (Subquery)lazyPoco.Value;
                    poco.OwnedSubqueries.Insert(ownedSubqueriesIndex, subquery);
                    ownedSubqueriesIndex++;
                }
            }

            if (poco.ProjectionRequiredError == null && !string.IsNullOrEmpty(dto.ProjectionRequiredError) && cache.TryGetValue(dto.ProjectionRequiredError, out lazyPoco))
            {
                poco.ProjectionRequiredError = (ConstraintRoleSequenceJoinPathRequiresProjectionError)lazyPoco.Value;
            }

            var sharedLeadRolePathsIndex = 0;
            foreach (var identifier in dto.SharedLeadRolePaths)
            {
                if (sharedLeadRolePathsIndex < poco.SharedLeadRolePaths.Count && poco.SharedLeadRolePaths[sharedLeadRolePathsIndex].Id == identifier)
                {
                    sharedLeadRolePathsIndex++;
                    continue;
                }

                var existingIndex = poco.SharedLeadRolePaths.FindIndex(sharedLeadRolePathsIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var leadRolePath = poco.SharedLeadRolePaths[existingIndex];
                    poco.SharedLeadRolePaths.RemoveAt(existingIndex);
                    poco.SharedLeadRolePaths.Insert(sharedLeadRolePathsIndex, leadRolePath);
                    sharedLeadRolePathsIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var leadRolePath = (LeadRolePath)lazyPoco.Value;
                    poco.SharedLeadRolePaths.Insert(sharedLeadRolePathsIndex, leadRolePath);
                    sharedLeadRolePathsIndex++;
                }
            }

            var sharedSubqueriesIndex = 0;
            foreach (var identifier in dto.SharedSubqueries)
            {
                if (sharedSubqueriesIndex < poco.SharedSubqueries.Count && poco.SharedSubqueries[sharedSubqueriesIndex].Id == identifier)
                {
                    sharedSubqueriesIndex++;
                    continue;
                }

                var existingIndex = poco.SharedSubqueries.FindIndex(sharedSubqueriesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var subquery = poco.SharedSubqueries[existingIndex];
                    poco.SharedSubqueries.RemoveAt(existingIndex);
                    poco.SharedSubqueries.Insert(sharedSubqueriesIndex, subquery);
                    sharedSubqueriesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var subquery = (Subquery)lazyPoco.Value;
                    poco.SharedSubqueries.Insert(sharedSubqueriesIndex, subquery);
                    sharedSubqueriesIndex++;
                }
            }

            if (poco.SingleLeadRolePath == null && !string.IsNullOrEmpty(dto.SingleLeadRolePath) && cache.TryGetValue(dto.SingleLeadRolePath, out lazyPoco))
            {
                poco.SingleLeadRolePath = (LeadRolePath)lazyPoco.Value;
            }

            if (poco.SingleOwnedLeadRolePath == null && !string.IsNullOrEmpty(dto.SingleOwnedLeadRolePath) && cache.TryGetValue(dto.SingleOwnedLeadRolePath, out lazyPoco))
            {
                poco.SingleOwnedLeadRolePath = (LeadRolePath)lazyPoco.Value;
            }

            var subqueriesIndex = 0;
            foreach (var identifier in dto.Subqueries)
            {
                if (subqueriesIndex < poco.Subqueries.Count && poco.Subqueries[subqueriesIndex].Id == identifier)
                {
                    subqueriesIndex++;
                    continue;
                }

                var existingIndex = poco.Subqueries.FindIndex(subqueriesIndex, x => x.Id == identifier);
                if (existingIndex >= 0)
                {
                    var subquery = poco.Subqueries[existingIndex];
                    poco.Subqueries.RemoveAt(existingIndex);
                    poco.Subqueries.Insert(subqueriesIndex, subquery);
                    subqueriesIndex++;
                }
                else if (cache.TryGetValue(identifier, out lazyPoco))
                {
                    var subquery = (Subquery)lazyPoco.Value;
                    poco.Subqueries.Insert(subqueriesIndex, subquery);
                    subqueriesIndex++;
                }
            }
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
