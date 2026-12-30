// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeDerivationPathExtensions.cs" company="Starion Group S.A.">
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
    /// A static class that provides extension methods for the <see cref="FactTypeDerivationPath"/> class
    /// </summary>
    public static class FactTypeDerivationPathExtensions
    {
        /// <summary>
        /// Updates the value properties of the <see cref="FactTypeDerivationPath"/> by setting the value equal to that of the dto
        /// Removes deleted objects from the reference properties and returns the unique identifiers
        /// of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeDerivationPath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="FactTypeDerivationPath"/> with
        /// </param>
        /// <returns>
        /// The unique identifiers of the objects that have been removed from <see cref="AggregationKind.Composite"/> properties
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="dto"/> is null
        /// </exception>
        public static IEnumerable<string> UpdateValueAndRemoveDeletedReferenceProperties(this Kalliope.Core.FactTypeDerivationPath poco, Kalliope.DTO.FactTypeDerivationPath dto)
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

            poco.DerivationCompleteness = dto.DerivationCompleteness;

            var derivationProjectionsToDelete = poco.DerivationProjections.Select(x => x.Id).Except(dto.DerivationProjections).ToList();
            identifiersOfObjectsToDelete.AddRange(derivationProjectionsToDelete);
            foreach (var identifier in derivationProjectionsToDelete)
            {
                var roleSetDerivationProjection = poco.DerivationProjections.Single(x => x.Id == identifier);
                poco.DerivationProjections.Remove(roleSetDerivationProjection);
            }

            poco.DerivationStorage = dto.DerivationStorage;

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

            poco.ExternalDerivation = dto.ExternalDerivation;

            if (poco.InformalRule != null && poco.InformalRule.Id != dto.InformalRule)
            {
                identifiersOfObjectsToDelete.Add(poco.InformalRule.Id);
                poco.InformalRule = null;
            }

            var leadRolePathsToDelete = poco.LeadRolePaths.Select(x => x.Id).Except(dto.LeadRolePaths).ToList();
            foreach (var identifier in leadRolePathsToDelete)
            {
                var leadRolePath = poco.LeadRolePaths.Single(x => x.Id == identifier);
                poco.LeadRolePaths.Remove(leadRolePath);
            }

            poco.Name = dto.Name;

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

            poco.SetProjection = dto.SetProjection;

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
        /// Updates the Reference properties of the <see cref="FactTypeDerivationPath"/> using the data (identifiers) encapsulated in the DTO
        /// and the provided cache to find the referenced object.
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeDerivationPath"/> that is to be updated
        /// </param>
        /// <param name="dto">
        /// The DTO that is used to update the <see cref="FactTypeDerivationPath"/> with
        /// </param>
        /// <param name="cache">
        /// The <see cref="ConcurrentDictionary{String, Lazy{Kalliope.Core.ModelThing}}"/> that contains the
        /// <see cref="ModelThing"/>s that are know and cached.
        /// </param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void UpdateReferenceProperties(this Kalliope.Core.FactTypeDerivationPath poco, Kalliope.DTO.FactTypeDerivationPath dto, ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> cache)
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

            poco.DerivationProjections.UpdateReferences(dto.DerivationProjections, cache);

            poco.ExtensionModelErrors.UpdateReferences(dto.ExtensionModelErrors, cache);

            poco.Extensions.UpdateReferences(dto.Extensions, cache);

            if (poco.InformalRule == null && !string.IsNullOrEmpty(dto.InformalRule) && cache.TryGetValue(dto.InformalRule, out var lazyInformalRule))
            {
                poco.InformalRule = (InformalDerivationRule)lazyInformalRule.Value;
            }

            poco.LeadRolePaths.UpdateReferences(dto.LeadRolePaths, cache);

            poco.OwnedLeadRolePaths.UpdateReferences(dto.OwnedLeadRolePaths, cache);

            poco.OwnedSubqueries.UpdateReferences(dto.OwnedSubqueries, cache);

            if (poco.ProjectionRequiredError == null && !string.IsNullOrEmpty(dto.ProjectionRequiredError) && cache.TryGetValue(dto.ProjectionRequiredError, out var lazyProjectionRequiredError))
            {
                poco.ProjectionRequiredError = (RoleProjectedDerivationRequiresProjectionError)lazyProjectionRequiredError.Value;
            }

            poco.SharedLeadRolePaths.UpdateReferences(dto.SharedLeadRolePaths, cache);

            poco.SharedSubqueries.UpdateReferences(dto.SharedSubqueries, cache);

            if (poco.SingleLeadRolePath == null && !string.IsNullOrEmpty(dto.SingleLeadRolePath) && cache.TryGetValue(dto.SingleLeadRolePath, out var lazySingleLeadRolePath))
            {
                poco.SingleLeadRolePath = (LeadRolePath)lazySingleLeadRolePath.Value;
            }

            if (poco.SingleOwnedLeadRolePath == null && !string.IsNullOrEmpty(dto.SingleOwnedLeadRolePath) && cache.TryGetValue(dto.SingleOwnedLeadRolePath, out var lazySingleOwnedLeadRolePath))
            {
                poco.SingleOwnedLeadRolePath = (LeadRolePath)lazySingleOwnedLeadRolePath.Value;
            }

            poco.Subqueries.UpdateReferences(dto.Subqueries, cache);
        }

        /// <summary>
        /// Queries the objects that are contained by the <see cref="FactTypeDerivationPath"/>, which are the values of its
        /// <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeDerivationPath"/> that is the container
        /// </param>
        /// <returns>
        /// The contained objects
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> is null
        /// </exception>
        public static IEnumerable<Kalliope.Core.ModelThing> QueryContainedModelThings(this Kalliope.Core.FactTypeDerivationPath poco)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            var modelThings = new List<Kalliope.Core.ModelThing>();

            modelThings.AddRange(poco.DerivationProjections);

            modelThings.AddRange(poco.Extensions);

            if (poco.InformalRule != null)
            {
                modelThings.Add(poco.InformalRule);
            }

            modelThings.AddRange(poco.OwnedLeadRolePaths);

            modelThings.AddRange(poco.OwnedSubqueries);

            if (poco.ProjectionRequiredError != null)
            {
                modelThings.Add(poco.ProjectionRequiredError);
            }

            return modelThings;
        }

        /// <summary>
        /// Removes objects from the <see cref="AggregationKind.Composite"/> properties of the <see cref="FactTypeDerivationPath"/>, because they
        /// have been moved to another container. A <see cref="Kalliope.Core.ModelError"/> is not removed, as it is contained by every object that has the error
        /// </summary>
        /// <param name="poco">
        /// The <see cref="FactTypeDerivationPath"/> that is the previous container
        /// </param>
        /// <param name="identifiers">
        /// The unique identifiers of the objects that have been moved
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the <paramref name="poco"/> or <paramref name="identifiers"/> is null
        /// </exception>
        public static void RemoveContainedModelThings(this Kalliope.Core.FactTypeDerivationPath poco, HashSet<string> identifiers)
        {
            if (poco == null)
            {
                throw new ArgumentNullException(nameof(poco), $"the {nameof(poco)} may not be null");
            }

            if (identifiers == null)
            {
                throw new ArgumentNullException(nameof(identifiers), $"the {nameof(identifiers)} may not be null");
            }

            poco.DerivationProjections.RemoveAll(x => identifiers.Contains(x.Id));

            poco.Extensions.RemoveAll(x => identifiers.Contains(x.Id));

            if (poco.InformalRule != null && identifiers.Contains(poco.InformalRule.Id))
            {
                poco.InformalRule = null;
            }

            poco.OwnedLeadRolePaths.RemoveAll(x => identifiers.Contains(x.Id));

            poco.OwnedSubqueries.RemoveAll(x => identifiers.Contains(x.Id));
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
