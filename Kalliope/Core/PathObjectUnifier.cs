// -------------------------------------------------------------------------------------------------
// <copyright file="PathObjectUnifier.cs" company="Starion Group S.A.">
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
    /// A unification indicating that pathed roles and path roots that are not naturally connected refer to the same object type
    /// </summary>
    [Description("A unification indicating that pathed roles and path roots that are not naturally connected refer to the same object type")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "LeadRolePath", propertyName: "ObjectUnifiers")]
    public class PathObjectUnifier : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathObjectUnifier"/> class
        /// </summary>
        public PathObjectUnifier()
        {
            this.PathedRoles = new List<PathedRole>();
            this.PathRoots = new List<RolePathObjectTypeRoot>();
        }

        /// <summary>
        /// Gets or sets the owned <see cref="PathObjectUnifierRequiresCompatibleObjectTypesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "CompatibilityError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathObjectUnifierRequiresCompatibleObjectTypesError")]
        public PathObjectUnifierRequiresCompatibleObjectTypesError CompatibilityError { get; set; }

        /// <summary>
        /// Gets or sets the pathed roles that are unified
        /// </summary>
        [Description("The pathed roles that are unified")]
        [Property(name: "PathedRoles", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "PathedRole")]
        public List<PathedRole> PathedRoles { get; set; }

        /// <summary>
        /// Gets or sets the path roots that are unified
        /// </summary>
        [Description("The path roots that are unified")]
        [Property(name: "PathRoots", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "RolePathObjectTypeRoot")]
        public List<RolePathObjectTypeRoot> PathRoots { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="ObjectUnifierMismatchedDynamicStateError"/>
        /// </summary>
        [Description("")]
        [Property(name: "MismatchedDynamicStateError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectUnifierMismatchedDynamicStateError")]
        public ObjectUnifierMismatchedDynamicStateError MismatchedDynamicStateError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="DynamicObjectAddPartialIdentifierError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DynamicObjectAddPartialIdentifierError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "DynamicObjectAddPartialIdentifierError")]
        public DynamicObjectAddPartialIdentifierError DynamicObjectAddPartialIdentifierError { get; set; }
    }
}
