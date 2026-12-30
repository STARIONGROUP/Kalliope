// -------------------------------------------------------------------------------------------------
// <copyright file="ElementGrouping.cs" company="Starion Group S.A.">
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

namespace Kalliope.Core
{
    using System.Collections.Generic;

    using Kalliope.Common;

    /// <summary>
    /// User-defined and rule-based element groupings
    /// </summary>
    /// <remarks>
    /// A group of elements. A GroupType is associated with the Group to control the group contents
    /// </remarks>
    [Description("A group of elements. A GroupType is associated with the Group to control the group contents")]
    [Domain(isAbstract: false, general: "OrmNamedElement")]
    [Container("ElementGroupingSet", "Groupings")]
    public class ElementGrouping : OrmNamedElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ElementGrouping"/> class
        /// </summary>
        public ElementGrouping()
        {
            this.TypeCompliance = GroupingMembershipTypeCompliance.NotExcluded;
            this.Priority = 0;
            this.MembershipContradictionErrors = new List<ElementGroupingMembershipContradictionError>();
            this.GroupingTypes = new List<ElementGroupingType>();
            this.Elements = new List<ModelThing>();
            this.IncludedElements = new List<ModelThing>();
            this.ExcludedElements = new List<ModelThing>();
            this.ChildGroupings = new List<ElementGrouping>();
            this.IncludedChildGroupings = new List<ElementGrouping>();
            this.ExcludedChildGroupings = new List<ElementGrouping>();
        }

        /// <summary>
        /// Gets or sets the owned <see cref="Definition"/>
        /// </summary>
        [Description("")]
        [Property(name: "Definition", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Definition")]
        public Definition Definition { get; set; }

        /// <summary>
        /// Gets or sets the owned <see cref="Note"/>
        /// </summary>
        [Description("")]
        [Property(name: "Note", aggregation: AggregationKind.Composite, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "Note")]
        public Note Note { get; set; }

        /// <summary>
        /// Specify the level of GroupType compliance for elements in this group
        /// Not Excluded: Allow elements not explicitly excluded by a selected GroupType
        /// Approved by Some Type: Allow elements explicitly approved by at least one GroupType.
        /// Approved by All Types: Allow elements explicitly approved by all selected GroupTypes
        /// </summary>
        [Description("Specify the level of GroupType compliance for elements in this group. Not Excluded: Allow elements not explicitly excluded by a selected GroupType. by Some Type: Allow elements explicitly approved by at least one GroupType. Approved by All Types: Allow elements explicitly approved by all selected GroupTypes")]
        [Property(name: "TypeCompliance", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Enumeration, defaultValue: "NotExcluded", typeName: "GroupingMembershipTypeCompliance")]
        public GroupingMembershipTypeCompliance TypeCompliance { get; set; }

        /// <summary>
        /// Specify a priority relative to other Groups.
        /// If an element is included in two groups of the same type, the settings for the Group with the highest GroupPriority are given precedence
        /// </summary>
        [Description("Specify a priority relative to other Groups. If an element is included in two groups of the same type, the settings for the Group with the highest GroupPriority are given precedence")]
        [Property(name: "Priority", aggregation: AggregationKind.None, multiplicity: "1..1", typeKind: TypeKind.Int32, defaultValue: "0")]
        public int Priority { get; set; }

        /// <summary>
        /// Gets or sets the contained <see cref="ElementGroupingMembershipContradictionError"/>s
        /// </summary>
        [Description("")]
        [Property(name: "MembershipContradictionErrors", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGroupingMembershipContradictionError")]
        public List<ElementGroupingMembershipContradictionError> MembershipContradictionErrors { get; set; }

        /// <summary>
        /// Gets or sets the contained <see cref="ElementGroupingType"/>s
        /// </summary>
        [Description("")]
        [Property(name: "GroupingTypes", aggregation: AggregationKind.Composite, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGroupingType")]
        [Ignore("The types of a group are part of NORMA Pro and are not supported yet, see https://github.com/STARIONGROUP/Kalliope/issues/18")]
        public List<ElementGroupingType> GroupingTypes { get; set; }

        /// <summary>
        /// Gets or sets the elements that are referenced by the group: the <see cref="IncludedElements"/> and the <see cref="ExcludedElements"/>
        /// </summary>
        [Description("The elements that are included in and excluded from the group")]
        [Property(name: "Elements", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ModelThing")]
        public List<ModelThing> Elements { get; set; }

        /// <summary>
        /// Gets or sets the elements that are included in the group
        /// </summary>
        [Description("The elements that are included in the group")]
        [Property(name: "IncludedElements", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ModelThing")]
        public List<ModelThing> IncludedElements { get; set; }

        /// <summary>
        /// Gets or sets the elements that are explicitly excluded from the group
        /// </summary>
        [Description("The elements that are explicitly excluded from the group")]
        [Property(name: "ExcludedElements", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ModelThing")]
        public List<ModelThing> ExcludedElements { get; set; }

        /// <summary>
        /// Gets or sets the nested groups: the <see cref="IncludedChildGroupings"/> and the <see cref="ExcludedChildGroupings"/>
        /// </summary>
        [Description("The nested groups, both included and excluded")]
        [Property(name: "ChildGroupings", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGrouping")]
        public List<ElementGrouping> ChildGroupings { get; set; }

        /// <summary>
        /// Gets or sets the groups of which the contents are included in this group
        /// </summary>
        [Description("The groups of which the contents are included in this group")]
        [Property(name: "IncludedChildGroupings", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGrouping")]
        public List<ElementGrouping> IncludedChildGroupings { get; set; }

        /// <summary>
        /// Gets or sets the groups of which the contents are excluded from this group
        /// </summary>
        [Description("The groups of which the contents are excluded from this group")]
        [Property(name: "ExcludedChildGroupings", aggregation: AggregationKind.None, multiplicity: "0..*", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGrouping")]
        public List<ElementGrouping> ExcludedChildGroupings { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ElementGroupingDuplicateNameError"/> of a group that has the same name as another group
        /// </summary>
        [Description("The error of a group that has the same name as another group")]
        [Property(name: "DuplicateNameError", aggregation: AggregationKind.None, multiplicity: "0..1", typeKind: TypeKind.Object, defaultValue: "", typeName: "ElementGroupingDuplicateNameError")]
        public ElementGroupingDuplicateNameError DuplicateNameError { get; set; }
    }
}
