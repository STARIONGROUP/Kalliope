// -------------------------------------------------------------------------------------------------
// <copyright file="CompatibleValueTypeInstanceValueError.cs" company="Starion Group S.A.">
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
    /// The value of an instance is not compatible with the data type of the corresponding value type
    /// </summary>
    [Description("Sample Population Value Invalid for DataType")]
    [Domain(isAbstract: false, general: "ModelError")]
    [Container(typeName: "ValueTypeInstance", propertyName: "CompatibleValueTypeInstanceValueError")]
    [ModelErrorReference("ValueTypeInstance", "ValueTypeInstance", "CompatibleValueTypeInstanceValueError")]
    public class CompatibleValueTypeInstanceValueError : ModelError
    {
    }
}
