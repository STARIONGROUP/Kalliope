// -------------------------------------------------------------------------------------------------
// <copyright file="ExclusionConstraint.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a ExclusionConstraint
    /// </summary>
    /// <remarks>
    /// A constraint specifying that two set populations must not be equal
    /// </remarks>
    public partial class ExclusionConstraint : SetComparisonConstraint
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExclusionConstraint"/> class.
        /// </summary>
        public ExclusionConstraint()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="FactType"/>
        /// </summary>
        [Description("The unary fact type for which this constraint excludes the negation")]
        [Property(name: "ControlledByUnaryFactType", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactType", allowOverride: false, isOverride: false, isDerived: false)]
        [Calculated("The .orm file only contains the reference from the other side, in FactType.NegationExclusionConstraint")]
        public string ControlledByUnaryFactType { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="ExclusionContradictsMandatoryError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ExclusionContradictsMandatoryError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ExclusionContradictsMandatoryError", allowOverride: false, isOverride: false, isDerived: false)]
        public string ExclusionContradictsMandatoryError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="MandatoryConstraint"/>
        /// </summary>
        [Description("The mandatory constraint with which this exclusion constraint forms an exclusive-or constraint")]
        [Property(name: "ExclusiveOrMandatoryConstraint", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MandatoryConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string ExclusiveOrMandatoryConstraint { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
