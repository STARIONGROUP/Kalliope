// -------------------------------------------------------------------------------------------------
// <copyright file="CustomBinaryFactTypeReadingDisplay.cs" company="Starion Group S.A.">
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
    /// Determines whether the reverse reading of a binary <see cref="FactType"/> is shown on an <see cref="OrmDiagram"/> or a <see cref="FactTypeShape"/>
    /// </summary>
    [Description("Determines whether the reverse reading of a binary fact type is shown on a diagram or a FactTypeShape")]
    public enum CustomBinaryFactTypeReadingDisplay
    {
        /// <summary>
        /// Use the context setting, either the global setting for a diagram or the setting of the diagram for a shape
        /// </summary>
        [Description("Use the context setting, either the global setting for a diagram or the setting of the diagram for a shape")]
        Default = 0,

        /// <summary>
        /// The reverse reading (if available) is shown with the forward reading for a binary fact type
        /// </summary>
        [Description("The reverse reading (if available) is shown with the forward reading for a binary fact type")]
        ShowReverseReading = 1,

        /// <summary>
        /// Only one reading is shown for a binary fact type
        /// </summary>
        [Description("Only one reading is shown for a binary fact type")]
        OnlyOneReading = 2
    }
}
