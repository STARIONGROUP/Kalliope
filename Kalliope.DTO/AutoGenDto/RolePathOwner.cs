// -------------------------------------------------------------------------------------------------
// <copyright file="RolePathOwner.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a RolePathOwner
    /// </summary>
    /// <remarks>
    /// An abstract owner for one or more path objects
    /// </remarks>
    public abstract partial class RolePathOwner : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathOwner"/> class.
        /// </summary>
        protected RolePathOwner()
        {
            this.LeadRolePaths = new List<string>();
            this.OwnedLeadRolePaths = new List<string>();
            this.OwnedSubqueries = new List<string>();
            this.SharedLeadRolePaths = new List<string>();
            this.SharedSubqueries = new List<string>();
            this.Subqueries = new List<string>();
        }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="LeadRolePath"/> instances
        /// </summary>
        [Description("The role paths that are used by this owner: the role paths that it owns and the ones that it shares with their owner")]
        [Property(name: "LeadRolePaths", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> LeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="LeadRolePath"/> instances
        /// </summary>
        [Description("The role paths that are owned by this owner")]
        [Property(name: "OwnedLeadRolePaths", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> OwnedLeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="Subquery"/> instances
        /// </summary>
        [Description("The subqueries that are owned by this owner")]
        [Property(name: "OwnedSubqueries", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> OwnedSubqueries { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="LeadRolePath"/> instances
        /// </summary>
        [Description("The role paths that are owned by another role path owner and are also used by this owner")]
        [Property(name: "SharedLeadRolePaths", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> SharedLeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="Subquery"/> instances
        /// </summary>
        [Description("The subqueries that are owned by another role path owner and are also used by this owner")]
        [Property(name: "SharedSubqueries", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> SharedSubqueries { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that is used by this owner, when it uses exactly one role path")]
        [Property(name: "SingleLeadRolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string SingleLeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the referenced <see cref="LeadRolePath"/>
        /// </summary>
        [Description("The role path that is owned by this owner, when it uses exactly one role path")]
        [Property(name: "SingleOwnedLeadRolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath", allowOverride: false, isOverride: false, isDerived: false)]
        public string SingleOwnedLeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the referenced <see cref="Subquery"/> instances
        /// </summary>
        [Description("The subqueries that are used by the role paths of this owner: the subqueries that it owns and the ones that it shares with their owner")]
        [Property(name: "Subqueries", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> Subqueries { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
