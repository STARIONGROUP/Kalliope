// -------------------------------------------------------------------------------------------------
// <copyright file="FactTypeInstance.cs" company="Starion Group S.A.">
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
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "FactType", propertyName: "FactTypeInstances")]
    public class FactTypeInstance : OrmModelElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FactTypeInstance"/> class
        /// </summary>
        public FactTypeInstance()
        {
            this.RoleInstances = new List<FactTypeRoleInstance>();
        }

        /// <summary>
        /// Gets or sets the role instances of this instance, one for each populated role of the fact type
        /// </summary>
        [Description("The role instances of this instance, one for each populated role of the fact type")]
        [Property(name: "RoleInstances", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "FactTypeRoleInstance")]
        public List<FactTypeRoleInstance> RoleInstances { get; set; }

        [Description("")]
        [Property(name: "Name", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.String, defaultValue: "", typeName: "")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="ObjectifyingInstanceRequiredError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ObjectifyingInstanceRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectifyingInstanceRequiredError")]
        public ObjectifyingInstanceRequiredError ObjectifyingInstanceRequiredError { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="TooFewFactTypeRoleInstancesError"/>
        /// </summary>
        [Description("")]
        [Property(name: "TooFewFactTypeRoleInstancesError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "TooFewFactTypeRoleInstancesError")]
        public TooFewFactTypeRoleInstancesError TooFewFactTypeRoleInstancesError { get; set; }

        /// <summary>
        /// Gets or sets the instance of the objectifying entity type that is associated with this instance
        /// </summary>
        [Description("The instance of the objectifying entity type that is associated with this instance")]
        [Property(name: "ObjectifyingInstance", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectTypeInstance")]
        [Calculated("The .orm file only contains the reference from the other side, in ObjectTypeInstance.ObjectifiedInstance")]
        public ObjectTypeInstance ObjectifyingInstance { get; set; }
    }
}
