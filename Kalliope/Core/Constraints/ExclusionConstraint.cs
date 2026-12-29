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

namespace Kalliope.Core
{
    using Kalliope.Common;

    /// <summary>
    /// A constraint specifying that two set populations must not be equal
    /// </summary>
    [Description("A constraint specifying that two set populations must not be equal")]
    [Domain(isAbstract: false, general: "SetComparisonConstraint")]
    public class ExclusionConstraint : SetComparisonConstraint
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExclusionConstraint"/> class.
        /// </summary>
        public ExclusionConstraint()
        {
        }
        
        /// <summary>
        /// Gets or sets the referenced <see cref="MandatoryConstraint"/>, with which this <see cref="ExclusionConstraint"/> forms an exclusive-or constraint
        /// </summary>
        [Description("The mandatory constraint with which this exclusion constraint forms an exclusive-or constraint")]
        [Property(name: "ExclusiveOrMandatoryConstraint", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MandatoryConstraint")]
        public MandatoryConstraint ExclusiveOrMandatoryConstraint { get; set; }

        /// <summary>
        /// Gets or sets the referenced <see cref="ExclusionContradictsMandatoryError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ExclusionContradictsMandatoryError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ExclusionContradictsMandatoryError")]
        public ExclusionContradictsMandatoryError ExclusionContradictsMandatoryError { get; set; }

        /// <summary>
        /// Gets or sets the unary <see cref="FactType"/> for which this constraint excludes the negation
        /// </summary>
        [Description("The unary fact type for which this constraint excludes the negation")]
        [Property(name: "ControlledByUnaryFactType", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactType")]
        [Calculated("The .orm file only contains the reference from the other side, in FactType.NegationExclusionConstraint")]
        public FactType ControlledByUnaryFactType { get; set; }
    }
}
