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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.DTO
{
    using System;
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// A Data Transfer Object that represents a DynamicRule
    /// </summary>
    /// <remarks>
    /// A rule that responds to dynamic changes (additions and deletions) by adding and deleting other elements
    /// </remarks>
    public partial class DynamicRule : GeneralRule
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicRule"/> class.
        /// </summary>
        public DynamicRule()
        {
        }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicRuleDisjunctionRequiresPositiveEventError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DisjunctionRequiresPositiveEventError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleDisjunctionRequiresPositiveEventError", allowOverride: false, isOverride: false, isDerived: false)]
        public string DisjunctionRequiresPositiveEventError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that defines the rule. The state of its nodes specifies the events and the actions of the rule")]
        [Property(name: "LeadRolePath", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string LeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicRuleNoDisjunctiveOrNegatedActionError"/>
        /// </summary>
        [Description("")]
        [Property(name: "NoDisjunctiveOrNegatedActionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleNoDisjunctiveOrNegatedActionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string NoDisjunctiveOrNegatedActionError { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="DynamicRuleRequiresEventAndActionError"/>
        /// </summary>
        [Description("")]
        [Property(name: "RequiresEventAndActionError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicRuleRequiresEventAndActionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string RequiresEventAndActionError { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
