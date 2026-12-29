// -------------------------------------------------------------------------------------------------
// <copyright file="ReadingDirectionIndicatorDisplay.cs" company="Starion Group S.A.">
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
    /// Determines when a direction indicator is drawn by default for the readings on the <see cref="OrmDiagram"/>s of a model
    /// </summary>
    [Description("Determines when a direction indicator is drawn by default for the readings on the OrmDiagrams of a model")]
    public enum ReadingDirectionIndicatorDisplay
    {
        /// <summary>
        /// Display the indicator for reverse readings only
        /// </summary>
        [Description("Display the indicator for reverse readings only")]
        Reversed = 0,

        /// <summary>
        /// Display the indicator if the fact type is rotated, even if the reading order is top-down
        /// </summary>
        [Description("Display the indicator if the fact type is rotated, even if the reading order is top-down")]
        Rotated = 1,

        /// <summary>
        /// Always display a reading direction indicator
        /// </summary>
        [Description("Always display a reading direction indicator")]
        Always = 2
    }
}
