// -------------------------------------------------------------------------------------------------
// <copyright file="ORMTypeParser.cs" company="Starion Group S.A.">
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
    /// The purpose of the <see cref="ORMTypeParser"/> is to convert the text of an .orm file to a <see cref="ORMType"/>
    /// </summary>
    public static class ORMTypeParser
    {
        /// <summary>
        /// Converts the name of a literal to a <see cref="ORMType"/>. The length and one character of the text select the
        /// literal, so that the text is compared with as few names as possible
        /// </summary>
        /// <param name="value">
        /// The text to convert, which is case-sensitive
        /// </param>
        /// <param name="literal">
        /// The <see cref="ORMType"/>, or the default value when the text is not the name of a literal
        /// </param>
        /// <returns>
        /// true when the text is the name of a literal
        /// </returns>
        public static bool TryParse(string value, out ORMType literal)
        {
            if (value != null)
            {
                switch (value.Length)
                {
                    case 4:
                        switch (value[0])
                        {
                            case 'N':
                                if (value == "None")
                                {
                                    literal = ORMType.None;
                                    return true;
                                }

                                break;
                            case 'R':
                                if (value == "Role")
                                {
                                    literal = ORMType.Role;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 5:
                        if (value == "Model")
                        {
                            literal = ORMType.Model;
                            return true;
                        }

                        break;
                    case 8:
                        if (value == "FactType")
                        {
                            literal = ORMType.FactType;
                            return true;
                        }

                        break;
                    case 9:
                        if (value == "ValueType")
                        {
                            literal = ORMType.ValueType;
                            return true;
                        }

                        break;
                    case 10:
                        switch (value[0])
                        {
                            case 'E':
                                if (value == "EntityType")
                                {
                                    literal = ORMType.EntityType;
                                    return true;
                                }

                                break;
                            case 'O':
                                if (value == "ORMDiagram")
                                {
                                    literal = ORMType.ORMDiagram;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 11:
                        if (value == "SubtypeFact")
                        {
                            literal = ORMType.SubtypeFact;
                            return true;
                        }

                        break;
                    case 14:
                        switch (value[0])
                        {
                            case 'R':
                                if (value == "RingConstraint")
                                {
                                    literal = ORMType.RingConstraint;
                                    return true;
                                }

                                break;
                            case 'A':
                                if (value == "AllConstraints")
                                {
                                    literal = ORMType.AllConstraints;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 15:
                        switch (value[0])
                        {
                            case 'V':
                                if (value == "ValueConstraint")
                                {
                                    literal = ORMType.ValueConstraint;
                                    return true;
                                }

                                break;
                            case 'E':
                                if (value == "ElementGrouping")
                                {
                                    literal = ORMType.ElementGrouping;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 16:
                        if (value == "SubsetConstraint")
                        {
                            literal = ORMType.SubsetConstraint;
                            return true;
                        }

                        break;
                    case 18:
                        if (value == "EqualityConstraint")
                        {
                            literal = ORMType.EqualityConstraint;
                            return true;
                        }

                        break;
                    case 19:
                        switch (value[0])
                        {
                            case 'F':
                                if (value == "FrequencyConstraint")
                                {
                                    literal = ORMType.FrequencyConstraint;
                                    return true;
                                }

                                break;
                            case 'M':
                                if (value == "MandatoryConstraint")
                                {
                                    literal = ORMType.MandatoryConstraint;
                                    return true;
                                }

                                break;
                            case 'E':
                                if (value == "ExclusionConstraint")
                                {
                                    literal = ORMType.ExclusionConstraint;
                                    return true;
                                }

                                break;
                        }

                        break;
                    case 20:
                        if (value == "UniquenessConstraint")
                        {
                            literal = ORMType.UniquenessConstraint;
                            return true;
                        }

                        break;
                    case 21:
                        if (value == "CardinalityConstraint")
                        {
                            literal = ORMType.CardinalityConstraint;
                            return true;
                        }

                        break;
                    case 25:
                        if (value == "ValueComparisonConstraint")
                        {
                            literal = ORMType.ValueComparisonConstraint;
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
