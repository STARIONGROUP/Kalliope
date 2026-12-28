// -------------------------------------------------------------------------------------------------
// <copyright file="EntityTypeInstance.cs" company="Starion Group S.A.">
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

    [Description("")]
    [Domain(isAbstract: false, general: "ObjectTypeInstance")]
    [Container(typeName: "ObjectType", propertyName: "EntityTypeInstances")]
    public class EntityTypeInstance : ObjectTypeInstance
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityTypeInstance"/> class
        /// </summary>
        public EntityTypeInstance()
        {
            this.RoleInstances = new List<EntityTypeRoleInstance>();
            this.UnaryRoleInstances = new List<Role>();
        }

        /// <summary>
        /// Gets or sets the role instances that identify this instance, one for each populated role of the preferred identifier
        /// </summary>
        [Description("The role instances that identify this instance, one for each populated role of the preferred identifier")]
        [Property(name: "RoleInstances", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "EntityTypeRoleInstance")]
        public List<EntityTypeRoleInstance> RoleInstances { get; set; }

        /// <summary>
        /// Gets or sets the unary roles that are populated by this instance
        /// </summary>
        [Description("The unary roles that are populated by this instance")]
        [Property(name: "UnaryRoleInstances", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "Role")]
        public List<Role> UnaryRoleInstances { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="TooFewEntityTypeRoleInstancesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "TooFewEntityTypeRoleInstancesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "TooFewEntityTypeRoleInstancesError")]
        public TooFewEntityTypeRoleInstancesError TooFewEntityTypeRoleInstancesError { get; set; }
        
    }
}
