// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicActionRoleUndeclaredObjectError.cs" company="Starion Group S.A.">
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
    /// An object that is used by a fact type with an add or delete action in a dynamic rule must have the same action, or be declared in a node of the rule without an action
    /// </summary>
    [Description("Action Fact Type Object Undeclared")]
    [Domain(isAbstract: false, general: "ModelError")]
    [Container(typeName: "PathedRole", propertyName: "DynamicActionRoleUndeclaredObjectError")]
    [ModelErrorReference("PathedRole", "PathedRole", "DynamicActionRoleUndeclaredObjectError")]
    public class DynamicActionRoleUndeclaredObjectError : ModelError
    {
    }
}
