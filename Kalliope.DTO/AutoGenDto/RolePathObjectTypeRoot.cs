// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathObjectTypeRoot.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a RolePathObjectTypeRoot
    /// </summary>
    /// <remarks>
    /// The object type that a role path or sub path starts from
    /// </remarks>
    [Container(typeName: "RolePath", propertyName: "PathRoot")]
    public partial class RolePathObjectTypeRoot : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathObjectTypeRoot"/> class.
        /// </summary>
        public RolePathObjectTypeRoot()
        {
            this.DynamicRuleState = DynamicRuleNodeState.Current;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicObjectAddPartialIdentifierError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectAddPartialIdentifierError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectAddPartialIdentifierError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DynamicObjectAddPartialIdentifierError { get; set; }

        /// <summary>
        /// Gets or sets a DynamicRuleState
        /// </summary>
        [Description("Specifies how the path root is used in a dynamic rule")]
        [Property(name: "DynamicRuleState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "Current", typeName: "DynamicRuleNodeState", allowOverride: false, isOverride: false, isDerived: false)]
        public DynamicRuleNodeState DynamicRuleState { get; set; }

        /// <summary>
        /// Gets or sets a IsNegated
        /// </summary>
        [Description("A value indicating whether the path root is negated")]
        [Property(name: "IsNegated", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsNegated { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="ObjectType"/>
        /// </summary>
        [Description("The object type that the role path starts from")]
        [Property(name: "RootObjectType", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectType", allowOverride: false, isOverride: false, isDerived: false)]
        public string RootObjectType { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConditionRootValueConstraint"/>
        /// </summary>
        [Description("The restriction on the values that the path root must have to satisfy the role path")]
        [Property(name: "ValueConstraint", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConditionRootValueConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string ValueConstraint { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
