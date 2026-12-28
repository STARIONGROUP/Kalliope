// -------------------------------------------------------------------------------------------------
// <copyright file="QueryDerivationRule.cs" company="Starion Group S.A.">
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
    /// The formal derivation rule for a query
    /// </summary>
    [Description("Role path(s) defining a query")]
    [Domain(isAbstract: false, general: "OrmModelElement")]
    [Container(typeName: "QueryBase", propertyName: "QueryDerivationRule")]
    public class QueryDerivationRule : OrmModelElement
    {
        /// <summary>
        /// Gets or sets the role paths that populate the query
        /// </summary>
        [Description("The role paths that populate the query")]
        [Property(name: "QueryDerivationPath", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "QueryDerivationPath")]
        public QueryDerivationPath QueryDerivationPath { get; set; }
    }
}
