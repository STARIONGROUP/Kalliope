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
    /// The input that a role path passes to a parameter of a subquery
    /// </summary>
    [Description("The input that a role path passes to a parameter of a subquery")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "SubqueryParameterInputs", propertyName: "Inputs")]
    public class SubqueryParameterInput : OrmModelElement
    {
        /// <summary>
        /// Gets or sets the parameter of the subquery that receives the input
        /// </summary>
        [Description("The parameter of the subquery that receives the input")]
        [Property(name: "Parameter", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "QueryParameter")]
        public QueryParameter Parameter { get; set; }

        /// <summary>
        /// Gets or sets the path root that provides the input
        /// </summary>
        [Description("The path root that provides the input")]
        [Property(name: "InputFromPathRoot", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot")]
        public RolePathObjectTypeRoot InputFromPathRoot { get; set; }

        /// <summary>
        /// Gets or sets the pathed role that provides the input
        /// </summary>
        [Description("The pathed role that provides the input")]
        [Property(name: "InputFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public PathedRole InputFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets the calculated value that provides the input
        /// </summary>
        [Description("The calculated value that provides the input")]
        [Property(name: "InputFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue")]
        public CalculatedPathValue InputFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the constant value that provides the input
        /// </summary>
        [Description("The constant value that provides the input")]
        [Property(name: "InputFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant")]
        public PathConstant InputFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="SubqueryParameterInputCompatibilityError"/>
        /// </summary>
        [Description("")]
        [Property(name: "IncompatibleInputError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "SubqueryParameterInputCompatibilityError")]
        public SubqueryParameterInputCompatibilityError IncompatibleInputError { get; set; }
    }
}
