// -------------------------------------------------------------------------------------------------
// <copyright file="DomainModel.cs" company="Starion Group S.A.">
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
    /// Queries the classes and enumerations of the Kalliope model from which code is generated
    /// </summary>
    public static class DomainModel
    {
        /// <summary>
        /// Queries the classes of the model, which are the classes with a <see cref="DomainAttribute"/> and without an <see cref="IgnoreAttribute"/>
        /// </summary>
        /// <returns>
        /// The classes, ordered by name
        /// </returns>
        public static IReadOnlyList<Type> QueryClasses()
        {
            return typeof(OrmRoot).Assembly.GetTypes()
                .Where(x => x.GetCustomAttribute<DomainAttribute>(false) != null && x.GetCustomAttribute<IgnoreAttribute>(true) == null)
                .OrderBy(x => x.Name, StringComparer.InvariantCulture)
                .ToList();
        }

        /// <summary>
        /// Queries the classes of the model that are not abstract
        /// </summary>
        /// <returns>
        /// The classes, ordered by name
        /// </returns>
        public static IReadOnlyList<Type> QueryConcreteClasses()
        {
            return QueryClasses().Where(x => !x.QueryIsAbstract()).ToList();
        }

        /// <summary>
        /// Queries the model errors that can be read, which are the concrete classes with a <see cref="ModelErrorReferenceAttribute"/>
        /// </summary>
        /// <returns>
        /// The classes, ordered by name
        /// </returns>
        public static IReadOnlyList<Type> QueryModelErrors()
        {
            return QueryConcreteClasses().Where(x => x.GetCustomAttributes<ModelErrorReferenceAttribute>(false).Any()).ToList();
        }

        /// <summary>
        /// Queries the enumerations of the model. The enumerations that are only used by the attributes are not included
        /// </summary>
        /// <returns>
        /// The enumerations, ordered by name
        /// </returns>
        public static IReadOnlyList<Type> QueryEnumerations()
        {
            return typeof(ConstraintModality).Assembly.GetTypes()
                .Where(x => x.IsEnum && x.IsPublic)
                .Where(x => x != typeof(AggregationKind) && x != typeof(TypeKind))
                .OrderBy(x => x.Name, StringComparer.Ordinal)
                .ToList();
        }
    }
}
