// -------------------------------------------------------------------------------------------------
// <copyright file="UnaryValuePatternParser.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="UnaryValuePatternParser"/> is to convert the text of an .orm file to a <see cref="UnaryValuePattern"/>
    /// </summary>
    public static class UnaryValuePatternParser
    {
        /// <summary>
        /// Converts the name of a literal to a <see cref="UnaryValuePattern"/>. The length and one character of the text select the
        /// literal, so that the text is compared with as few names as possible
        /// </summary>
        /// <param name="value">
        /// The text to convert, which is case-sensitive
        /// </param>
        /// <param name="literal">
        /// The <see cref="UnaryValuePattern"/>, or the default value when the text is not the name of a literal
        /// </param>
        /// <returns>
        /// true when the text is the name of a literal
        /// </returns>
        public static bool TryParse(string value, out UnaryValuePattern literal)
        {
            if (value != null)
            {
                switch (value.Length)
                {
                    case 8:
                        switch (value[1])
                        {
                            case 'o':
                                if (value == "NotUnary")
                                {
                                    literal = UnaryValuePattern.NotUnary;
                                    return true;
                                }

                                break;
                            case 'e':
                                if (value == "Negation")
                                {
                                    literal = UnaryValuePattern.Negation;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 20:
                        switch (value[0])
                        {
                            case 'O':
                                if (value == "OptionalWithNegation")
                                {
                                    literal = UnaryValuePattern.OptionalWithNegation;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "RequiredWithNegation")
                                {
                                    literal = UnaryValuePattern.RequiredWithNegation;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 23:
                        if (value == "OptionalWithoutNegation")
                        {
                            literal = UnaryValuePattern.OptionalWithoutNegation;
                            return true;
                        }

                        break;
                    case 27:
                        if (value == "DeonticRequiredWithNegation")
                        {
                            literal = UnaryValuePattern.DeonticRequiredWithNegation;
                            return true;
                        }

                        break;
                    case 31:
                        switch (value[0])
                        {
                            case 'O':
                                if (value == "OptionalWithNegationDefaultTrue")
                                {
                                    literal = UnaryValuePattern.OptionalWithNegationDefaultTrue;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "RequiredWithNegationDefaultTrue")
                                {
                                    literal = UnaryValuePattern.RequiredWithNegationDefaultTrue;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 32:
                        switch (value[0])
                        {
                            case 'O':
                                if (value == "OptionalWithNegationDefaultFalse")
                                {
                                    literal = UnaryValuePattern.OptionalWithNegationDefaultFalse;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "RequiredWithNegationDefaultFalse")
                                {
                                    literal = UnaryValuePattern.RequiredWithNegationDefaultFalse;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 34:
                        if (value == "OptionalWithoutNegationDefaultTrue")
                        {
                            literal = UnaryValuePattern.OptionalWithoutNegationDefaultTrue;
                            return true;
                        }

                        break;
                    case 38:
                        if (value == "DeonticRequiredWithNegationDefaultTrue")
                        {
                            literal = UnaryValuePattern.DeonticRequiredWithNegationDefaultTrue;
                            return true;
                        }

                        break;
                    case 39:
                        if (value == "DeonticRequiredWithNegationDefaultFalse")
                        {
                            literal = UnaryValuePattern.DeonticRequiredWithNegationDefaultFalse;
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
