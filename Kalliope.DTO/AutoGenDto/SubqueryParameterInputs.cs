// -------------------------------------------------------------------------------------------------
// <copyright file="SubqueryParameterInputs.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a SubqueryParameterInputs
    /// </summary>
    /// <remarks>
    /// The inputs that a role path passes to the parameters of a subquery
    /// </remarks>
    [Container(typeName: "LeadRolePath", propertyName: "SubqueryParameterInputs")]
    public partial class SubqueryParameterInputs : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubqueryParameterInputs"/> class.
        /// </summary>
        public SubqueryParameterInputs()
        {
            this.Inputs = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="SubqueryParameterInput"/> instances
        /// </summary>
        [Description("The inputs for the parameters of the subquery")]
        [Property(name: "Inputs", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "SubqueryParameterInput", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> Inputs { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that is used to step into the subquery")]
        [Property(name: "PathedEntryRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string PathedEntryRole { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
