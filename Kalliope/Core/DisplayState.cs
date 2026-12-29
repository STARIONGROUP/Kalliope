// -------------------------------------------------------------------------------------------------
// <copyright file="DisplayState.cs" company="Starion Group S.A.">
//
//   Copyright 2023 Starion Group S.A.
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
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// Container for display options global to this file.
    /// </summary>
    [Description("Container for display options global to this file.")]
    [Domain(isAbstract: false, general: "ModelThing")]
    public class DisplayState : ModelThing
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayState"/> class
        /// </summary>
        public DisplayState()
        {
            this.DisplaySettings = new List<DisplaySetting>();
        }

        /// <summary>
        /// Gets or sets the referenced Model
        /// </summary>
        [Description("")]
        [Property(name: "Model", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "OrmModel")]
        public OrmModel Model { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DisplaySetting"/>s that contain the display options for the model
        /// </summary>
        [Description("The display options for the model, such as the options for its ORM diagrams")]
        [Property(name: "DisplaySettings", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "DisplaySetting")]
        public List<DisplaySetting> DisplaySettings { get; set; }
    }
}
