// -------------------------------------------------------------------------------------------------
// <copyright file="Assembler.cs" company="Starion Group S.A.">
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

namespace Kalliope.Dal
{
    using System;
    using System.Collections;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Reflection;

    using Kalliope.Common;
    using Kalliope.Core;
    using Kalliope.Dal.CalculatedProperties;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The purpose of the <see cref="Assembler"/> is to assemble a Kalliope POCO object graph from a
    /// list of data-transfer-objects
    /// </summary>
    public class Assembler : IAssembler
    {
        /// <summary>
        /// The <see cref="AggregationKind.Composite"/> properties of each class of the model
        /// </summary>
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> CompositeProperties = new ConcurrentDictionary<Type, PropertyInfo[]>();

        /// <summary>
        /// The <see cref="ILogger"/> used to log
        /// </summary>
        private readonly ILogger<Assembler> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="Assembler"/> class.
        /// </summary>
        public Assembler(ILoggerFactory loggerFactory = null)
        {
            this.logger = loggerFactory == null ? NullLogger<Assembler>.Instance : loggerFactory.CreateLogger<Assembler>();

            this.Cache = new ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>>();
        }

        /// <summary>
        /// Gets the Cache that contains all the <see cref="Core.ModelThing"/>s
        /// </summary>
        public ConcurrentDictionary<string, Lazy<Kalliope.Core.ModelThing>> Cache { get; private set; }

        /// <summary>
        /// Synchronize the Cache based on the provided <paramref name="dtos"/>
        /// </summary>
        /// <param name="dtos">
        /// the DTOs used to update the cache with
        /// </param>
        public void Synchronize(IEnumerable<Kalliope.DTO.ModelThing> dtos)
        {
            if (dtos == null)
            {
                throw new ArgumentNullException(nameof(dtos), $"The {nameof(dtos)} may not be null");
            }

            var sw = Stopwatch.StartNew();

            var deletedIdentifiers = new List<string>();

            // update all POCOs based on provided DTOs, the result is a list unique identifiers of objects that may be removed
            this.logger.LogDebug("Update Value properties of POCO and Removed deleted Reference Properties");
            foreach (var dto in dtos)
            {
                Lazy<Kalliope.Core.ModelThing> lazyPoco;
                if (this.Cache.TryGetValue(dto.Id, out lazyPoco))
                {
                    var poco = lazyPoco.Value;
                    var deletedPocos= poco.UpdateValueAndRemoveDeletedReferenceProperties(dto).ToList();
                    deletedPocos.RemoveAll(x => x == "");
                    deletedIdentifiers.AddRange(deletedPocos);
                }
            }
            this.logger.LogDebug("A total of {0} identifiers have been processed in {1} [ms] and ready to be deleted", deletedIdentifiers, sw.ElapsedMilliseconds);
            
            this.DeletePocos(deletedIdentifiers, new HashSet<string>(dtos.Select(x => x.Id)));

            sw.Restart();
            this.logger.LogDebug("Add new POCOs to dictionary based on DTOs");
            var modelThingFactory = new ModelThingFactory();
            var existingIdentifiers = this.Cache.Keys.ToList();
            var dtoIdentifiers = dtos.Select(x => x.Id).ToList();
            var newIdentifiers = dtoIdentifiers.Except(existingIdentifiers);
            foreach (var identifier in newIdentifiers)
            {
                var dto = dtos.Single(x => x.Id == identifier);
                var poco = modelThingFactory.Create(dto);
                this.Cache.AddOrUpdate(poco.Id, new Lazy<ModelThing>(() => poco), (key, oldValue) => oldValue);
                this.logger.LogTrace("{0}:{1} added to Cache", poco.GetType().Name, poco.Id);
            }
            this.logger.LogDebug("A total of {0} POCOs have been added to the Cache in {1} [ms]", newIdentifiers.Count(), sw.ElapsedMilliseconds);

            sw.Restart();
            this.logger.LogDebug("Update POCO reference properties");
            foreach (var dto in dtos)
            {
                Lazy<Kalliope.Core.ModelThing> lazyPoco;
                if (this.Cache.TryGetValue(dto.Id, out lazyPoco))
                {
                    var poco = lazyPoco.Value;
                    poco.UpdateReferenceProperties(dto, this.Cache);
                }
            }

            this.RemoveMovedPocos(new HashSet<string>(dtoIdentifiers));
            this.logger.LogDebug("POCO reference properties updated in {0} [ms]", sw.ElapsedMilliseconds);

            sw.Restart();
            this.logger.LogDebug("Handle calculated POCO properties");

            var calculatedPocoPropertyHandler = new CalculatedPocoPropertyHandler(this.Cache);
            calculatedPocoPropertyHandler.CalculateProperties();
            this.logger.LogDebug("Calculated POCO properties handled in {0} [ms]", sw.ElapsedMilliseconds);
        }

        /// <summary>
        /// Removes the POCOs that are contained by a synchronized POCO from their previous container, when that container is not
        /// synchronized itself and therefore still contains them
        /// </summary>
        /// <param name="dtoIdentifiers">
        /// The unique identifiers of the DTOs
        /// </param>
        /// <remarks>
        /// The previous container has the POCO in a property with the same name. A <see cref="ModelError"/> is not moved, as it is
        /// contained by every object that has the error, and neither is the <see cref="OrmModel"/>
        /// </remarks>
        private void RemoveMovedPocos(HashSet<string> dtoIdentifiers)
        {
            var pocos = this.Cache.Values.Select(x => x.Value).ToList();
            var otherPocos = pocos.Where(x => !dtoIdentifiers.Contains(x.Id)).ToList();

            if (otherPocos.Count == 0)
            {
                return;
            }

            var containedPocos = new HashSet<(string PropertyName, ModelThing Poco)>(
                pocos.Where(x => dtoIdentifiers.Contains(x.Id))
                    .SelectMany(x => QueryCompositeProperties(x), (poco, property) => (poco, property))
                    .SelectMany(x => QueryValues(x.poco, x.property), (x, value) => (x.property.Name, value))
                    .Where(x => !(x.value is ModelError) && !(x.value is OrmModel)));

            foreach (var poco in otherPocos)
            {
                foreach (var property in QueryCompositeProperties(poco))
                {
                    foreach (var movedPoco in QueryValues(poco, property).Where(x => containedPocos.Contains((property.Name, x))).ToList())
                    {
                        if (property.GetValue(poco) is IList list)
                        {
                            list.Remove(movedPoco);
                        }
                        else
                        {
                            property.SetValue(poco, null);
                        }

                        this.logger.LogTrace("{0} with identifier {1} was moved from {2}", movedPoco.GetType().Name, movedPoco.Id, poco.Id);
                    }
                }
            }
        }

        /// <summary>
        /// Deletes POCOs from the <see cref="Cache"/>, including the POCOs that they contain
        /// </summary>
        /// <param name="deletedIdentifiers">
        /// The unique identifiers of the POCOs that have been removed from their container
        /// </param>
        /// <param name="dtoIdentifiers">
        /// The unique identifiers of the DTOs. The POCOs with these identifiers are not deleted, as they have only been moved to
        /// another container
        /// </param>
        private void DeletePocos(IEnumerable<string> deletedIdentifiers, HashSet<string> dtoIdentifiers)
        {
            var handledIdentifiers = new HashSet<string>();
            var identifiersToDelete = new Queue<string>(deletedIdentifiers);

            while (identifiersToDelete.Count > 0)
            {
                var identifier = identifiersToDelete.Dequeue();

                if (dtoIdentifiers.Contains(identifier) || !handledIdentifiers.Add(identifier))
                {
                    continue;
                }

                if (this.Cache.TryRemove(identifier, out var lazyPoco))
                {
                    foreach (var containedPoco in QueryContainedPocos(lazyPoco.Value))
                    {
                        identifiersToDelete.Enqueue(containedPoco.Id);
                    }

                    this.logger.LogTrace("{0} with identifier {1} was deleted", lazyPoco.Value.GetType().Name, identifier);
                }
                else
                {
                    this.logger.LogWarning("The object with identifier {0} was not deleted as it could not be found in the cache", identifier);
                }
            }
        }

        /// <summary>
        /// Queries the POCOs that are contained by a POCO, which are the values of its <see cref="AggregationKind.Composite"/> properties
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Core.ModelThing"/> that is the container
        /// </param>
        /// <returns>
        /// The contained <see cref="Core.ModelThing"/>s
        /// </returns>
        private static IEnumerable<Kalliope.Core.ModelThing> QueryContainedPocos(Kalliope.Core.ModelThing poco)
        {
            return QueryCompositeProperties(poco).SelectMany(x => QueryValues(poco, x));
        }

        /// <summary>
        /// Queries the <see cref="AggregationKind.Composite"/> properties of a POCO
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Core.ModelThing"/>
        /// </param>
        /// <returns>
        /// The properties
        /// </returns>
        private static IEnumerable<PropertyInfo> QueryCompositeProperties(Kalliope.Core.ModelThing poco)
        {
            return CompositeProperties.GetOrAdd(poco.GetType(), type => type.GetProperties()
                .Where(x => x.GetCustomAttribute<PropertyAttribute>()?.Aggregation == AggregationKind.Composite)
                .ToArray());
        }

        /// <summary>
        /// Queries the POCOs in a property that has either a single value or a list
        /// </summary>
        /// <param name="poco">
        /// The <see cref="Core.ModelThing"/> that has the property
        /// </param>
        /// <param name="property">
        /// The property
        /// </param>
        /// <returns>
        /// The <see cref="Core.ModelThing"/>s, which are none when the property has no value
        /// </returns>
        private static IEnumerable<Kalliope.Core.ModelThing> QueryValues(Kalliope.Core.ModelThing poco, PropertyInfo property)
        {
            var value = property.GetValue(poco);

            if (value is Kalliope.Core.ModelThing containedPoco)
            {
                return new[] { containedPoco };
            }

            return value as IEnumerable<Kalliope.Core.ModelThing> ?? Enumerable.Empty<Kalliope.Core.ModelThing>();
        }
    }
}
