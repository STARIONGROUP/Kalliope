// -------------------------------------------------------------------------------------------------
// <copyright file="ValueType.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a ValueType
    /// </summary>
    /// <remarks>
    /// An ObjectType representing a self-identifying value
    /// </remarks>
    public partial class ValueType : ObjectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValueType"/> class.
        /// </summary>
        public ValueType()
        {
            this.DefaultState = DefaultValueState.UseValue;
        }

        /// <summary>
        /// Gets or sets a DefaultState
        /// </summary>
        [Description("Specifies how the DefaultValue of the value type is used")]
        [Property(name: "DefaultState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "UseValue", typeName: "DefaultValueState", allowOverride: false, isOverride: false, isDerived: false)]
        public DefaultValueState DefaultState { get; set; }

        /// <summary>
        /// Gets or sets a DefaultValue
        /// </summary>
        [Description("The default value of the value type. It is not set when the default is an empty value, see DefaultState")]
        [Property(name: "DefaultValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DefaultValueMismatchError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DefaultValueMismatchError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DefaultValueMismatchError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DefaultValueMismatchError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DefaultValueOutOfRangeError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DefaultValueOutOfRangeError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DefaultValueOutOfRangeError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DefaultValueOutOfRangeError { get; set; }

        /// <summary>
        /// Gets or sets a InvariantDefaultValue
        /// </summary>
        [Description("The culture-invariant form of the DefaultValue. It is only set when the data type does not allow every value")]
        [Property(name: "InvariantDefaultValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string InvariantDefaultValue { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
