// -------------------------------------------------------------------------------------------------
// <copyright file="FactType.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a FactType
    /// </summary>
    /// <remarks>
    /// A fact type directly specified by the modeler
    /// </remarks>
    [Container(typeName: "Objectification", propertyName: "ImpliedFactTypes")]
    [Container(typeName: "OrmModel", propertyName: "FactTypes")]
    public partial class FactType : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactType"/> class.
        /// </summary>
        public FactType()
        {
            this.FactTypeInstances = new List<string>();
            this.InternalConstraints = new List<string>();
            this.ReadingOrders = new List<string>();
            this.Roles = new List<string>();
            this.UnaryPattern = UnaryValuePattern.NotUnary;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="Definition"/>
        /// </summary>
        [Description("")]
        [Property(name: "Definition", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Definition", allowOverride: false, isOverride: false, isDerived: false)]
        public string Definition { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="FactTypeDerivationExpression"/>
        /// </summary>
        [Description("")]
        [Property(name: "DerivationExpression", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeDerivationExpression", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivationExpression { get; set; }

        /// <summary>
        /// Gets or sets a DerivationNoteDisplay
        /// </summary>
        [Description("A description of the derivation rule for this FactType")]
        [Property(name: "DerivationNoteDisplay", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivationNoteDisplay { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="FactTypeDerivationRule"/>
        /// </summary>
        [Description("")]
        [Property(name: "DerivationRule", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeDerivationRule", allowOverride: false, isOverride: false, isDerived: false)]
        public string DerivationRule { get; set; }

        /// <summary>
        /// Gets or sets a DerivationStorageDisplay
        /// </summary>
        [Description("Storage options for a derived FactType")]
        [Property(name: "DerivationStorageDisplay", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "", typeName: "DerivationExpressionStorageType", allowOverride: false, isOverride: false, isDerived: false)]
        public DerivationExpressionStorageType DerivationStorageDisplay { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="FactTypeInstance"/> instances
        /// </summary>
        [Description("")]
        [Property(name: "FactTypeInstances", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeInstance", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> FactTypeInstances { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="ImpliedInternalUniquenessConstraintError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ImpliedInternalUniquenessConstraintError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ImpliedInternalUniquenessConstraintError", allowOverride: false, isOverride: false, isDerived: false)]
        public string ImpliedInternalUniquenessConstraintError { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="SetConstraint"/> instances
        /// </summary>
        [Description("constraints that are internal to a fact type")]
        [Property(name: "InternalConstraints", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "SetConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> InternalConstraints { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="FactTypeRequiresInternalUniquenessConstraintError"/>
        /// </summary>
        [Description("")]
        [Property(name: "InternalUniquenessConstraintRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeRequiresInternalUniquenessConstraintError", allowOverride: false, isOverride: false, isDerived: false)]
        public string InternalUniquenessConstraintRequiredError { get; set; }

        /// <summary>
        /// Gets or sets a IsExternal
        /// </summary>
        [Description("Is this FactType defined in an external model?")]
        [Property(name: "IsExternal", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsExternal { get; set; }

        /// <summary>
        /// Gets or sets a Name
        /// </summary>
        [Description("The name for this FactType. If the Name property is read-only, then it is a generated name based on primary reading. If the Name property is editable, then it is the name of an explicit or implicit objectifying EntityType. The editable name can be reset to match the generated name by clearing the property value")]
        [Property(name: "Name", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="ExclusionConstraint"/>
        /// </summary>
        [Description("The exclusion constraint that assures that only one of this unary fact type and its negation is populated")]
        [Property(name: "NegationExclusionConstraint", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ExclusionConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string NegationExclusionConstraint { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="MandatoryConstraint"/>
        /// </summary>
        [Description("The mandatory constraint that assures that this unary fact type or its negation is populated")]
        [Property(name: "NegationMandatoryConstraint", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MandatoryConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string NegationMandatoryConstraint { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="FactType"/>
        /// </summary>
        [Description("The unary fact type that is the negation of this unary fact type")]
        [Property(name: "NegationUnaryFactType", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactType", allowOverride: false, isOverride: false, isDerived: false)]
        public string NegationUnaryFactType { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="Note"/>
        /// </summary>
        [Description("")]
        [Property(name: "Note", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Note", allowOverride: false, isOverride: false, isDerived: false)]
        public string Note { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="FactType"/>
        /// </summary>
        [Description("The unary fact type of which this unary fact type is the negation")]
        [Property(name: "PositiveUnaryFactType", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactType", allowOverride: false, isOverride: false, isDerived: false)]
        [Calculated("The .orm file only contains the reference from the other side, in FactType.NegationUnaryFactType")]
        public string PositiveUnaryFactType { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="ReadingOrder"/> instances
        /// </summary>
        [Description("")]
        [Property(name: "ReadingOrders", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ReadingOrder", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> ReadingOrders { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="FactTypeRequiresReadingError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ReadingRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeRequiresReadingError", allowOverride: false, isOverride: false, isDerived: false)]
        public string ReadingRequiredError { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="RoleBase"/> instances
        /// </summary>
        [Description("")]
        [Property(name: "Roles", aggregation: AggregationKind.Composite, multiplicity: "1..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RoleBase", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> Roles { get; set; }

        /// <summary>
        /// Gets or sets a UnaryPattern
        /// </summary>
        [Description("The negation, constraint and default value pattern of a unary fact type")]
        [Property(name: "UnaryPattern", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "NotUnary", typeName: "UnaryValuePattern", allowOverride: false, isOverride: false, isDerived: false)]
        public UnaryValuePattern UnaryPattern { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
