// -------------------------------------------------------------------------------------------------
// <copyright file="RoleInstance.cs" company="Starion Group S.A.">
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

namespace Kalliope.DTO
{
    using System;
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// A Data Transfer Object that represents a RoleInstance
    /// </summary>
    /// <remarks>
    /// The use of an instance of an object type by a role, in an instance of an entity type or a fact type
    /// </remarks>
    [Container(typeName: "Role", propertyName: "RoleInstances")]
    public abstract partial class RoleInstance : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleInstance"/> class.
        /// </summary>
        protected RoleInstance()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="ObjectTypeInstance"/>
        /// </summary>
        [Description("The instance of the role player that is used by the role")]
        [Property(name: "ObjectTypeInstance", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectTypeInstance", allowOverride: false, isOverride: false, isDerived: false)]
        public string ObjectTypeInstance { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PopulationUniquenessError"/>
        /// </summary>
        [Description("The error that the role instances with the same value violate a uniqueness constraint")]
        [Property(name: "PopulationUniquenessError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PopulationUniquenessError", allowOverride: false, isOverride: false, isDerived: false)]
        public string PopulationUniquenessError { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
