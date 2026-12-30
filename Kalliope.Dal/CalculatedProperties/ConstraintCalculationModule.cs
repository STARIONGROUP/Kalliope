// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintCalculationModule.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal.CalculatedProperties
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;

    /// <summary>
    /// The purpose of the <see cref="ConstraintCalculationModule"/> is to calculate the <see cref="FactType"/>s to which the constraints
    /// apply, and the text of the <see cref="ValueConstraint"/>s and the <see cref="CardinalityConstraint"/>s
    /// </summary>
    public class ConstraintCalculationModule : ICalculationModule
    {
        /// <summary>
        /// The separator between the ranges in the text of a constraint. NORMA uses the list separator of the current culture, which
        /// would give the same model another text on another computer
        /// </summary>
        private const string RangeSeparator = ", ";

        /// <summary>
        /// The character with which NORMA encloses the values of a <see cref="TextDataType"/>
        /// </summary>
        private const string TextDelimiter = "'";

        /// <summary>
        /// Calculates the fact types and the text of the constraints
        /// </summary>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        public void CalculateProperties(ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var modelThings = cache.Values.Select(x => x.Value).ToList();
            var factTypes = QueryFactTypes(modelThings);

            foreach (var setConstraint in modelThings.OfType<SetConstraint>())
            {
                UpdateFactTypes(setConstraint.FactTypes, setConstraint.Roles, factTypes);
            }

            foreach (var setComparisonConstraint in modelThings.OfType<SetComparisonConstraint>())
            {
                UpdateFactTypes(setComparisonConstraint.FactTypes, setComparisonConstraint.RoleSequences.SelectMany(x => x.Roles), factTypes);
            }

            foreach (var cardinalityConstraint in modelThings.OfType<CardinalityConstraint>())
            {
                cardinalityConstraint.Text = string.Join(RangeSeparator, cardinalityConstraint.Ranges.Select(QueryText));
            }

            var textConstraints = QueryTextConstraints(modelThings, cache, factTypes);

            foreach (var valueConstraint in modelThings.OfType<ValueConstraint>())
            {
                var isText = textConstraints.Contains(valueConstraint);

                valueConstraint.Text = valueConstraint.ValueRanges.Count == 0
                    ? string.Empty
                    : $"{{{string.Join(RangeSeparator, valueConstraint.ValueRanges.Select(x => QueryText(x, isText)))}}}";
            }
        }

        /// <summary>
        /// Queries the <see cref="FactType"/> of every <see cref="Role"/>
        /// </summary>
        /// <param name="modelThings">
        /// All objects in the cache
        /// </param>
        /// <returns>
        /// The <see cref="FactType"/> that contains the <see cref="Role"/>, by <see cref="Role"/>
        /// </returns>
        private static Dictionary<Role, FactType> QueryFactTypes(IEnumerable<ModelThing> modelThings)
        {
            var factTypes = new Dictionary<Role, FactType>();

            foreach (var factType in modelThings.OfType<FactType>())
            {
                foreach (var role in factType.Roles.OfType<Role>())
                {
                    factTypes[role] = factType;
                }
            }

            return factTypes;
        }

        /// <summary>
        /// Updates the <see cref="FactType"/>s of a constraint, in the order of the constrained roles
        /// </summary>
        /// <param name="constrainedFactTypes">
        /// The list of the constraint that is to be updated
        /// </param>
        /// <param name="roles">
        /// The roles of the constraint
        /// </param>
        /// <param name="factTypes">
        /// The <see cref="FactType"/> of every <see cref="Role"/>
        /// </param>
        private static void UpdateFactTypes(List<FactType> constrainedFactTypes, IEnumerable<RoleBase> roles, Dictionary<Role, FactType> factTypes)
        {
            constrainedFactTypes.Clear();
            constrainedFactTypes.AddRange(roles.Select(x => QueryFactType(QueryRole(x), factTypes)).Where(x => x != null).Distinct());
        }

        /// <summary>
        /// Queries the <see cref="Role"/> to which a <see cref="RoleBase"/> refers
        /// </summary>
        /// <param name="roleBase">
        /// The <see cref="Role"/>, or the <see cref="RoleProxy"/> that refers to it
        /// </param>
        /// <returns>
        /// The <see cref="Role"/>, or null when the <see cref="RoleProxy"/> does not refer to a role
        /// </returns>
        private static Role QueryRole(RoleBase roleBase)
        {
            return roleBase is RoleProxy roleProxy ? roleProxy.TargetRole : roleBase as Role;
        }

        /// <summary>
        /// Queries the <see cref="FactType"/> of a <see cref="Role"/>
        /// </summary>
        /// <param name="role">
        /// The <see cref="Role"/>, which may be null
        /// </param>
        /// <param name="factTypes">
        /// The <see cref="FactType"/> of every <see cref="Role"/>
        /// </param>
        /// <returns>
        /// The <see cref="FactType"/>, or null when it is not known
        /// </returns>
        private static FactType QueryFactType(Role role, Dictionary<Role, FactType> factTypes)
        {
            return role != null && factTypes.TryGetValue(role, out var factType) ? factType : null;
        }

        /// <summary>
        /// Queries the text of a <see cref="CardinalityRange"/>
        /// </summary>
        /// <param name="range">
        /// The <see cref="CardinalityRange"/>
        /// </param>
        /// <returns>
        /// The text, such as "2", "..5", "2..5" or "2.."
        /// </returns>
        private static string QueryText(CardinalityRange range)
        {
            var lowerBound = range.LowerBound.ToString(CultureInfo.InvariantCulture);
            var upperBound = range.UpperBound.ToString(CultureInfo.InvariantCulture);

            if (range.LowerBound == range.UpperBound)
            {
                return lowerBound;
            }

            if (range.UpperBound == -1)
            {
                return $"{lowerBound}..";
            }

            return range.LowerBound == 0 ? $"..{upperBound}" : $"{lowerBound}..{upperBound}";
        }

        /// <summary>
        /// Queries the text of a <see cref="ValueRange"/>
        /// </summary>
        /// <param name="range">
        /// The <see cref="ValueRange"/>
        /// </param>
        /// <param name="isText">
        /// A value indicating whether the values are those of a <see cref="TextDataType"/>
        /// </param>
        /// <returns>
        /// The text, such as "30" or "[10..20)"
        /// </returns>
        private static string QueryText(ValueRange range, bool isText)
        {
            var minValue = QueryValue(range.MinValue, range.InvariantMinValue);
            var maxValue = QueryValue(range.MaxValue, range.InvariantMaxValue);

            if (minValue == maxValue)
            {
                return isText ? Quote(minValue) : minValue;
            }

            if (isText)
            {
                // an empty value is a bound that is not specified
                minValue = minValue.Length == 0 ? minValue : Quote(minValue);
                maxValue = maxValue.Length == 0 ? maxValue : Quote(maxValue);
            }

            return $"{QueryDelimiter(range.MinInclusion, "[", "(")}{minValue}..{maxValue}{QueryDelimiter(range.MaxInclusion, "]", ")")}";
        }

        /// <summary>
        /// Queries the value that is shown for a bound of a <see cref="ValueRange"/>
        /// </summary>
        /// <param name="value">
        /// The value in the format of the culture of the modeller
        /// </param>
        /// <param name="invariantValue">
        /// The value in a format that does not depend on a culture, which is only available for some data types
        /// </param>
        /// <returns>
        /// The invariant value when it is available, otherwise the value
        /// </returns>
        private static string QueryValue(string value, string invariantValue)
        {
            return string.IsNullOrEmpty(invariantValue) ? value ?? string.Empty : invariantValue;
        }

        /// <summary>
        /// Encloses a text value in quotes
        /// </summary>
        /// <param name="value">
        /// The value
        /// </param>
        /// <returns>
        /// The value in quotes, in which a quote is doubled
        /// </returns>
        private static string Quote(string value)
        {
            return $"{TextDelimiter}{value.Replace(TextDelimiter, TextDelimiter + TextDelimiter)}{TextDelimiter}";
        }

        /// <summary>
        /// Queries the delimiter of a bound of a <see cref="ValueRange"/>
        /// </summary>
        /// <param name="inclusion">
        /// The value that specifies whether the bound is included
        /// </param>
        /// <param name="closed">
        /// The delimiter of a bound that is included
        /// </param>
        /// <param name="open">
        /// The delimiter of a bound that is not included
        /// </param>
        /// <returns>
        /// The delimiter, which is empty when it is not specified whether the bound is included
        /// </returns>
        private static string QueryDelimiter(RangeInclusion inclusion, string closed, string open)
        {
            switch (inclusion)
            {
                case RangeInclusion.Closed:
                    return closed;
                case RangeInclusion.Open:
                    return open;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Queries the <see cref="ValueConstraint"/>s that constrain values of a <see cref="TextDataType"/>
        /// </summary>
        /// <param name="modelThings">
        /// All objects in the cache
        /// </param>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        /// <param name="factTypes">
        /// The <see cref="FactType"/> of every <see cref="Role"/>
        /// </param>
        /// <returns>
        /// The <see cref="ValueConstraint"/>s
        /// </returns>
        private static HashSet<ValueConstraint> QueryTextConstraints(List<ModelThing> modelThings, ConcurrentDictionary<string, Lazy<ModelThing>> cache, Dictionary<Role, FactType> factTypes)
        {
            var objectTypes = new Dictionary<ValueConstraint, ObjectType>();

            void Add(ValueConstraint valueConstraint, Func<ObjectType> queryObjectType)
            {
                if (valueConstraint != null)
                {
                    objectTypes[valueConstraint] = queryObjectType();
                }
            }

            foreach (var modelThing in modelThings)
            {
                switch (modelThing)
                {
                    case ObjectType objectType:
                        Add(objectType.ValueConstraint, () => objectType);
                        break;
                    case Role role:
                        Add(role.ValueConstraint, () => QueryValueType(role.RolePlayer, role, factTypes));
                        break;
                    case PathedRole pathedRole:
                        Add(pathedRole.ValueConstraint, () => QueryValueType(pathedRole.Role?.RolePlayer, pathedRole.Role, factTypes));
                        break;
                    case RolePathObjectTypeRoot pathRoot:
                        Add(pathRoot.ValueConstraint, () => QueryValueType(pathRoot.RootObjectType, null, factTypes));
                        break;
                }
            }

            return new HashSet<ValueConstraint>(objectTypes.Where(x => HasTextDataType(x.Value, cache)).Select(x => x.Key));
        }

        /// <summary>
        /// Queries the value type that provides the values of an <see cref="ObjectType"/>: the type itself, or the value type that
        /// identifies it
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>, which may be null
        /// </param>
        /// <param name="role">
        /// The <see cref="Role"/> that is played by the <see cref="ObjectType"/>, or null
        /// </param>
        /// <param name="factTypes">
        /// The <see cref="FactType"/> of every <see cref="Role"/>
        /// </param>
        /// <returns>
        /// The value type, or null when the <see cref="ObjectType"/> is not identified by a single value
        /// </returns>
        private static ObjectType QueryValueType(ObjectType objectType, Role role, Dictionary<Role, FactType> factTypes)
        {
            var visitedObjectTypes = new HashSet<ObjectType>();

            while (objectType != null && !objectType.IsValueType && visitedObjectTypes.Add(objectType))
            {
                var identifier = QueryPreferredIdentifier(objectType, factTypes, new HashSet<ObjectType>());
                var identifierRole = identifier?.Roles.Count == 1 ? QueryRole(identifier.Roles[0]) : null;

                // the role that identifies the object type has no values of its own
                if (identifierRole == null || (role != null && QueryFactType(identifierRole, factTypes) == QueryFactType(role, factTypes)))
                {
                    return null;
                }

                role = identifierRole;
                objectType = identifierRole.RolePlayer;
            }

            return objectType != null && objectType.IsValueType ? objectType : null;
        }

        /// <summary>
        /// Queries the preferred identifier of an <see cref="ObjectType"/>, which a subtype can inherit from a supertype
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <param name="factTypes">
        /// The <see cref="FactType"/> of every <see cref="Role"/>
        /// </param>
        /// <param name="visitedObjectTypes">
        /// The <see cref="ObjectType"/>s that have been visited, to end a cycle of subtypes
        /// </param>
        /// <returns>
        /// The preferred identifier, or null when there is none
        /// </returns>
        private static UniquenessConstraint QueryPreferredIdentifier(ObjectType objectType, Dictionary<Role, FactType> factTypes, HashSet<ObjectType> visitedObjectTypes)
        {
            if (objectType == null || !visitedObjectTypes.Add(objectType))
            {
                return null;
            }

            var preferredIdentifier = (objectType as EntityType)?.PreferredIdentifier ?? (objectType as ObjectifiedType)?.PreferredIdentifier;

            if (preferredIdentifier != null)
            {
                return preferredIdentifier;
            }

            return objectType.PlayedRoles
                .OfType<SubtypeMetaRole>()
                .Select(x => QueryFactType(x, factTypes))
                .OfType<SubtypeFact>()
                .Where(ProvidesPreferredIdentifier)
                .SelectMany(x => x.Roles.OfType<SupertypeMetaRole>())
                .Select(x => QueryPreferredIdentifier(x.RolePlayer, factTypes, visitedObjectTypes))
                .FirstOrDefault(x => x != null);
        }

        /// <summary>
        /// Queries whether the supertype of a <see cref="SubtypeFact"/> provides the preferred identifier of the subtype
        /// </summary>
        /// <param name="subtypeFact">
        /// The <see cref="SubtypeFact"/>
        /// </param>
        /// <returns>
        /// true when the supertype provides the preferred identifier
        /// </returns>
        private static bool ProvidesPreferredIdentifier(SubtypeFact subtypeFact)
        {
#pragma warning disable CS0618 // files of older versions of NORMA only have a deprecated property
            return subtypeFact.ProvidesPreferredIdentifier || subtypeFact.PreferredIdentificationPath || subtypeFact.IsPrimary;
#pragma warning restore CS0618
        }

        /// <summary>
        /// Queries whether an <see cref="ObjectType"/> has a <see cref="TextDataType"/>
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>, which may be null
        /// </param>
        /// <param name="cache">
        /// The cache that contains all <see cref="ModelThing"/>s
        /// </param>
        /// <returns>
        /// true when the values are text
        /// </returns>
        private static bool HasTextDataType(ObjectType objectType, ConcurrentDictionary<string, Lazy<ModelThing>> cache)
        {
            var reference = objectType?.ConceptualDataType?.Reference;

            return !string.IsNullOrEmpty(reference) && cache.TryGetValue(reference, out var dataType) && dataType.Value is TextDataType;
        }
    }
}
