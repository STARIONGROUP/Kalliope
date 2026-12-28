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

namespace Kalliope.Core
{
    using Kalliope.Common;

    /// <summary>
    /// The role in an implied fact type that corresponds to a role in the objectified fact type.
    /// In terms of constraints, the role proxy is treated as the same role.
    /// The only normal role relationship allowed on a proxy role is inclusion in a reading order
    /// </summary>
    [Description("")]
    [Domain(isAbstract: false, general: "RoleBase")]
    public class RoleProxy : RoleBase
    {
        /// <summary>
        /// Gets or sets the referenced <see cref="Role"/>
        /// </summary>
        [Description("")]
        [Property(name: "TargetRole", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role")]
        public Role TargetRole { get; set; }

        /// <summary>
        /// Gets or sets the pathed role that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path
        /// </summary>
        [Description("The pathed role that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public PathedRole ProjectedFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the calculated value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path
        /// </summary>
        [Description("The calculated value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue")]
        public CalculatedPathValue ProjectedFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the constant value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path
        /// </summary>
        [Description("The constant value that populates this constrained role. Deprecated in the file format, replaced by the projections of the join path")]
        [Property(name: "ProjectedFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant")]
        public PathConstant ProjectedFromConstant { get; set; }
    }
}
