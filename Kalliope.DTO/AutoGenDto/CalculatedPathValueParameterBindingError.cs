// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPathValueParameterBindingError.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a CalculatedPathValueParameterBindingError
    /// </summary>
    /// <remarks>
    /// A path calculation is missing an input for a function parameter
    /// </remarks>
    [Container(typeName: "CalculatedPathValue", propertyName: "ParameterBindingErrors")]
    public partial class CalculatedPathValueParameterBindingError : ModelError
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalculatedPathValueParameterBindingError"/> class.
        /// </summary>
        public CalculatedPathValueParameterBindingError()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="FunctionParameter"/>
        /// </summary>
        [Description("The function parameter for which the calculated value has no input")]
        [Property(name: "Parameter", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FunctionParameter", allowOverride: false, isOverride: false, isDerived: false)]
        public string Parameter { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
