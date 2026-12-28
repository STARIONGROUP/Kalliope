// -------------------------------------------------------------------------------------------------
// <copyright file="PathSource.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Readers
{
    using Kalliope.DTO;

    /// <summary>
    /// The node of a role path, or the calculated or constant value, that provides the value for a projection or an input
    /// </summary>
    internal sealed class PathSource
    {
        /// <summary>
        /// Gets or sets the unique identifier of the <see cref="RolePathObjectTypeRoot"/>, which is null when the source is something else
        /// </summary>
        internal string PathRoot { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the <see cref="DTO.PathedRole"/>, which is null when the source is something else
        /// </summary>
        internal string PathedRole { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the <see cref="CalculatedPathValue"/>, which is null when the source is something else
        /// </summary>
        internal string CalculatedValue { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the <see cref="PathConstant"/>, which is null when the source is something else
        /// </summary>
        internal string Constant { get; set; }
    }
}
