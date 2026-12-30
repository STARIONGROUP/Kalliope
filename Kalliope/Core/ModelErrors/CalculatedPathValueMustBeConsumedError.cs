// -------------------------------------------------------------------------------------------------
// <copyright file="CalculatedPathValueMustBeConsumedError.cs" company="Starion Group S.A.">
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
    /// A calculated value in a role path must be consumed as a path condition, an input to another calculation, or a projection onto a path
    /// </summary>
    [Description("A path calculation must be consumed as a path condition, an input to another calculation, or as a projection from the path")]
    [Domain(isAbstract: false, general: "ModelError")]
    [Container(typeName: "CalculatedPathValue", propertyName: "ConsumptionRequiredError")]
    [ModelErrorReference("CalculatedValue", "CalculatedPathValue", "ConsumptionRequiredError")]
    public class CalculatedPathValueMustBeConsumedError : ModelError
    {
    }
}
