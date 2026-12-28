// -------------------------------------------------------------------------------------------------
// <copyright file="EntityTypeInstance.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a EntityTypeInstance
    /// </summary>
    [Container(typeName: "ObjectType", propertyName: "EntityTypeInstances")]
    public partial class EntityTypeInstance : ObjectTypeInstance
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityTypeInstance"/> class.
        /// </summary>
        public EntityTypeInstance()
        {
            this.RoleInstances = new List<string>();
            this.UnaryRoleInstances = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="EntityTypeRoleInstance"/> instances
        /// </summary>
        [Description("The role instances that identify this instance, one for each populated role of the preferred identifier")]
        [Property(name: "RoleInstances", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "EntityTypeRoleInstance", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> RoleInstances { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="TooFewEntityTypeRoleInstancesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "TooFewEntityTypeRoleInstancesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "TooFewEntityTypeRoleInstancesError", allowOverride: false, isOverride: false, isDerived: false)]
        public string TooFewEntityTypeRoleInstancesError { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="Role"/> instances
        /// </summary>
        [Description("The unary roles that are populated by this instance")]
        [Property(name: "UnaryRoleInstances", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> UnaryRoleInstances { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
