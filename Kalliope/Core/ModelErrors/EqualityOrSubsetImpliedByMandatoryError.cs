// -------------------------------------------------------------------------------------------------
// <copyright file="EqualityOrSubsetImpliedByMandatoryError.cs" company="Starion Group S.A.">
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
    using Kalliope.Common;

    /// <summary>
    /// Mandatory Constraint Implies Equality or Subset Constraint
    /// </summary>
    [Description("Mandatory Constraint Implies Equality or Subset Constraint")]
    [Domain(isAbstract: false, general: "ImplicationError")]
    [Container(typeName: "SetComparisonConstraint", propertyName: "EqualityOrSubsetImpliedByMandatoryError")]
    [ModelErrorElement("EqualityImpliedByMandatoryError")]
    [ModelErrorElement("SubsetConstraintImpliedByMandatoryConstraintsError")]
    [ModelErrorElement("EqualityConstraintImpliedByMandatoryConstraintsError")]
    [ModelErrorReference("EqualityConstraint", "SetComparisonConstraint", "EqualityOrSubsetImpliedByMandatoryError")]
    [ModelErrorReference("SubsetConstraint", "SetComparisonConstraint", "EqualityOrSubsetImpliedByMandatoryError")]
    public class EqualityOrSubsetImpliedByMandatoryError : ImplicationError
    {
    }
}
