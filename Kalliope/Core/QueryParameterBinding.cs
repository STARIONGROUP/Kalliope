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
    /// The binding of a query parameter to a node of a role path in the query
    /// </summary>
    [Description("The binding of a query parameter to a node of a role path in the query")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "QueryParameter", propertyName: "PathBindings")]
    public class QueryParameterBinding : OrmModelElement
    {
        /// <summary>
        /// Gets or sets the role path that contains the bound path node
        /// </summary>
        [Description("The role path that contains the bound path node")]
        [Property(name: "RolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public LeadRolePath RolePath { get; set; }

        /// <summary>
        /// Gets or sets the path root that is bound to the query parameter
        /// </summary>
        [Description("The path root that is bound to the query parameter")]
        [Property(name: "BoundToPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot")]
        public RolePathObjectTypeRoot BoundToPathRoot { get; set; }

        /// <summary>
        /// Gets or sets the pathed role that is bound to the query parameter
        /// </summary>
        [Description("The pathed role that is bound to the query parameter")]
        [Property(name: "BoundToPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public PathedRole BoundToPathedRole { get; set; }
    }
}
