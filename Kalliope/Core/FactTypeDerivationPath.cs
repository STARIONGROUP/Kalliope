// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeDerivationPath.cs" company="Starion Group S.A.">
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
    /// A role path with projected nodes used to define the population of a derived fact type
    /// </summary>
    [Description("A role path with projected nodes used to define the population of a derived fact type")]
    [Domain(isAbstract: false, general: "RolePathOwner")]
    [Container(typeName: "FactTypeDerivationRule", propertyName: "FactTypeDerivationPath")]
    public class FactTypeDerivationPath : RolePathOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactTypeDerivationPath"/> class
        /// </summary>
        public FactTypeDerivationPath()
        {
            this.DerivationProjections = new List<RoleSetDerivationProjection>();
            this.DerivationCompleteness = DerivationCompleteness.FullyDerived;
            this.DerivationStorage = DerivationStorage.NotStored;
        }

        /// <summary>
        /// Specify if a fact can be explicitly populated without satisfying the derivation path
        /// </summary>
        [Description("Specify if a fact can be explicitly populated without satisfying the derivation path")]
        [Property(name: "DerivationCompleteness", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "FullyDerived", typeName: "DerivationCompleteness")]
        public DerivationCompleteness DerivationCompleteness { get; set; }

        /// <summary>
        /// Specify if the derivation results are determined on demand or stored when derivation path components are changed
        /// </summary>
        [Description("Specify if the derivation results are determined on demand or stored when derivation path components are changed")]
        [Property(name: "DerivationStorage", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "NotStored", typeName: "DerivationStorage")]
        public DerivationStorage DerivationStorage { get; set; }

        /// <summary>
        /// The derivation rule results in a set of distinct facts instead of a bag that might contain duplicates
        /// </summary>
        [Description("The derivation rule results in a set of distinct facts instead of a bag that might contain duplicates.")]
        [Property(name: "SetProjection", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "")]
        public bool SetProjection { get; set; }

        /// <summary>
        /// The name for a fully derived fact type
        /// </summary>
        [Description("The name for a fully derived fact type")]
        [Property(name: "Name", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "")]
        public string Name { get; set; }

        /// <summary>
        /// An empty path is a placeholder for an externally defined derivation rule and is not validated
        /// </summary>
        [Description("An empty path is a placeholder for an externally defined derivation rule and is not validated")]
        [Property(name: "ExternalDerivation", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "")]
        public bool ExternalDerivation { get; set; }

        /// <summary>
        /// Gets or sets the projections of the role paths onto the roles of the derived fact type
        /// </summary>
        [Description("The projections of the role paths onto the roles of the derived fact type")]
        [Property(name: "DerivationProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleSetDerivationProjection")]
        public List<RoleSetDerivationProjection> DerivationProjections { get; set; }

        /// <summary>
        /// Gets or sets the informal description of the derivation rule
        /// </summary>
        [Description("The informal description of the derivation rule")]
        [Property(name: "InformalRule", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "InformalDerivationRule")]
        public InformalDerivationRule InformalRule { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="RoleProjectedDerivationRequiresProjectionError"/>
        /// </summary>
        [Description("The error that the derivation rule has no projection onto the derived roles")]
        [Property(name: "ProjectionRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleProjectedDerivationRequiresProjectionError")]
        public RoleProjectedDerivationRequiresProjectionError ProjectionRequiredError { get; set; }
    }
}
