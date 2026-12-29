// -------------------------------------------------------------------------------------------------
// <copyright file="TrueLogicalDataType.cs" company="Starion Group S.A.">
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
    /// The value is always true. NORMA only uses this data type implicitly, for a unary fact type without negation. It is not written to a file
    /// </summary>
    [Description("The value is always true. NORMA only uses this data type implicitly, for a unary fact type without negation. It is not written to a file")]
    [Domain(isAbstract: false, general: "LogicalDataType")]
    public class TrueLogicalDataType : LogicalDataType
    {
    }
}
