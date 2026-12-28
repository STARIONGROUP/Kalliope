// -------------------------------------------------------------------------------------------------
// <copyright file="PathConstant.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a PathConstant
    /// </summary>
    /// <remarks>
    /// A constant value used directly in a path
    /// </remarks>
    [Container(typeName: "CalculatedPathValueInput", propertyName: "SourceConstant")]
    [Container(typeName: "ConstraintRoleProjection", propertyName: "ProjectedFromConstant")]
    [Container(typeName: "DerivedRoleProjection", propertyName: "ProjectedFromConstant")]
    [Container(typeName: "Role", propertyName: "DerivedFromConstant")]
    [Container(typeName: "RoleProxy", propertyName: "ProjectedFromConstant")]
    [Container(typeName: "SubqueryParameterInput", propertyName: "InputFromConstant")]
    public partial class PathConstant : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathConstant"/> class.
        /// </summary>
        public PathConstant()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a LexicalValue
        /// </summary>
        [Description("A lexical constant value interpreted based on context")]
        [Property(name: "LexicalValue", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string LexicalValue { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
