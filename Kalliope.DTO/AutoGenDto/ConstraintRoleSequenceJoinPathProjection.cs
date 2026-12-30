// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleSequenceJoinPathProjection.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a ConstraintRoleSequenceJoinPathProjection
    /// </summary>
    /// <remarks>
    /// The projections of a role path in a join path onto the constrained roles
    /// </remarks>
    [Container(typeName: "ConstraintRoleSequenceJoinPath", propertyName: "JoinPathProjections")]
    public partial class ConstraintRoleSequenceJoinPathProjection : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleSequenceJoinPathProjection"/> class.
        /// </summary>
        public ConstraintRoleSequenceJoinPathProjection()
        {
            this.ConstraintRoleProjections = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="ConstraintRoleProjection"/> instances
        /// </summary>
        [Description("The projections onto the constrained roles")]
        [Property(name: "ConstraintRoleProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ConstraintRoleProjection", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> ConstraintRoleProjections { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PartialConstraintRoleSequenceJoinPathProjectionError"/>
        /// </summary>
        [Description("The error that there is no projection onto some of the constrained roles")]
        [Property(name: "PartialProjectionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PartialConstraintRoleSequenceJoinPathProjectionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string PartialProjectionError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that is projected")]
        [Property(name: "RolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string RolePath { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
