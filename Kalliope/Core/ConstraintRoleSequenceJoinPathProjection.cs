// -------------------------------------------------------------------------------------------------
// <copyright file="RoleValueConstraint.cs" company="Starion Group S.A.">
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

namespace Kalliope.Core
{
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// The projections of a role path in a join path onto the constrained roles
    /// </summary>
    [Description("The projections of a role path in a join path onto the constrained roles")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "ConstraintRoleSequenceJoinPath", propertyName: "JoinPathProjections")]
    public class ConstraintRoleSequenceJoinPathProjection : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleSequenceJoinPathProjection"/> class
        /// </summary>
        public ConstraintRoleSequenceJoinPathProjection()
        {
            this.ConstraintRoleProjections = new List<ConstraintRoleProjection>();
        }

        /// <summary>
        /// Gets or sets the role path that is projected
        /// </summary>
        [Description("The role path that is projected")]
        [Property(name: "RolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public LeadRolePath RolePath { get; set; }

        /// <summary>
        /// Gets or sets the projections onto the constrained roles
        /// </summary>
        [Description("The projections onto the constrained roles")]
        [Property(name: "ConstraintRoleProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ConstraintRoleProjection")]
        public List<ConstraintRoleProjection> ConstraintRoleProjections { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="PartialConstraintRoleSequenceJoinPathProjectionError"/>
        /// </summary>
        [Description("The error that there is no projection onto some of the constrained roles")]
        [Property(name: "PartialProjectionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PartialConstraintRoleSequenceJoinPathProjectionError")]
        public PartialConstraintRoleSequenceJoinPathProjectionError PartialProjectionError { get; set; }
    }
}
