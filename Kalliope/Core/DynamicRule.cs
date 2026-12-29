// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicRule.cs" company="Starion Group S.A.">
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
    /// A rule that responds to dynamic changes (additions and deletions) by adding and deleting other elements
    /// </summary>
    [Description("A rule that responds to dynamic changes (additions and deletions) by adding and deleting other elements")]
    [Domain(isAbstract: false, general: "GeneralRule")]
    public class DynamicRule : GeneralRule
    {
        /// <summary>
        /// Gets or sets the <see cref="Kalliope.Core.LeadRolePath"/> that defines the rule. The <see cref="DynamicRuleNodeState"/> of its nodes specifies the events and the actions of the rule
        /// </summary>
        [Description("The role path that defines the rule. The state of its nodes specifies the events and the actions of the rule")]
        [Property(name: "LeadRolePath", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public LeadRolePath LeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicRuleRequiresEventAndActionError"/>
        /// </summary>
        [Description("")]
        [Property(name: "RequiresEventAndActionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleRequiresEventAndActionError")]
        public DynamicRuleRequiresEventAndActionError RequiresEventAndActionError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicRuleNoDisjunctiveOrNegatedActionError"/>
        /// </summary>
        [Description("")]
        [Property(name: "NoDisjunctiveOrNegatedActionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleNoDisjunctiveOrNegatedActionError")]
        public DynamicRuleNoDisjunctiveOrNegatedActionError NoDisjunctiveOrNegatedActionError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicRuleDisjunctionRequiresPositiveEventError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DisjunctionRequiresPositiveEventError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleDisjunctionRequiresPositiveEventError")]
        public DynamicRuleDisjunctionRequiresPositiveEventError DisjunctionRequiresPositiveEventError { get; set; }
    }
}
