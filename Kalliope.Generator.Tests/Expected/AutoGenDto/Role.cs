// -------------------------------------------------------------------------------------------------
// <copyright file="Role.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a Role
    /// </summary>
    /// <remarks>
    /// A primary role declaration
    /// </remarks>
    public partial class Role : RoleBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Role"/> class.
        /// </summary>
        public Role()
        {
            this.DefaultState = DefaultValueState.UseValue;
            this.Multiplicity = Multiplicity.Unspecified;
            this.RoleInstances = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="UnaryRoleCardinalityConstraint"/>
        /// </summary>
        [Description("")]
        [Property(name: "Cardinality", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "UnaryRoleCardinalityConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string Cardinality { get; set; }

        /// <summary>
        /// Gets or sets a DefaultState
        /// </summary>
        [Description("Specifies how the DefaultValue of the role is used")]
        [Property(name: "DefaultState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "UseValue", typeName: "DefaultValueState", allowOverride: false, isOverride: false, isDerived: false)]
        public DefaultValueState DefaultState { get; set; }

        /// <summary>
        /// Gets or sets a DefaultValue
        /// </summary>
        [Description("The default value of the role. It is not set when the default is an empty value, see DefaultState")]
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
        /// Gets or sets the unique identifier of the contained <see cref="DefaultValueValueTypeDetachedError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DefaultValueValueTypeDetachedError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DefaultValueValueTypeDetachedError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DefaultValueValueTypeDetachedError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="CalculatedPathValue"/>
        /// </summary>
        [Description("The calculated value used to populate the derived fact type for this role")]
        [Property(name: "DerivedFromCalculatedValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "CalculatedPathValue", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivedFromCalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConstant"/>
        /// </summary>
        [Description("The constant value used to populate this role in the derived fact type")]
        [Property(name: "DerivedFromConstant", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConstant", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivedFromConstant { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role used to populate this role in the derived fact type. Deprecated in the file format, replaced by the projections of the derivation path")]
        [Property(name: "DerivedFromPathedRole", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivedFromPathedRole { get; set; }

        /// <summary>
        /// Gets or sets a InvariantDefaultValue
        /// </summary>
        [Description("The culture-invariant form of the DefaultValue. It is only set when the data type does not allow every value")]
        [Property(name: "InvariantDefaultValue", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string InvariantDefaultValue { get; set; }

        /// <summary>
        /// Gets or sets a IsMandatory
        /// </summary>
        [Description("Does this Role have a simple mandatory constraint?")]
        [Property(name: "IsMandatory", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsMandatory { get; set; }

        /// <summary>
        /// Gets or sets a MandatoryConstraintModality
        /// </summary>
        [Description("The Modality of the simple mandatory constraint on this Role. Alethic modality means the constraint is structurally enforced and data violating the constraint cannot be entered in the system. Deontic modality means that data violating the constraint can be recorded")]
        [Property(name: "MandatoryConstraintModality", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "", typeName: "ConstraintModality", allowOverride: false, isOverride: false, isDerived: false)]
        [Calculated("If Role.IsMandatory equals true, the value for this property needs to be retrieved from the simple MandatoryConstraint referenced in The FactType's InternalConstraints")]
        public ConstraintModality MandatoryConstraintModality { get; set; }

        /// <summary>
        /// Gets or sets a MandatoryConstraintName
        /// </summary>
        [Description("The Name of the simple mandatory constraint on this Role")]
        [Property(name: "MandatoryConstraintName", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string MandatoryConstraintName { get; set; }

        /// <summary>
        /// Gets or sets a Multiplicity
        /// </summary>
        [Description("The multiplicity specification for a Role of a binary FactType. Affects the uniqueness and mandatory constraints on the opposite Role")]
        [Property(name: "Multiplicity", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "Unspecified", typeName: "Multiplicity", allowOverride: false, isOverride: false, isDerived: false)]
        public Multiplicity Multiplicity { get; set; }

        /// <summary>
        /// Gets or sets a ObjectificationOppositeRoleName
        /// </summary>
        [Description("The Name of the implied Role attached to the objectifying EntityType. An implied binary FactType is created relating the objectifying EntityType to each of the role players of an objectified FactType. Binary FactTypes with a spanning internal uniqueness constraint and ternary (or higher arity) FactTypes are automatically objectified")]
        [Property(name: "ObjectificationOppositeRoleName", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string ObjectificationOppositeRoleName { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="RoleInstance"/> instances
        /// </summary>
        [Description("The uses of instances of the role player by this role, in the sample population of an entity type or a fact type")]
        [Property(name: "RoleInstances", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleInstance", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> RoleInstances { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="ObjectType"/>
        /// </summary>
        [Description("RolePlayer")]
        [Property(name: "RolePlayer", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectType", allowOverride: false, isOverride: false, isDerived: false)]
        public string RolePlayer { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="RolePlayerRequiredError"/>
        /// </summary>
        [Description("")]
        [Property(name: "RolePlayerRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePlayerRequiredError", allowOverride: false, isOverride: false, isDerived: false)]
        public string RolePlayerRequiredError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="RoleValueConstraint"/>
        /// </summary>
        [Description("")]
        [Property(name: "ValueConstraint", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleValueConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string ValueConstraint { get; set; }

        /// <summary>
        /// Gets or sets a ValueRangeText
        /// </summary>
        [Description("Restrict the range of possible values for instances of the RolePlayer ObjectType. To specify a range, use '..' between the range endpoints, square brackets to specify a closed endpoint, and parentheses to specify an open endpoint. Commas are used to entered multiple ranges or discrete values. Example: {[10..20), 30} specifies all values between 10 and 20 (but not including 20) and the value 30.")]
        [Property(name: "ValueRangeText", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string ValueRangeText { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
