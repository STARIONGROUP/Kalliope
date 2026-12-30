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
    using Kalliope.Common;

    /// <summary>
    /// The projection of a role path in a derivation rule onto a role of the derived fact type or query
    /// </summary>
    [Description("The projection of a role path in a derivation rule onto a role of the derived fact type or query")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "RoleSetDerivationProjection", propertyName: "RoleProjections")]
    public class DerivedRoleProjection : OrmModelElement
    {
        /// <summary>
        /// Gets or sets a value indicating whether the role is automatically projected onto the only matching path node
        /// </summary>
        [Description("A value indicating whether the role is automatically projected onto the only matching path node")]
        [Property(name: "IsAutomatic", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "")]
        public bool IsAutomatic { get; set; }

        /// <summary>
        /// Gets or sets the role that is populated by the projection
        /// </summary>
        [Description("The role that is populated by the projection")]
        [Property(name: "ProjectedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role")]
        public Role ProjectedRole { get; set; }

        /// <summary>
        /// Gets or sets the path root that populates the role
        /// </summary>
        [Description("The path root that populates the role")]
        [Property(name: "ProjectedFromPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot")]
        public RolePathObjectTypeRoot ProjectedFromPathRoot { get; set; }

        /// <summary>
        /// Gets or sets the pathed role that populates the role
        /// </summary>
        [Description("The pathed role that populates the role")]
        [Property(name: "ProjectedFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public PathedRole ProjectedFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the calculated value that populates the role
        /// </summary>
        [Description("The calculated value that populates the role")]
        [Property(name: "ProjectedFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue")]
        public CalculatedPathValue ProjectedFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the constant value that populates the role
        /// </summary>
        [Description("The constant value that populates the role")]
        [Property(name: "ProjectedFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant")]
        public PathConstant ProjectedFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DerivedRoleRequiresCompatibleProjectionError"/>
        /// </summary>
        [Description("The error that the projected element is not compatible with the derived role")]
        [Property(name: "IncompatibleProjectionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DerivedRoleRequiresCompatibleProjectionError")]
        public DerivedRoleRequiresCompatibleProjectionError IncompatibleProjectionError { get; set; }
    }
}
