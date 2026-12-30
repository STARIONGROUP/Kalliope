// -------------------------------------------------------------------------------------------------
// <copyright file="UnaryProperty.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.StructuralFeature
{
    using System.Linq;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.OO.Generation;

    /// <summary>
    /// Class that describes the boolean property of a unary <see cref="FactType"/>, such as "Person smokes", that has one role in the
    /// file. In files of older versions of NORMA the <see cref="FactType"/> has a second role, which is played by an implicit boolean
    /// <see cref="ValueType"/>. This class creates that <see cref="ValueType"/>, which is not part of the <see cref="OrmModel"/>, so that
    /// both have the same kind of property
    /// </summary>
    public class UnaryProperty : ValueTypeProperty
    {
        /// <summary>
        /// Creates a new instance of the <see cref="UnaryProperty"/> class
        /// </summary>
        /// <param name="ormModel">The <see cref="OrmModel"/></param>
        /// <param name="class">The <see cref="Class"/> that this property belongs to</param>
        /// <param name="unaryRole">
        /// The only <see cref="Role"/> of the <see cref="FactType"/>, which is both the <see cref="Property{T}.PropertyRole"/> and the
        /// <see cref="Property{T}.ClassRole"/>
        /// </param>
        /// <param name="generatorSettings">The <see cref="GeneratorSettings"/></param>
        public UnaryProperty(OrmModel ormModel, Class @class, Role unaryRole, GeneratorSettings generatorSettings)
            : base(ormModel, @class, CreateImplicitBooleanValueType(unaryRole), unaryRole, unaryRole, generatorSettings)
        {
        }

        /// <summary>
        /// Gets a value indicating whether the value must be true or false, and cannot be unknown
        /// </summary>
        public override bool IsMandatory => this.Multiplicity == Multiplicity.ExactlyOne;

        /// <summary>
        /// Calculates the <see cref="Multiplicity"/> from the <see cref="FactType.UnaryPattern"/>
        /// </summary>
        /// <returns>
        /// <see cref="Multiplicity.ExactlyOne"/> when the value is required, otherwise <see cref="Multiplicity.ZeroToOne"/>
        /// </returns>
        protected override Multiplicity CalculateMultiplicity()
        {
            switch (this.FactType.UnaryPattern)
            {
                case UnaryValuePattern.RequiredWithNegation:
                case UnaryValuePattern.RequiredWithNegationDefaultTrue:
                case UnaryValuePattern.RequiredWithNegationDefaultFalse:
                    return Multiplicity.ExactlyOne;
                default:
                    return Multiplicity.ZeroToOne;
            }
        }

        /// <summary>
        /// Retrieves the boolean <see cref="DataType"/>
        /// </summary>
        /// <returns>
        /// The <see cref="TrueOrFalseLogicalDataType"/> of the <see cref="OrmModel"/>, or a new one when the model does not have it
        /// </returns>
        protected override DataType GetOrmDataType()
        {
            return this.OrmModel.DataTypes.OfType<TrueOrFalseLogicalDataType>().FirstOrDefault() ?? new TrueOrFalseLogicalDataType();
        }

        /// <summary>
        /// Gets the name from the reading, for example "smokes"
        /// </summary>
        /// <returns>
        /// The text of the first reading without its placeholder, or when there is none the name of the <see cref="Role"/>, the
        /// <see cref="FactType"/> or the object type that plays the role
        /// </returns>
        protected override string GetName()
        {
            var names = new[]
            {
                this.FactType.ReadingOrders.SelectMany(x => x.Readings).FirstOrDefault()?.Data?.Replace("{0}", string.Empty).Trim(),
                this.PropertyRole.Name,
                this.FactType.Name
            };

            return names.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? this.PropertyRole.RolePlayer.Name;
        }

        /// <summary>
        /// Creates the implicit boolean <see cref="ValueType"/> of a unary <see cref="FactType"/>
        /// </summary>
        /// <param name="unaryRole">
        /// The only <see cref="Role"/> of the <see cref="FactType"/>, of which the identifier is used
        /// </param>
        /// <returns>
        /// The <see cref="ValueType"/>
        /// </returns>
        private static ValueType CreateImplicitBooleanValueType(Role unaryRole)
        {
            return new ValueType { Id = unaryRole.Id, IsImplicitBooleanValue = true, ConceptualDataType = new DataTypeUse() };
        }
    }
}
