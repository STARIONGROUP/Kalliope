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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.DTO
{
    using System;
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// A Data Transfer Object that represents a QueryDerivationPath
    /// </summary>
    /// <remarks>
    /// A role path with projected nodes used to populate a query
    /// </remarks>
    [Container(typeName: "QueryDerivationRule", propertyName: "QueryDerivationPath")]
    public partial class QueryDerivationPath : RolePathOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDerivationPath"/> class.
        /// </summary>
        public QueryDerivationPath()
        {
            this.DerivationProjections = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="RoleSetDerivationProjection"/> instances
        /// </summary>
        [Description("The projections of the role paths onto the roles of the query")]
        [Property(name: "DerivationProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleSetDerivationProjection", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> DerivationProjections { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="RoleProjectedDerivationRequiresProjectionError"/>
        /// </summary>
        [Description("The error that the derivation rule has no projection onto the derived roles")]
        [Property(name: "ProjectionRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleProjectedDerivationRequiresProjectionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectionRequiredError { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
