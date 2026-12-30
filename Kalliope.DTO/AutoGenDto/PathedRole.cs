// -------------------------------------------------------------------------------------------------
// <copyright file="PathedRole.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a PathedRole
    /// </summary>
    /// <remarks>
    /// A role in a role path. The same role can occur more than once in a role path
    /// </remarks>
    [Container(typeName: "RolePath", propertyName: "PathedRoles")]
    public partial class PathedRole : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathedRole"/> class.
        /// </summary>
        public PathedRole()
        {
            this.DynamicRuleState = DynamicRuleNodeState.Current;
            this.Purpose = PathedRolePurpose.SameFactType;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="PathedRole"/>
        /// </summary>
        [Description("The pathed role that this pathed role is correlated with. Deprecated in the file format, replaced by the object unifiers of the lead role path")]
        [Property(name: "CorrelatingParent", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole", allowOverride: false, isOverride: false, isDerived: false)]
        public string CorrelatingParent { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicActionRoleUndeclaredObjectError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicActionRoleUndeclaredObjectError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicActionRoleUndeclaredObjectError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DynamicActionRoleUndeclaredObjectError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicAddFactTypeUnboundRolesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicAddFactTypeUnboundRolesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicAddFactTypeUnboundRolesError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DynamicAddFactTypeUnboundRolesError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicObjectAddPartialIdentifierError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectAddPartialIdentifierError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectAddPartialIdentifierError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DynamicObjectAddPartialIdentifierError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicObjectificationAddRequiresLinkFactTypesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectificationAddRequiresLinkFactTypesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectificationAddRequiresLinkFactTypesError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DynamicObjectificationAddRequiresLinkFactTypesError { get; set; }

        /// <summary>
        /// Gets or sets a DynamicRuleState
        /// </summary>
        [Description("Specifies how the pathed role is used in a dynamic rule")]
        [Property(name: "DynamicRuleState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "Current", typeName: "DynamicRuleNodeState", allowOverride: false, isOverride: false, isDerived: false)]
        public DynamicRuleNodeState DynamicRuleState { get; set; }

        /// <summary>
        /// Gets or sets a IsNegated
        /// </summary>
        [Description("A value indicating whether the path step is treated as a negation")]
        [Property(name: "IsNegated", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsNegated { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="JoinedPathRoleRequiresCompatibleRolePlayerError"/>
        /// </summary>
        [Description("The error that the role player is not compatible with the role player of the previous role in the path")]
        [Property(name: "JoinCompatibilityError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "JoinedPathRoleRequiresCompatibleRolePlayerError", allowOverride: false, isOverride: false, isDerived: false)]
        public string JoinCompatibilityError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathOuterJoinRequiresOptionalRoleError"/>
        /// </summary>
        [Description("The error that an outer join is used with a role that is mandatory")]
        [Property(name: "MandatoryOuterJoinError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathOuterJoinRequiresOptionalRoleError", allowOverride: false, isOverride: false, isDerived: false)]
        public string MandatoryOuterJoinError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="MismatchedJoinDynamicStateError"/>
        /// </summary>
        [Description("")]
        [Property(name: "MismatchedJoinDynamicStateError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MismatchedJoinDynamicStateError", allowOverride: false, isOverride: false, isDerived: false)]
        public string MismatchedJoinDynamicStateError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="MismatchedRolePlayerDynamicStateError"/>
        /// </summary>
        [Description("")]
        [Property(name: "MismatchedRolePlayerDynamicStateError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MismatchedRolePlayerDynamicStateError", allowOverride: false, isOverride: false, isDerived: false)]
        public string MismatchedRolePlayerDynamicStateError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PartialSubqueryParameterInputsError"/>
        /// </summary>
        [Description("")]
        [Property(name: "PartialSubqueryInputsError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PartialSubqueryParameterInputsError", allowOverride: false, isOverride: false, isDerived: false)]
        public string PartialSubqueryInputsError { get; set; }

        /// <summary>
        /// Gets or sets a Purpose
        /// </summary>
        [Description("How the role is used to step within and between fact types")]
        [Property(name: "Purpose", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "SameFactType", typeName: "PathedRolePurpose", allowOverride: false, isOverride: false, isDerived: false)]
        public PathedRolePurpose Purpose { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="Role"/>
        /// </summary>
        [Description("The role that is used in the role path")]
        [Property(name: "Role", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role", allowOverride: false, isOverride: false, isDerived: false)]
        public string Role { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathSameFactTypeRoleFollowsJoinError"/>
        /// </summary>
        [Description("The error that a role with the purpose SameFactType does not follow an entry into the fact type")]
        [Property(name: "SameFactTypeRoleWithoutJoinError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathSameFactTypeRoleFollowsJoinError", allowOverride: false, isOverride: false, isDerived: false)]
        public string SameFactTypeRoleWithoutJoinError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="PathConditionRoleValueConstraint"/>
        /// </summary>
        [Description("The restriction on the values that the role must have to satisfy the role path")]
        [Property(name: "ValueConstraint", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConditionRoleValueConstraint", allowOverride: false, isOverride: false, isDerived: false)]
        public string ValueConstraint { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
