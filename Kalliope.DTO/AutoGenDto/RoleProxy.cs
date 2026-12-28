// -------------------------------------------------------------------------------------------------
// <copyright file="RoleProxy.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a RoleProxy
    /// </summary>
    public partial class RoleProxy : RoleBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleProxy"/> class.
        /// </summary>
        public RoleProxy()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="CalculatedPathValue"/>
        /// </summary>
        [Description("The calculated value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConstant"/>
        /// </summary>
        [Description("The constant value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectedFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="Role"/>
        /// </summary>
        [Description("")]
        [Property(name: "TargetRole", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role", allowOverride: false, isOverride: false, isDerived: false)]
        public string TargetRole { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
