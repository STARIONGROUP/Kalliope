// -------------------------------------------------------------------------------------------------
// <copyright file="ObjectifiedInstanceRequiredError.cs" company="Starion Group S.A.">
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
    /// An instance an objectifying entity does not have an associated instance for the objectifed fact type
    /// </summary>
    [Description("Missing Objectified FactType Instance")]
    [Domain(isAbstract: false, general: "ModelError")]
    [Container(typeName: "ObjectTypeInstance", propertyName: "ObjectifiedInstanceRequiredError")]
    [ModelErrorReference("EntityTypeInstance", "ObjectTypeInstance", "ObjectifiedInstanceRequiredError")]
    [ModelErrorReference("EntityTypeSubtypeInstance", "ObjectTypeInstance", "ObjectifiedInstanceRequiredError")]
    public class ObjectifiedInstanceRequiredError : ModelError
    {
    }
}
