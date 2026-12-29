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

namespace Kalliope.Core
{
    using Kalliope.Common;
    
    /// <summary>
    /// An object type representing a self-identifying value
    /// </summary>
    [Description("An ObjectType representing a self-identifying value")]
    [Domain(isAbstract: false, general: "ObjectType")]
    public class ValueType : ObjectType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ValueType"/> class
        /// </summary>
        public ValueType()
        {
            this.DefaultState = DefaultValueState.UseValue;
        }

        /// <summary>
        /// Gets or sets the owned <see cref="DataTypeNotSpecifiedError"/>
        /// </summary>
        [Ignore(description: "This error belongs to the DataTypeUse, see https://github.com/STARIONGROUP/Kalliope/issues/71")]
        public DataTypeNotSpecifiedError DataTypeNotSpecifiedError { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies how the <see cref="DefaultValue"/> is used
        /// </summary>
        [Description("Specifies how the DefaultValue of the value type is used")]
        [Property(name: "DefaultState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "UseValue", typeName: "DefaultValueState")]
        public DefaultValueState DefaultState { get; set; }

        /// <summary>
        /// Gets or sets the default value. It is not set when the default is an empty value, see <see cref="DefaultState"/>
        /// </summary>
        [Description("The default value of the value type. It is not set when the default is an empty value, see DefaultState")]
        [Property(name: "DefaultValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "")]
        public string DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the culture-invariant form of the <see cref="DefaultValue"/>. It is only set when the data type does not allow every value
        /// </summary>
        [Description("The culture-invariant form of the DefaultValue. It is only set when the data type does not allow every value")]
        [Property(name: "InvariantDefaultValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "")]
        public string InvariantDefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DefaultValueMismatchError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DefaultValueMismatchError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DefaultValueMismatchError")]
        public DefaultValueMismatchError DefaultValueMismatchError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DefaultValueOutOfRangeError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DefaultValueOutOfRangeError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DefaultValueOutOfRangeError")]
        public DefaultValueOutOfRangeError DefaultValueOutOfRangeError { get; set; }
    }
}
