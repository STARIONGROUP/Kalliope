// -------------------------------------------------------------------------------------------------
// <copyright file="RoleInstance.cs" company="Starion Group S.A.">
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
    /// The use of an instance of an object type by a role, in an instance of an entity type or a fact type
    /// </summary>
    [Description("The use of an instance of an object type by a role, in an instance of an entity type or a fact type")]
    [Domain(isAbstract: true, general: "OrmModelElement")]
    [Container(typeName: "Role", propertyName: "RoleInstances")]
    public abstract class RoleInstance : OrmModelElement
    {
        /// <summary>
        /// Gets or sets the instance of the role player that is used by the role
        /// </summary>
        [Description("The instance of the role player that is used by the role")]
        [Property(name: "ObjectTypeInstance", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ObjectTypeInstance")]
        public ObjectTypeInstance ObjectTypeInstance { get; set; }

        /// <summary>
        /// Gets or sets the referenced <see cref="PopulationUniquenessError"/>
        /// </summary>
        [Description("The error that the role instances with the same value violate a uniqueness constraint")]
        [Property(name: "PopulationUniquenessError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "PopulationUniquenessError")]
        public PopulationUniquenessError PopulationUniquenessError { get; set; }
    }
}
