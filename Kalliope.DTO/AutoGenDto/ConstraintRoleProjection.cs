// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleProjection.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a ConstraintRoleProjection
    /// </summary>
    /// <remarks>
    /// The projection of a role path in a join path onto a constrained role
    /// </remarks>
    [Container(typeName: "ConstraintRoleSequenceJoinPathProjection", propertyName: "ConstraintRoleProjections")]
    public partial class ConstraintRoleProjection : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleProjection"/> class.
        /// </summary>
        public ConstraintRoleProjection()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="ConstraintRoleRequiresCompatibleJoinPathProjectionError"/>
        /// </summary>
        [Description("The error that the projected element is not compatible with the constrained role")]
        [Property(name: "IncompatibleProjectionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ConstraintRoleRequiresCompatibleJoinPathProjectionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string IncompatibleProjectionError { get; set; }

        /// <summary>
        /// Gets or sets a IsAutomatic
        /// </summary>
        [Description("A value indicating whether the constrained role is automatically projected onto the only matching path node")]
        [Property(name: "IsAutomatic", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsAutomatic { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="RoleProxy"/>
        /// </summary>
        [Description("The role in the constraint role sequence that is populated by the projection")]
        [Property(name: "ProjectedConstraintRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleProxy", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedConstraintRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="CalculatedPathValue"/>
        /// </summary>
        [Description("The calculated value that populates the constrained role")]
        [Property(name: "ProjectedFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConstant"/>
        /// </summary>
        [Description("The constant value that populates the constrained role")]
        [Property(name: "ProjectedFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that populates the constrained role")]
        [Property(name: "ProjectedFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="RolePathObjectTypeRoot"/>
        /// </summary>
        [Description("The path root that populates the constrained role")]
        [Property(name: "ProjectedFromPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromPathRoot { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
