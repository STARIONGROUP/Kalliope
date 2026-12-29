// -------------------------------------------------------------------------------------------------
// <copyright file="DefaultValueState.cs" company="Starion Group S.A.">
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
    /// Specifies how a default value is used
    /// </summary>
    [Description("Specifies how a default value is used")]
    public enum DefaultValueState
    {
        /// <summary>
        /// The default value is the DefaultValue property
        /// </summary>
        [Description("The default value is the DefaultValue property")]
        UseValue = 0,

        /// <summary>
        /// The default value is an empty value. The DefaultValue property is not set
        /// </summary>
        [Description("The default value is an empty value. The DefaultValue property is not set")]
        EmptyValue = 1,

        /// <summary>
        /// The default value that is in context, from the value type or an identifying role, is not used
        /// </summary>
        [Description("The default value that is in context, from the value type or an identifying role, is not used")]
        IgnoreContext = 2
    }
}
