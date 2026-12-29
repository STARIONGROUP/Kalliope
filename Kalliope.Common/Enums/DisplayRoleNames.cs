// -------------------------------------------------------------------------------------------------
// <copyright file="DisplayRoleNames.cs" company="Starion Group S.A.">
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

namespace Kalliope.Common
{
    /// <summary>
    /// Determines whether RoleNameShapes will be drawn for the Roles in the <see cref="FactType"/>s on the <see cref="OrmDiagram"/>, or in the
    /// <see cref="FactType"/> represented by the <see cref="FactTypeShape"/>, using this enumeration, overriding the context setting
    /// </summary>
    [Description("Determines whether RoleNameShapes will be drawn for the Roles in the FactTypes on the diagram, or in the FactType represented by the FactTypeShape, using this enumeration, overriding the context setting")]
    public enum DisplayRoleNames
    {
        /// <summary>
        /// Use the context setting, either the global setting for a diagram or the setting of the diagram for a shape
        /// </summary>
        [Description("Use the context setting, either the global setting for a diagram or the setting of the diagram for a shape")]
        Default = 0,

        /// <summary>
        /// Always draw the RoleNameShapes
        /// </summary>
        [Description("Always draw the RoleNameShapes")]
        On = 1,

        /// <summary>
        /// Never draw the RoleNameShapes
        /// </summary>
        [Description("Never draw the RoleNameShapes")]
        Off = 2
    }
}
