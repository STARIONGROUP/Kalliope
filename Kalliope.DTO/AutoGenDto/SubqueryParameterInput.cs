// -------------------------------------------------------------------------------------------------
// <copyright file="SubqueryParameterInput.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a SubqueryParameterInput
    /// </summary>
    /// <remarks>
    /// The input that a role path passes to a parameter of a subquery
    /// </remarks>
    [Container(typeName: "SubqueryParameterInputs", propertyName: "Inputs")]
    public partial class SubqueryParameterInput : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubqueryParameterInput"/> class.
        /// </summary>
        public SubqueryParameterInput()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="SubqueryParameterInputCompatibilityError"/>
        /// </summary>
        [Description("")]
        [Property(name: "IncompatibleInputError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "SubqueryParameterInputCompatibilityError", allowOverride: false, isOverride: false, isDerived: false)]
        public string IncompatibleInputError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="CalculatedPathValue"/>
        /// </summary>
        [Description("The calculated value that provides the input")]
        [Property(name: "InputFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue", allowOverride: false, isOverride: false, isDerived: false)]
        public string InputFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConstant"/>
        /// </summary>
        [Description("The constant value that provides the input")]
        [Property(name: "InputFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant", allowOverride: false, isOverride: false, isDerived: false)]
        public string InputFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that provides the input")]
        [Property(name: "InputFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string InputFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="RolePathObjectTypeRoot"/>
        /// </summary>
        [Description("The path root that provides the input")]
        [Property(name: "InputFromPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot", allowOverride: false, isOverride: false, isDerived: false)]
        public string InputFromPathRoot { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="QueryParameter"/>
        /// </summary>
        [Description("The parameter of the subquery that receives the input")]
        [Property(name: "Parameter", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "QueryParameter", allowOverride: false, isOverride: false, isDerived: false)]
        public string Parameter { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
