// -------------------------------------------------------------------------------------------------
// <copyright file="ConstraintRoleSequenceJoinPath.cs" company="Starion Group S.A.">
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
    /// A Data Transfer Object that represents a ConstraintRoleSequenceJoinPath
    /// </summary>
    /// <remarks>
    /// A role path defining cross fact type relationships within a constraint role sequence
    /// </remarks>
    [Container(typeName: "ConstraintRoleSequence", propertyName: "JoinPath")]
    public partial class ConstraintRoleSequenceJoinPath : RolePathOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintRoleSequenceJoinPath"/> class.
        /// </summary>
        public ConstraintRoleSequenceJoinPath()
        {
            this.JoinPathProjections = new List<string>();
        }

        /// <summary>
        /// Gets or sets the unique identifier of the container
        /// </summary>
        public string Container { get; set; }

        /// <summary>
        /// Gets or sets a IsAutomatic
        /// </summary>
        [Description("")]
        [Property(name: "IsAutomatic", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Boolean, defaultValue: "false", typeName: "", allowOverride: false, isOverride: false, isDerived: false)]
        public bool IsAutomatic { get; set; }

        /// <summary>
        /// Gets or sets a list unique identifiers of the contained <see cref="ConstraintRoleSequenceJoinPathProjection"/> instances
        /// </summary>
        [Description("The projections of the role paths onto the constrained roles")]
        [Property(name: "JoinPathProjections", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ConstraintRoleSequenceJoinPathProjection", allowOverride: false, isOverride: false, isDerived: false)]
        public List<string> JoinPathProjections { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the contained <see cref="ConstraintRoleSequenceJoinPathRequiresProjectionError"/>
        /// </summary>
        [Description("")]
        [Property(name: "ProjectionRequiredError", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ConstraintRoleSequenceJoinPathRequiresProjectionError", allowOverride: false, isOverride: false, isDerived: false)]
        public string ProjectionRequiredError { get; set; }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
