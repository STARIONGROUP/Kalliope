// -------------------------------------------------------------------------------------------------
// <copyright file="JoinedPathRoleRequiresCompatibleRolePlayerError.cs" company="Starion Group S.A.">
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

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------

namespace Kalliope.DTO
{
    using System;
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// A Data Transfer Object that represents a JoinedPathRoleRequiresCompatibleRolePlayerError
    /// </summary>
    /// <remarks>
    /// A joined pathed roles must have a role player that is compatible with the join source, and a start role must be compatible with the root object type
    /// </remarks>
    [Container(typeName: "PathedRole", propertyName: "JoinCompatibilityError")]
    public partial class JoinedPathRoleRequiresCompatibleRolePlayerError : ModelError
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JoinedPathRoleRequiresCompatibleRolePlayerError"/> class.
        /// </summary>
        public JoinedPathRoleRequiresCompatibleRolePlayerError()
        {
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
