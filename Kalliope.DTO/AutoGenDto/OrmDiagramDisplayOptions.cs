// -------------------------------------------------------------------------------------------------
// <copyright file="OrmDiagramDisplayOptions.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a OrmDiagramDisplayOptions
    /// </summary>
    /// <remarks>
    /// The display options for the shapes on all ORM diagrams of a model. A diagram, or a shape on it, can override them
    /// </remarks>
    public partial class OrmDiagramDisplayOptions : DisplaySetting
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrmDiagramDisplayOptions"/> class.
        /// </summary>
        public OrmDiagramDisplayOptions()
        {
            this.DisplayReadingDirection = ReadingDirectionIndicatorDisplay.Reversed;
            this.DisplayReverseReadings = BinaryFactTypeReadingDisplay.ShowReverseReading;
            this.DisplayRoleNames = RoleNameDisplay.On;
        }

        /// <summary>
        /// Gets or sets a DisplayReadingDirection
        /// </summary>
        [Description("Determines when the reading direction is shown by default with an indicator on ORM diagrams")]
        [Property(name: "DisplayReadingDirection", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "Reversed", typeName: "ReadingDirectionIndicatorDisplay", allowOverride: false, isOverride: false, isDerived: false)]
        public ReadingDirectionIndicatorDisplay DisplayReadingDirection { get; set; }

        /// <summary>
        /// Gets or sets a DisplayReverseReadings
        /// </summary>
        [Description("Determines whether reverse readings are shown by default on ORM diagrams")]
        [Property(name: "DisplayReverseReadings", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "ShowReverseReading", typeName: "BinaryFactTypeReadingDisplay", allowOverride: false, isOverride: false, isDerived: false)]
        public BinaryFactTypeReadingDisplay DisplayReverseReadings { get; set; }

        /// <summary>
        /// Gets or sets a DisplayRoleNames
        /// </summary>
        [Description("Determines whether role names are shown by default on ORM diagrams")]
        [Property(name: "DisplayRoleNames", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "On", typeName: "RoleNameDisplay", allowOverride: false, isOverride: false, isDerived: false)]
        public RoleNameDisplay DisplayRoleNames { get; set; }

        /// <summary>
        /// Gets or sets a HideNewShapeRefMode
        /// </summary>
        [Description("A value indicating whether the reference mode is hidden in new object type shapes")]
        [Property(name: "HideNewShapeRefMode", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool HideNewShapeRefMode { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
