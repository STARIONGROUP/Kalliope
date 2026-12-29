// -------------------------------------------------------------------------------------------------
// <copyright file="DynamicRuleNodeState.cs" company="Starion Group S.A.">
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
    /// Specifies how a node in the role path of a <see cref="DynamicRule"/> is used
    /// </summary>
    [Description("Specifies how a node in the role path of a DynamicRule is used")]
    public enum DynamicRuleNodeState
    {
        /// <summary>
        /// The node exists in the current state, so it is initial or added
        /// </summary>
        [Description("The node exists in the current state, so it is initial or added")]
        Current = 0,

        /// <summary>
        /// The node existed in the initial state and is not added
        /// </summary>
        [Description("The node existed in the initial state and is not added")]
        Initial = 1,

        /// <summary>
        /// The node did not exist in the initial state but exists in the current state
        /// </summary>
        [Description("The node did not exist in the initial state but exists in the current state")]
        Added = 2,

        /// <summary>
        /// The node existed in the initial state but was deleted
        /// </summary>
        [Description("The node existed in the initial state but was deleted")]
        Deleted = 3,

        /// <summary>
        /// Add this node to the current state
        /// </summary>
        [Description("Add this node to the current state")]
        Add = 4,

        /// <summary>
        /// Delete this node from the current state
        /// </summary>
        [Description("Delete this node from the current state")]
        Delete = 5
    }
}
