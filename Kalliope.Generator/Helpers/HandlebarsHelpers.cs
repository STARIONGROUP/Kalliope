// -------------------------------------------------------------------------------------------------
// <copyright file="HandlebarsHelpers.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Helpers
{
    using System;
    using System.Reflection;

    using HandlebarsDotNet;

    /// <summary>
    /// Registers the helpers that the templates use. Each helper only calls the extension method with the same name, so that the logic
    /// can be used and tested without a template
    /// </summary>
    public static class HandlebarsHelpers
    {
        /// <summary>
        /// Registers all the helpers
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        public static void RegisterHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterClassHelpers();
            handlebars.RegisterPropertyHelpers();
            handlebars.RegisterEnumerationHelpers();
            handlebars.RegisterModelErrorHelpers();
            handlebars.RegisterStringHelpers();
        }

        /// <summary>
        /// Registers the helpers for a class of the model
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        private static void RegisterClassHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterQuery<Type>("Class.QueryIsAbstract", x => x.QueryIsAbstract());
            handlebars.RegisterQuery<Type>("Class.QueryGeneralization", x => x.QueryGeneralization());
            handlebars.RegisterQuery<Type>("Class.QueryDescription", x => x.QueryDescription());
            handlebars.RegisterQuery<Type>("Class.QueryContainers", x => x.QueryContainers());
            handlebars.RegisterQuery<Type>("Class.QueryIntroducesContainer", x => x.QueryIntroducesContainer());
            handlebars.RegisterQuery<Type>("Class.QueryAllProperties", x => x.QueryAllProperties());
            handlebars.RegisterQuery<Type>("Class.QueryProperties", x => x.QueryProperties());
            handlebars.RegisterQuery<Type>("Class.QueryAllValueProperties", x => x.QueryAllValueProperties());
            handlebars.RegisterQuery<Type>("Class.QueryAllReferenceProperties", x => x.QueryAllReferenceProperties());
            handlebars.RegisterQuery<Type>("Class.QueryAllCompositeProperties", x => x.QueryAllCompositeProperties());
        }

        /// <summary>
        /// Registers the helpers for a property of a class of the model
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        private static void RegisterPropertyHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryName", x => x.QueryName());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryTypeName", x => x.QueryTypeName());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryDtoTypeName", x => x.QueryDtoTypeName());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryDescription", x => x.QueryDescription());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryDefaultValue", x => x.QueryDefaultValue());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryAttributeCode", x => x.QueryAttributeCode());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsReference", x => x.QueryIsReference());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsEnumerable", x => x.QueryIsEnumerable());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsComposite", x => x.QueryIsComposite());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsIdentifier", x => x.QueryIsIdentifier());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsModelError", x => x.QueryIsModelError());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryModifiers", x => x.QueryModifiers());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsDerived", x => x.QueryIsDerived());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsCalculated", x => x.QueryIsCalculated());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryCalculatedDescription", x => x.QueryCalculatedDescription());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsEnumerationWithDefaultValue", x => x.QueryIsEnumerationWithDefaultValue());
            handlebars.RegisterQuery<PropertyInfo>("Property.QueryIsPrimitiveWithDefaultValue", x => x.QueryIsPrimitiveWithDefaultValue());
        }

        /// <summary>
        /// Registers the helpers for an enumeration of the model
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        private static void RegisterEnumerationHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterQuery<Type>("Enumeration.QueryLiteralLengthGroups", x => x.QueryLiteralLengthGroups());
        }

        /// <summary>
        /// Registers the helpers for a model error
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        private static void RegisterModelErrorHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterQuery<Type>("ModelError.QueryElementNames", x => x.QueryElementNames());
            handlebars.RegisterQuery<Type>("ModelError.QueryReferences", x => x.QueryReferences());
            handlebars.RegisterQuery<Type>("ModelError.QueryContainerElementNames", x => x.QueryContainerElementNames());
            handlebars.RegisterQuery<Type>("ModelError.QueryIntegerProperties", x => x.QueryIntegerProperties());
            handlebars.RegisterQuery<Type>("ModelError.QueryReferenceProperties", x => x.QueryReferenceProperties());
        }

        /// <summary>
        /// Registers the helpers for a text
        /// </summary>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        private static void RegisterStringHelpers(this IHandlebars handlebars)
        {
            handlebars.RegisterQuery<string>("String.LowerCaseFirstLetter", x => x.LowerCaseFirstLetter());
            handlebars.RegisterQuery<string>("String.EscapeCSharpKeyword", x => x.EscapeCSharpKeyword());
        }

        /// <summary>
        /// Registers a helper that returns the result of a query, so that it can be written and be used in a block such as #if and #each
        /// </summary>
        /// <typeparam name="T">
        /// The type of the argument of the helper
        /// </typeparam>
        /// <param name="handlebars">
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </param>
        /// <param name="name">
        /// The name of the helper
        /// </param>
        /// <param name="query">
        /// The query
        /// </param>
        private static void RegisterQuery<T>(this IHandlebars handlebars, string name, Func<T, object> query) where T : class
        {
            handlebars.RegisterHelper(name, (_, arguments) =>
            {
                if (arguments.Length != 1 || !(arguments[0] is T argument))
                {
                    throw new HandlebarsException($"The {name} helper must have exactly one argument, which is a {typeof(T).Name}");
                }

                return query(argument);
            });
        }
    }
}
