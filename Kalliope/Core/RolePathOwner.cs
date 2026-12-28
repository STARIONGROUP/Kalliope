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

namespace Kalliope.Core
{
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// An abstract owner for one or more path objects.
    /// </summary>
    [Description("An abstract owner for one or more path objects")]
    [Domain(isAbstract: true, general: "OrmModelElement")]
    public abstract class RolePathOwner : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RolePathOwner"/> class
        /// </summary>
        protected RolePathOwner()
        {
            this.LeadRolePaths = new List<LeadRolePath>();
            this.Subqueries = new List<Subquery>();
            this.OwnedLeadRolePaths = new List<LeadRolePath>();
            this.SharedLeadRolePaths = new List<LeadRolePath>();
            this.OwnedSubqueries = new List<Subquery>();
            this.SharedSubqueries = new List<Subquery>();
        }

        /// <summary>
        /// Gets or sets the role paths that are used by this owner: the role paths that it owns and the ones that it shares with their owner
        /// </summary>
        [Description("The role paths that are used by this owner: the role paths that it owns and the ones that it shares with their owner")]
        [Property(name: "LeadRolePaths", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public List<LeadRolePath> LeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets the role paths that are owned by this owner
        /// </summary>
        [Description("The role paths that are owned by this owner")]
        [Property(name: "OwnedLeadRolePaths", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public List<LeadRolePath> OwnedLeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets the role paths that are owned by another role path owner and are also used by this owner
        /// </summary>
        [Description("The role paths that are owned by another role path owner and are also used by this owner")]
        [Property(name: "SharedLeadRolePaths", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public List<LeadRolePath> SharedLeadRolePaths { get; set; }

        /// <summary>
        /// Gets or sets the role path that is used by this owner, when it uses exactly one role path
        /// </summary>
        [Description("The role path that is used by this owner, when it uses exactly one role path")]
        [Property(name: "SingleLeadRolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public LeadRolePath SingleLeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets the role path that is owned by this owner, when it uses exactly one role path
        /// </summary>
        [Description("The role path that is owned by this owner, when it uses exactly one role path")]
        [Property(name: "SingleOwnedLeadRolePath", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "LeadRolePath")]
        public LeadRolePath SingleOwnedLeadRolePath { get; set; }

        /// <summary>
        /// Gets or sets the subqueries that are used by the role paths of this owner: the subqueries that it owns and the ones that it shares with their owner
        /// </summary>
        [Description("The subqueries that are used by the role paths of this owner: the subqueries that it owns and the ones that it shares with their owner")]
        [Property(name: "Subqueries", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery")]
        public List<Subquery> Subqueries { get; set; }

        /// <summary>
        /// Gets or sets the subqueries that are owned by this owner
        /// </summary>
        [Description("The subqueries that are owned by this owner")]
        [Property(name: "OwnedSubqueries", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery")]
        public List<Subquery> OwnedSubqueries { get; set; }

        /// <summary>
        /// Gets or sets the subqueries that are owned by another role path owner and are also used by this owner
        /// </summary>
        [Description("The subqueries that are owned by another role path owner and are also used by this owner")]
        [Property(name: "SharedSubqueries", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Subquery")]
        public List<Subquery> SharedSubqueries { get; set; }
    }
}
