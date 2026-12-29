// -------------------------------------------------------------------------------------------------
// <copyright file="GeneralRule.cs" company="Starion Group S.A.">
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
    /// A rule that acts on <see cref="FactType"/>s and <see cref="ObjectType"/>s but is not owned by them
    /// </summary>
    [Description("A rule that acts on fact types and object types but is not owned by them")]
    [Domain(isAbstract: true, general: "OrmNamedElement")]
    [Container(typeName: "OrmModel", propertyName: "GeneralRules")]
    public abstract class GeneralRule : OrmNamedElement
    {
        /// <summary>
        /// Gets or sets the <see cref="GeneralRuleDuplicateNameError"/>
        /// </summary>
        [Description("")]
        [Property(name: "DuplicateNameError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "GeneralRuleDuplicateNameError")]
        public GeneralRuleDuplicateNameError DuplicateNameError { get; set; }
    }
}
