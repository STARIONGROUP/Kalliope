// -------------------------------------------------------------------------------------------------
// <copyright file="RoleValueConstraint.cs" company="Starion Group S.A.">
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
    /// A role in a role path. The same role can occur more than once in a role path
    /// </summary>
    [Description("A role in a role path. The same role can occur more than once in a role path")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "RolePath", propertyName: "PathedRoles")]
    public class PathedRole : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathedRole"/> class
        /// </summary>
        public PathedRole()
        {
            this.Purpose = PathedRolePurpose.SameFactType;
            this.DynamicRuleState = DynamicRuleNodeState.Current;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the path step is treated as a negation
        /// </summary>
        [Description("A value indicating whether the path step is treated as a negation")]
        [Property(name: "IsNegated", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "")]
        public bool IsNegated { get; set; }

        /// <summary>
        /// Gets or sets how the role is used to step within and between fact types
        /// </summary>
        [Description("How the role is used to step within and between fact types")]
        [Property(name: "Purpose", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "SameFactType", typeName: "PathedRolePurpose")]
        public PathedRolePurpose Purpose { get; set; }

        /// <summary>
        /// Gets or sets the role that is used in the role path
        /// </summary>
        [Description("The role that is used in the role path")]
        [Property(name: "Role", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role")]
        public Role Role { get; set; }

        /// <summary>
        /// Gets or sets the restriction on the values that the role must have to satisfy the role path
        /// </summary>
        [Description("The restriction on the values that the role must have to satisfy the role path")]
        [Property(name: "ValueConstraint", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathConditionRoleValueConstraint")]
        public PathConditionRoleValueConstraint ValueConstraint { get; set; }

        /// <summary>
        /// Gets or sets the pathed role that this pathed role is correlated with. Deprecated in the file format, replaced by the object unifiers of the lead role path
        /// </summary>
        [Description("The pathed role that this pathed role is correlated with. Deprecated in the file format, replaced by the object unifiers of the lead role path")]
        [Property(name: "CorrelatingParent", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public PathedRole CorrelatingParent { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies how the pathed role is used in a <see cref="DynamicRule"/>
        /// </summary>
        [Description("Specifies how the pathed role is used in a dynamic rule")]
        [Property(name: "DynamicRuleState", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "Current", typeName: "DynamicRuleNodeState")]
        public DynamicRuleNodeState DynamicRuleState { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="PartialSubqueryParameterInputsError"/>
        /// </summary>
        [Description("")]
        [Property(name: "PartialSubqueryInputsError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PartialSubqueryParameterInputsError")]
        public PartialSubqueryParameterInputsError PartialSubqueryInputsError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="MismatchedJoinDynamicStateError"/>
        /// </summary>
        [Description("")]
        [Property(name: "MismatchedJoinDynamicStateError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MismatchedJoinDynamicStateError")]
        public MismatchedJoinDynamicStateError MismatchedJoinDynamicStateError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="MismatchedRolePlayerDynamicStateError"/>
        /// </summary>
        [Description("")]
        [Property(name: "MismatchedRolePlayerDynamicStateError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "MismatchedRolePlayerDynamicStateError")]
        public MismatchedRolePlayerDynamicStateError MismatchedRolePlayerDynamicStateError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicAddFactTypeUnboundRolesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicAddFactTypeUnboundRolesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicAddFactTypeUnboundRolesError")]
        public DynamicAddFactTypeUnboundRolesError DynamicAddFactTypeUnboundRolesError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicActionRoleUndeclaredObjectError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicActionRoleUndeclaredObjectError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicActionRoleUndeclaredObjectError")]
        public DynamicActionRoleUndeclaredObjectError DynamicActionRoleUndeclaredObjectError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicObjectAddPartialIdentifierError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectAddPartialIdentifierError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectAddPartialIdentifierError")]
        public DynamicObjectAddPartialIdentifierError DynamicObjectAddPartialIdentifierError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicObjectificationAddRequiresLinkFactTypesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectificationAddRequiresLinkFactTypesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectificationAddRequiresLinkFactTypesError")]
        public DynamicObjectificationAddRequiresLinkFactTypesError DynamicObjectificationAddRequiresLinkFactTypesError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="JoinedPathRoleRequiresCompatibleRolePlayerError"/>
        /// </summary>
        [Description("The error that the role player is not compatible with the role player of the previous role in the path")]
        [Property(name: "JoinCompatibilityError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "JoinedPathRoleRequiresCompatibleRolePlayerError")]
        public JoinedPathRoleRequiresCompatibleRolePlayerError JoinCompatibilityError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="PathOuterJoinRequiresOptionalRoleError"/>
        /// </summary>
        [Description("The error that an outer join is used with a role that is mandatory")]
        [Property(name: "MandatoryOuterJoinError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathOuterJoinRequiresOptionalRoleError")]
        public PathOuterJoinRequiresOptionalRoleError MandatoryOuterJoinError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="PathSameFactTypeRoleFollowsJoinError"/>
        /// </summary>
        [Description("The error that a role with the purpose SameFactType does not follow an entry into the fact type")]
        [Property(name: "SameFactTypeRoleWithoutJoinError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathSameFactTypeRoleFollowsJoinError")]
        public PathSameFactTypeRoleFollowsJoinError SameFactTypeRoleWithoutJoinError { get; set; }
    }
}
