// -------------------------------------------------------------------------------------------------
// <copyright file="QueryParameterBinding.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a QueryParameterBinding
    /// </summary>
    /// <remarks>
    /// The binding of a query parameter to a node of a role path in the query
    /// </remarks>
    [Container(typeName: "QueryParameter", propertyName: "PathBindings")]
    public partial class QueryParameterBinding : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryParameterBinding"/> class.
        /// </summary>
        public QueryParameterBinding()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that is bound to the query parameter")]
        [Property(name: "BoundToPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string BoundToPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="RolePathObjectTypeRoot"/>
        /// </summary>
        [Description("The path root that is bound to the query parameter")]
        [Property(name: "BoundToPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot", allowOverride: false, isOverride: false, isDerived: false)]
        public string BoundToPathRoot { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that contains the bound path node")]
        [Property(name: "RolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string RolePath { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
