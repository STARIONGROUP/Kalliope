// -------------------------------------------------------------------------------------------------
// <copyright file="PathSameFactTypeRoleFollowsJoinError.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a PathSameFactTypeRoleFollowsJoinError
    /// </summary>
    /// <remarks>
    /// A role in a fact type was used without a join role entering that fact type, or a role from a single fact type was used multiple times without an intermediate join
    /// </remarks>
    [Container(typeName: "PathedRole", propertyName: "SameFactTypeRoleWithoutJoinError")]
    public partial class PathSameFactTypeRoleFollowsJoinError : ModelError
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathSameFactTypeRoleFollowsJoinError"/> class.
        /// </summary>
        public PathSameFactTypeRoleFollowsJoinError()
        {
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
