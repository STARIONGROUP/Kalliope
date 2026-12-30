// -------------------------------------------------------------------------------------------------
// <copyright file="RoleSetDerivationProjection.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a RoleSetDerivationProjection
    /// </summary>
    /// <remarks>
    /// The projections of a role path in a derivation rule onto the roles of the derived fact type or query
    /// </remarks>
    [Container(typeName: "FactTypeDerivationPath", propertyName: "DerivationProjections")]
    [Container(typeName: "QueryDerivationPath", propertyName: "DerivationProjections")]
    public partial class RoleSetDerivationProjection : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleSetDerivationProjection"/> class.
        /// </summary>
        public RoleSetDerivationProjection()
        {
            this.RoleProjections = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PartialRoleSetDerivationProjectionError"/>
        /// </summary>
        [Description("The error that there is no projection onto some of the derived roles")]
        [Property(name: "PartialProjectionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PartialRoleSetDerivationProjectionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string PartialProjectionError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that is projected")]
        [Property(name: "RolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string RolePath { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="DerivedRoleProjection"/> instances
        /// </summary>
        [Description("The projections onto the roles of the derived fact type or query")]
        [Property(name: "RoleProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "DerivedRoleProjection", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> RoleProjections { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
