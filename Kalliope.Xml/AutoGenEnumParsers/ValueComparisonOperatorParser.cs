// -------------------------------------------------------------------------------------------------
// <copyright file="ValueComparisonOperatorParser.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Readers
{
    using Kalliope.Common;

    /// <summary>
    /// The purpose of the <see cref="ValueComparisonOperatorParser"/> is to convert the text of an .orm file to a <see cref="ValueComparisonOperator"/>
    /// </summary>
    public static class ValueComparisonOperatorParser
    {
        /// <summary>
        /// Converts the name of a literal to a <see cref="ValueComparisonOperator"/>. The length and one character of the text select the
        /// literal, so that the text is compared with as few names as possible
        /// </summary>
        /// <param name="value">
        /// The text to convert, which is case-sensitive
        /// </param>
        /// <param name="literal">
        /// The <see cref="ValueComparisonOperator"/>, or the default value when the text is not the name of a literal
        /// </param>
        /// <returns>
        /// true when the text is the name of a literal
        /// </returns>
        public static bool TryParse(string value, out ValueComparisonOperator literal)
        {
            if (value != null)
            {
                switch (value.Length)
                {
                    case 5:
                        if (value == "Equal")
                        {
                            literal = ValueComparisonOperator.Equal;
                            return true;
                        }

                        break;
                    case 8:
                        switch (value[0])
                        {
                            case 'L':
                                if (value == "LessThan")
                                {
                                    literal = ValueComparisonOperator.LessThan;
                                    return true;
                                }

                                break;
                            case 'N':
                                if (value == "NotEqual")
                                {
                                    literal = ValueComparisonOperator.NotEqual;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 9:
                        if (value == "Undefined")
                        {
                            literal = ValueComparisonOperator.Undefined;
                            return true;
                        }

                        break;
                    case 11:
                        if (value == "GreaterThan")
                        {
                            literal = ValueComparisonOperator.GreaterThan;
                            return true;
                        }

                        break;
                    case 15:
                        if (value == "LessThanOrEqual")
                        {
                            literal = ValueComparisonOperator.LessThanOrEqual;
                            return true;
                        }

                        break;
                    case 18:
                        if (value == "GreaterThanOrEqual")
                        {
                            literal = ValueComparisonOperator.GreaterThanOrEqual;
                            return true;
                        }

                        break;
                }
            }

            literal = default;
            return false;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
