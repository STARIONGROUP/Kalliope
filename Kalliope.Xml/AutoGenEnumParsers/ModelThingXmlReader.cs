// -------------------------------------------------------------------------------------------------
// <copyright file="ModelThingXmlReader.cs" company="Starion Group S.A.">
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
    using System.Xml;

    using Kalliope.Common;

    /// <summary>
    /// The part of the <see cref="ModelThingXmlReader"/> that reads the XML attributes that contain the name of an enumeration literal
    /// </summary>
    public abstract partial class ModelThingXmlReader
    {
        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="BinaryFactTypeReadingDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected BinaryFactTypeReadingDisplay ReadEnumAttribute(XmlReader reader, string name, BinaryFactTypeReadingDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (BinaryFactTypeReadingDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ConstraintDisplayPosition"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ConstraintDisplayPosition ReadEnumAttribute(XmlReader reader, string name, ConstraintDisplayPosition defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ConstraintDisplayPositionParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ConstraintModality"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ConstraintModality ReadEnumAttribute(XmlReader reader, string name, ConstraintModality defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ConstraintModalityParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="CustomBinaryFactTypeReadingDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected CustomBinaryFactTypeReadingDisplay ReadEnumAttribute(XmlReader reader, string name, CustomBinaryFactTypeReadingDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (CustomBinaryFactTypeReadingDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="CustomPropertyDataType"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected CustomPropertyDataType ReadEnumAttribute(XmlReader reader, string name, CustomPropertyDataType defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (CustomPropertyDataTypeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="CustomReadingDirectionIndicatorDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected CustomReadingDirectionIndicatorDisplay ReadEnumAttribute(XmlReader reader, string name, CustomReadingDirectionIndicatorDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (CustomReadingDirectionIndicatorDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DefaultValueState"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DefaultValueState ReadEnumAttribute(XmlReader reader, string name, DefaultValueState defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DefaultValueStateParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DerivationCompleteness"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DerivationCompleteness ReadEnumAttribute(XmlReader reader, string name, DerivationCompleteness defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DerivationCompletenessParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DerivationExpressionStorageType"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DerivationExpressionStorageType ReadEnumAttribute(XmlReader reader, string name, DerivationExpressionStorageType defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DerivationExpressionStorageTypeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DerivationStorage"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DerivationStorage ReadEnumAttribute(XmlReader reader, string name, DerivationStorage defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DerivationStorageParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DisplayOrientation"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DisplayOrientation ReadEnumAttribute(XmlReader reader, string name, DisplayOrientation defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DisplayOrientationParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DisplayRoleNames"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DisplayRoleNames ReadEnumAttribute(XmlReader reader, string name, DisplayRoleNames defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DisplayRoleNamesParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="DynamicRuleNodeState"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected DynamicRuleNodeState ReadEnumAttribute(XmlReader reader, string name, DynamicRuleNodeState defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (DynamicRuleNodeStateParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="EffectiveReferenceModeNamingChoice"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected EffectiveReferenceModeNamingChoice ReadEnumAttribute(XmlReader reader, string name, EffectiveReferenceModeNamingChoice defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (EffectiveReferenceModeNamingChoiceParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="GroupingMembershipTypeCompliance"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected GroupingMembershipTypeCompliance ReadEnumAttribute(XmlReader reader, string name, GroupingMembershipTypeCompliance defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (GroupingMembershipTypeComplianceParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="LogicalCombinationOperator"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected LogicalCombinationOperator ReadEnumAttribute(XmlReader reader, string name, LogicalCombinationOperator defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (LogicalCombinationOperatorParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ModelErrorState"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ModelErrorState ReadEnumAttribute(XmlReader reader, string name, ModelErrorState defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ModelErrorStateParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="Multiplicity"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected Multiplicity ReadEnumAttribute(XmlReader reader, string name, Multiplicity defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (MultiplicityParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="NameGeneratorCasingOption"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected NameGeneratorCasingOption ReadEnumAttribute(XmlReader reader, string name, NameGeneratorCasingOption defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (NameGeneratorCasingOptionParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="NameGeneratorSpacingFormat"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected NameGeneratorSpacingFormat ReadEnumAttribute(XmlReader reader, string name, NameGeneratorSpacingFormat defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (NameGeneratorSpacingFormatParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="NameGeneratorUninitializedBoolean"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected NameGeneratorUninitializedBoolean ReadEnumAttribute(XmlReader reader, string name, NameGeneratorUninitializedBoolean defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (NameGeneratorUninitializedBooleanParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ORMType"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ORMType ReadEnumAttribute(XmlReader reader, string name, ORMType defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ORMTypeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="PathedRolePurpose"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected PathedRolePurpose ReadEnumAttribute(XmlReader reader, string name, PathedRolePurpose defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (PathedRolePurposeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="RangeInclusion"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected RangeInclusion ReadEnumAttribute(XmlReader reader, string name, RangeInclusion defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (RangeInclusionParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ReadingDirectionIndicatorDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ReadingDirectionIndicatorDisplay ReadEnumAttribute(XmlReader reader, string name, ReadingDirectionIndicatorDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ReadingDirectionIndicatorDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ReferenceModeNamingChoice"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ReferenceModeNamingChoice ReadEnumAttribute(XmlReader reader, string name, ReferenceModeNamingChoice defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ReferenceModeNamingChoiceParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ReferenceModeType"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ReferenceModeType ReadEnumAttribute(XmlReader reader, string name, ReferenceModeType defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ReferenceModeTypeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="RelatedTypesDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected RelatedTypesDisplay ReadEnumAttribute(XmlReader reader, string name, RelatedTypesDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (RelatedTypesDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="RingConstraintType"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected RingConstraintType ReadEnumAttribute(XmlReader reader, string name, RingConstraintType defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (RingConstraintTypeParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="RoleMultiplicity"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected RoleMultiplicity ReadEnumAttribute(XmlReader reader, string name, RoleMultiplicity defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (RoleMultiplicityParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="RoleNameDisplay"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected RoleNameDisplay ReadEnumAttribute(XmlReader reader, string name, RoleNameDisplay defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (RoleNameDisplayParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="TargetKind"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected TargetKind ReadEnumAttribute(XmlReader reader, string name, TargetKind defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (TargetKindParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="UnaryValuePattern"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected UnaryValuePattern ReadEnumAttribute(XmlReader reader, string name, UnaryValuePattern defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (UnaryValuePatternParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }

        /// <summary>
        /// Reads an XML attribute that contains the name of a <see cref="ValueComparisonOperator"/>
        /// </summary>
        /// <param name="reader">
        /// The <see cref="XmlReader"/> that is positioned on the start of the element that has the attribute
        /// </param>
        /// <param name="name">
        /// The name of the XML attribute
        /// </param>
        /// <param name="defaultValue">
        /// The value to use when the element does not have the attribute, or when the value is not a literal of the enumeration
        /// and the <see cref="UnknownContentHandler"/> is not strict
        /// </param>
        /// <returns>
        /// The value of the XML attribute, or the default value
        /// </returns>
        protected ValueComparisonOperator ReadEnumAttribute(XmlReader reader, string name, ValueComparisonOperator defaultValue)
        {
            var value = reader.GetAttribute(name);

            if (value == null)
            {
                return defaultValue;
            }

            if (ValueComparisonOperatorParser.TryParse(value, out var literal))
            {
                return literal;
            }

            this.UnknownContentHandler.HandleAttributeValue(reader, name, value);

            return defaultValue;
        }
    }
}

// ------------------------------------------------------------------------------------------------
// --------THIS IS AN AUTOMATICALLY GENERATED FILE. ANY MANUAL CHANGES WILL BE OVERWRITTEN!--------
// ------------------------------------------------------------------------------------------------
