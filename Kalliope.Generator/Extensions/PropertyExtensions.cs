// -------------------------------------------------------------------------------------------------
// <copyright file="PropertyExtensions.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator
{
    using System;
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;

    /// <summary>
    /// Extension methods for a <see cref="PropertyInfo"/> that is a property of a class of the model. What a property means is
    /// defined by its <see cref="PropertyAttribute"/>, not by its C# type
    /// </summary>
    public static class PropertyExtensions
    {
        /// <summary>
        /// Queries the name of the property according to its <see cref="PropertyAttribute"/>
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The name
        /// </returns>
        public static string QueryName(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().Name;
        }

        /// <summary>
        /// Queries the name of the C# type of the value of the property, or of the items when it is a list
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The name of the type
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// Thrown when the <see cref="TypeKind"/> of the property is not supported
        /// </exception>
        public static string QueryTypeName(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            switch (attribute.TypeKind)
            {
                case TypeKind.Object:
                case TypeKind.Enumeration:
                    return attribute.TypeName;
                case TypeKind.Boolean:
                    return "bool";
                case TypeKind.String:
                    return "string";
                case TypeKind.Byte:
                    return "byte";
                case TypeKind.Char:
                    return "char";
                case TypeKind.Int16:
                    return "short";
                case TypeKind.Int32:
                    return "int";
                case TypeKind.Int64:
                    return "long";
                case TypeKind.SByte:
                    return "sbyte";
                case TypeKind.UInt16:
                    return "ushort";
                case TypeKind.UInt32:
                    return "uint";
                case TypeKind.UInt64:
                    return "ulong";
                case TypeKind.Single:
                    return "float";
                case TypeKind.Double:
                    return "double";
                case TypeKind.Obj:
                    return "object";
                default:
                    throw new NotSupportedException($"The {attribute.TypeKind} is not supported");
            }
        }

        /// <summary>
        /// Queries the name of the C# type of the property of the DTO, or of its items when it is a list. A DTO refers to an object by
        /// its unique identifier
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The name of the type
        /// </returns>
        public static string QueryDtoTypeName(this PropertyInfo property)
        {
            return property.QueryIsReference() ? "string" : property.QueryTypeName();
        }

        /// <summary>
        /// Queries the description of the property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The description, or an empty string when there is none
        /// </returns>
        public static string QueryDescription(this PropertyInfo property)
        {
            return property.GetCustomAttribute<DescriptionAttribute>()?.Description ?? string.Empty;
        }

        /// <summary>
        /// Queries the default value of the property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The default value
        /// </returns>
        public static string QueryDefaultValue(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().DefaultValue;
        }

        /// <summary>
        /// Queries the C# code of the <see cref="PropertyAttribute"/> of the property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The C# code, without the square brackets
        /// </returns>
        public static string QueryAttributeCode(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            return $"Property(name: \"{attribute.Name}\", aggregation: AggregationKind.{attribute.Aggregation}, multiplicity: \"{attribute.Multiplicity}\", "
                   + $"typeKind: TypeKind.{attribute.TypeKind}, defaultValue: \"{attribute.DefaultValue}\", typeName: \"{attribute.TypeName}\", "
                   + $"allowOverride: {attribute.AllowOverride.QueryLiteral()}, isOverride: {attribute.IsOverride.QueryLiteral()}, isDerived: {attribute.IsDerived.QueryLiteral()})";
        }

        /// <summary>
        /// Queries whether the property refers to other objects
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it refers to other objects, false when it contains a value
        /// </returns>
        public static bool QueryIsReference(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().TypeKind == TypeKind.Object;
        }

        /// <summary>
        /// Queries whether the property is a list
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it is a list
        /// </returns>
        public static bool QueryIsEnumerable(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().Multiplicity.Contains('*');
        }

        /// <summary>
        /// Queries whether the property contains the objects to which it refers
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it contains the objects
        /// </returns>
        public static bool QueryIsComposite(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().Aggregation == AggregationKind.Composite;
        }

        /// <summary>
        /// Queries whether the property is the unique identifier
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it is the unique identifier
        /// </returns>
        public static bool QueryIsIdentifier(this PropertyInfo property)
        {
            return property.QueryName() == "Id";
        }

        /// <summary>
        /// Queries whether the property refers to a <see cref="ModelError"/>
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it refers to a <see cref="ModelError"/>
        /// </returns>
        public static bool QueryIsModelError(this PropertyInfo property)
        {
            var type = property.PropertyType.GetGenericArguments().FirstOrDefault() ?? property.PropertyType;

            return typeof(ModelError).IsAssignableFrom(type);
        }

        /// <summary>
        /// Queries the modifiers of the property of the DTO
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The modifiers, separated by a space
        /// </returns>
        public static string QueryModifiers(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            return $"public{(attribute.AllowOverride ? " virtual" : string.Empty)}{(attribute.IsOverride ? " override" : string.Empty)}";
        }

        /// <summary>
        /// Queries whether the value of the property of the DTO is computed from its other properties
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it is computed
        /// </returns>
        public static bool QueryIsDerived(this PropertyInfo property)
        {
            return property.GetCustomAttribute<PropertyAttribute>().IsDerived;
        }

        /// <summary>
        /// Queries whether the property is calculated from the object graph
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it has a <see cref="CalculatedAttribute"/>
        /// </returns>
        public static bool QueryIsCalculated(this PropertyInfo property)
        {
            return property.GetCustomAttribute<CalculatedAttribute>() != null;
        }

        /// <summary>
        /// Queries the description of the calculation of the property
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The description, or an empty string when the property is not calculated
        /// </returns>
        public static string QueryCalculatedDescription(this PropertyInfo property)
        {
            return property.GetCustomAttribute<CalculatedAttribute>()?.Description ?? string.Empty;
        }

        /// <summary>
        /// Queries whether the property contains an enumeration literal and has a default value
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when it has a default value
        /// </returns>
        public static bool QueryIsEnumerationWithDefaultValue(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            return attribute.TypeKind == TypeKind.Enumeration && !string.IsNullOrEmpty(attribute.DefaultValue);
        }

        /// <summary>
        /// Queries whether the property is a boolean or an integer with a default value that differs from the one of C#
        /// </summary>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// true when the default value needs to be set
        /// </returns>
        public static bool QueryIsPrimitiveWithDefaultValue(this PropertyInfo property)
        {
            var attribute = property.GetCustomAttribute<PropertyAttribute>();

            return (attribute.TypeKind == TypeKind.Boolean || attribute.TypeKind == TypeKind.Int32)
                   && !string.IsNullOrEmpty(attribute.DefaultValue) && attribute.DefaultValue != "false" && attribute.DefaultValue != "0";
        }

        /// <summary>
        /// Queries the C# literal of a boolean
        /// </summary>
        /// <param name="value">
        /// The boolean
        /// </param>
        /// <returns>
        /// The literal
        /// </returns>
        private static string QueryLiteral(this bool value)
        {
            return value ? "true" : "false";
        }
    }
}
