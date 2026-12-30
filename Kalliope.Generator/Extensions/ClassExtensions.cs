// -------------------------------------------------------------------------------------------------
// <copyright file="ClassExtensions.cs" company="Starion Group S.A.">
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
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;

    /// <summary>
    /// Extension methods for a <see cref="Type"/> that is a class of the model
    /// </summary>
    public static class ClassExtensions
    {
        /// <summary>
        /// Queries whether the class is abstract according to its <see cref="DomainAttribute"/>
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// true when the class is abstract
        /// </returns>
        public static bool QueryIsAbstract(this Type type)
        {
            return type.GetCustomAttribute<DomainAttribute>(false).IsAbstract;
        }

        /// <summary>
        /// Queries the name of the class from which the class is derived according to its <see cref="DomainAttribute"/>
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The name of the class, or an empty string when there is none
        /// </returns>
        public static string QueryGeneralization(this Type type)
        {
            return type.GetCustomAttribute<DomainAttribute>(false).General;
        }

        /// <summary>
        /// Queries the description of the class
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The description, or an empty string when there is none
        /// </returns>
        public static string QueryDescription(this Type type)
        {
            return type.GetCustomAttribute<DescriptionAttribute>(false)?.Description ?? string.Empty;
        }

        /// <summary>
        /// Queries the containers of the class. The containers that are defined on a super class are not included
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The <see cref="ContainerAttribute"/>s, ordered by the name of the container
        /// </returns>
        public static IReadOnlyList<ContainerAttribute> QueryContainers(this Type type)
        {
            return type.GetCustomAttributes<ContainerAttribute>(false)
                .OrderBy(x => x.TypeName, StringComparer.InvariantCulture)
                .ToList();
        }

        /// <summary>
        /// Queries whether the class has a container while its super classes have none, so that the class is the one that needs the
        /// property for the identifier of the container
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// true when only the class itself defines a container
        /// </returns>
        public static bool QueryIntroducesContainer(this Type type)
        {
            var containers = type.QueryContainers();

            return containers.Count > 0 && !type.GetCustomAttributes<ContainerAttribute>(true).Except(containers).Any();
        }

        /// <summary>
        /// Queries the properties of the class, including those of its super classes. A property without a <see cref="PropertyAttribute"/>
        /// or with an <see cref="IgnoreAttribute"/> is not included
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryAllProperties(this Type type)
        {
            return type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(x => x.GetCustomAttribute<PropertyAttribute>() != null && x.GetCustomAttribute<IgnoreAttribute>() == null)
                .OrderBy(x => x.Name, StringComparer.InvariantCulture)
                .ToList();
        }

        /// <summary>
        /// Queries the properties that the class itself declares
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryProperties(this Type type)
        {
            return type.QueryAllProperties().Where(x => x.DeclaringType == type).ToList();
        }

        /// <summary>
        /// Queries the properties that contain a value, including those of the super classes
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryAllValueProperties(this Type type)
        {
            return type.QueryAllProperties().Where(x => !x.QueryIsReference()).ToList();
        }

        /// <summary>
        /// Queries the properties that refer to other objects, including those of the super classes
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryAllReferenceProperties(this Type type)
        {
            return type.QueryAllProperties().Where(x => x.QueryIsReference()).ToList();
        }

        /// <summary>
        /// Queries the properties that contain other objects, including those of the super classes
        /// </summary>
        /// <param name="type">
        /// The class
        /// </param>
        /// <returns>
        /// The properties, ordered by name
        /// </returns>
        public static IReadOnlyList<PropertyInfo> QueryAllCompositeProperties(this Type type)
        {
            return type.QueryAllReferenceProperties().Where(x => x.QueryIsComposite()).ToList();
        }
    }
}
