// -------------------------------------------------------------------------------------------------
// <copyright file="UnaryValuePattern.cs" company="Starion Group S.A.">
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
    /// Specifies the negation, constraint and default value pattern of a unary <see cref="FactType"/>
    /// </summary>
    [Description("Specifies the negation, constraint and default value pattern of a unary FactType")]
    public enum UnaryValuePattern
    {
        /// <summary>
        /// This is not a unary fact type
        /// </summary>
        [Description("This is not a unary fact type")]
        NotUnary = 0,

        /// <summary>
        /// This is the negation of a unary fact type. The other values of the pattern are specified on the paired positive fact type
        /// </summary>
        [Description("This is the negation of a unary fact type. The other values of the pattern are specified on the paired positive fact type")]
        Negation = 1,

        /// <summary>
        /// The unary fact type can only represent a true or unknown state
        /// </summary>
        [Description("The unary fact type can only represent a true or unknown state")]
        OptionalWithoutNegation = 2,

        /// <summary>
        /// The unary fact type can only represent a true or unknown state. The default value is 'true'
        /// </summary>
        [Description("The unary fact type can only represent a true or unknown state. The default value is 'true'")]
        OptionalWithoutNegationDefaultTrue = 3,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states")]
        OptionalWithNegation = 4,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states. The default value is 'true'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states. The default value is 'true'")]
        OptionalWithNegationDefaultTrue = 5,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states. The default value is 'false'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true, false and unknown states. The default value is 'false'")]
        OptionalWithNegationDefaultFalse = 6,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states")]
        RequiredWithNegation = 7,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states. The default value is 'true'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states. The default value is 'true'")]
        RequiredWithNegationDefaultTrue = 8,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states. The default value is 'false'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states. The default value is 'false'")]
        RequiredWithNegationDefaultFalse = 9,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value")]
        DeonticRequiredWithNegation = 10,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value. The default value is 'true'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value. The default value is 'true'")]
        DeonticRequiredWithNegationDefaultTrue = 11,

        /// <summary>
        /// The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value. The default value is 'false'
        /// </summary>
        [Description("The unary fact type is paired with a unary fact type that negates it, to support true and false states. The user is obligated to provide a value. The default value is 'false'")]
        DeonticRequiredWithNegationDefaultFalse = 12
    }
}
