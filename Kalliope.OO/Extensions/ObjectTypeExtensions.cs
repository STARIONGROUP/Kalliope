// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectTypeExtensions.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.Extensions
{
    using System.Collections.Generic;
    using System.Linq;

    using Kalliope.Core;

    /// <summary>
    /// <see cref="ObjectTypeExtensions"/> extension methods
    /// </summary>
    public static class ObjectTypeExtensions
    {
        /// <summary>
        /// Returns a value indicating if an <see cref="ObjectType"/> represents an enumeration
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <param name="model">
        /// The <see cref="OrmModel"/> in which the datatypes are stored</param>
        /// <returns>
        /// Returns true if an ObjectType represents an enumeration
        /// </returns>
        public static bool IsEnum(this ObjectType objectType, OrmModel model)
        {
            if (objectType is ValueType valueType 
                && valueType.ValueConstraint?.ValueRanges.Count > 0 
                && !valueType.IsImplicitBooleanValue)
            {
                var dataTypeId = valueType.ConceptualDataType.Reference;
                var dataType = model.DataTypes.FirstOrDefault(dt => dt.Id == dataTypeId);

                return dataType is TextDataType;
            }

            return false;
        }

        /// <summary>
        /// Queries the direct supertypes that identify an <see cref="ObjectType"/>
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <param name="model">
        /// The <see cref="OrmModel"/> that contains the <see cref="SubtypeFact"/>s
        /// </param>
        /// <returns>
        /// The supertypes, which are none when the <see cref="ObjectType"/> has its own identifier
        /// </returns>
        public static List<ObjectType> QueryIdentifyingSuperTypes(this ObjectType objectType, OrmModel model)
        {
            var subtypeRoles = objectType.PlayedRoles.OfType<SubtypeMetaRole>().ToList();

            return subtypeRoles
                .SelectMany(role => model.FactTypes.OfType<SubtypeFact>().Where(x => x.ProvidesPreferredIdentifier && x.Roles.Contains(role)))
                .SelectMany(x => x.Roles.OfType<SupertypeMetaRole>())
                .Select(x => x.RolePlayer)
                .ToList();
        }

        /// <summary>
        /// Queries the <see cref="ObjectType"/> that has the identifier of an <see cref="ObjectType"/>, which can be an indirect supertype
        /// </summary>
        /// <param name="objectType">
        /// The <see cref="ObjectType"/>
        /// </param>
        /// <param name="model">
        /// The <see cref="OrmModel"/> that contains the <see cref="SubtypeFact"/>s
        /// </param>
        /// <returns>
        /// The <see cref="ObjectType"/> itself, or the supertype that identifies it
        /// </returns>
        public static ObjectType QueryIdentifyingType(this ObjectType objectType, OrmModel model)
        {
            var visitedObjectTypes = new HashSet<ObjectType>();

            while (visitedObjectTypes.Add(objectType))
            {
                objectType = objectType.QueryIdentifyingSuperTypes(model).FirstOrDefault() ?? objectType;
            }

            return objectType;
        }
    }
}
