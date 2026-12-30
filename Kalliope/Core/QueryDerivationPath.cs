// -------------------------------------------------------------------------------------------------
// <copyright file="QueryDerivationPath.cs" company="Starion Group S.A.">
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
    /// A role path with projected nodes used to populate a query
    /// </summary>
    [Description("A role path with projected nodes used to populate a query")]
    [Domain(isAbstract: false, general: "RolePathOwner")]
    [Container(typeName: "QueryDerivationRule", propertyName: "QueryDerivationPath")]
    public class QueryDerivationPath : RolePathOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDerivationPath"/> class
        /// </summary>
        public QueryDerivationPath()
        {
            this.DerivationProjections = new List<RoleSetDerivationProjection>();
        }

        /// <summary>
        /// Gets or sets the projections of the role paths onto the roles of the query
        /// </summary>
        [Description("The projections of the role paths onto the roles of the query")]
        [Property(name: "DerivationProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleSetDerivationProjection")]
        public List<RoleSetDerivationProjection> DerivationProjections { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="RoleProjectedDerivationRequiresProjectionError"/>
        /// </summary>
        [Description("The error that the derivation rule has no projection onto the derived roles")]
        [Property(name: "ProjectionRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleProjectedDerivationRequiresProjectionError")]
        public RoleProjectedDerivationRequiresProjectionError ProjectionRequiredError { get; set; }
    }
}
