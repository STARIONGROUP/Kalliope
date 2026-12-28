// -------------------------------------------------------------------------------------------------
// <copyright file="DefaultValueTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Xml.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    using Kalliope.Dal;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests that verify that a property has the correct default value when the .orm file does not contain a value
    /// </summary>
    [TestFixture]
    public class DefaultValueTestFixture
    {
        /// <summary>
        /// Verifies that the properties of a new DTO have the same values as those of a new object of the model. The assembler
        /// copies the values of the DTO, so a different value in the DTO replaces the default value of the model
        /// </summary>
        [Test]
        public void Verify_that_the_default_values_of_the_DTOs_are_those_of_the_model()
        {
            var modelTypes = typeof(Core.ModelThing).Assembly.GetTypes().Where(x => x.IsPublic && !x.IsAbstract).ToDictionary(x => x.Name);
            var dtoTypes = typeof(DTO.ModelThing).Assembly.GetTypes().Where(x => typeof(DTO.ModelThing).IsAssignableFrom(x) && !x.IsAbstract).ToList();

            var differences = new List<string>();

            foreach (var dtoType in dtoTypes)
            {
                var modelType = modelTypes[dtoType.Name];
                var dto = Activator.CreateInstance(dtoType);
                var modelThing = Activator.CreateInstance(modelType);

                foreach (var property in dtoType.GetProperties().Where(x => x.CanWrite && (x.PropertyType.IsValueType || x.PropertyType == typeof(string))))
                {
                    var modelProperty = modelType.GetProperty(property.Name);

                    // a reference property is an identifier in the DTO, and the model has no property for the container
                    if (modelProperty?.PropertyType != property.PropertyType)
                    {
                        continue;
                    }

                    // an empty string and null both mean that there is no value
                    var actual = property.GetValue(dto) ?? string.Empty;
                    var expected = modelProperty.GetValue(modelThing) ?? string.Empty;

                    if (!actual.Equals(expected))
                    {
                        differences.Add($"{dtoType.Name}.{property.Name}: {actual} instead of {expected}");
                    }
                }
            }

            Assert.That(dtoTypes, Is.Not.Empty);
            Assert.That(differences, Is.Empty);
        }

        /// <summary>
        /// Verifies that the bounds of a cardinality range are read, and that a range without an upper bound is unbounded
        /// </summary>
        /// <param name="attributes">
        /// The XML attributes that contain the bounds
        /// </param>
        /// <param name="lowerBound">
        /// The expected lower bound
        /// </param>
        /// <param name="upperBound">
        /// The expected upper bound, which is -1 when the range is unbounded
        /// </param>
        [TestCase("From='1' To='10'", 1, 10)]
        [TestCase("From='0' To='0'", 0, 0)]
        [TestCase("From='1'", 1, -1)]
        [TestCase("From='0'", 0, -1)]
        public void Verify_that_the_bounds_of_a_cardinality_range_are_read(string attributes, int lowerBound, int upperBound)
        {
            var assembler = Read("<orm:ORMModel id='_M'><orm:Objects><orm:EntityType id='_E' Name='Person'><orm:CardinalityRestriction>"
                                 + $"<orm:CardinalityConstraint id='_C' Name='CardinalityConstraint1'><orm:Ranges><orm:CardinalityRange id='_R' {attributes}/></orm:Ranges></orm:CardinalityConstraint>"
                                 + "</orm:CardinalityRestriction></orm:EntityType></orm:Objects></orm:ORMModel>");

            var cardinalityRange = (Core.CardinalityRange)assembler.Cache["_R"].Value;

            Assert.That(cardinalityRange.LowerBound, Is.EqualTo(lowerBound));
            Assert.That(cardinalityRange.UpperBound, Is.EqualTo(upperBound));
        }

        /// <summary>
        /// Verifies that the settings of a name generator are read, and that it has the default settings of NORMA when the file
        /// does not contain them
        /// </summary>
        /// <param name="attributes">
        /// The XML attributes that contain the settings
        /// </param>
        /// <param name="automaticallyShortenNames">
        /// The expected value that specifies whether names are shortened
        /// </param>
        /// <param name="useTargetDefaultMaximum">
        /// The expected value that specifies whether the maximum length of the target is used
        /// </param>
        /// <param name="userDefinedMaximum">
        /// The expected maximum length
        /// </param>
        [TestCase("", true, true, 128)]
        [TestCase("AutomaticallyShortenNames='false' UseTargetDefaultMaximum='false' UserDefinedMaximum='64'", false, false, 64)]
        public void Verify_that_the_settings_of_a_name_generator_are_read(string attributes, bool automaticallyShortenNames, bool useTargetDefaultMaximum, int userDefinedMaximum)
        {
            var assembler = Read($"<orm:ORMModel id='_M'/><orm:NameGenerator id='_N' {attributes}/>");

            var nameGenerator = (Core.NameGenerator)assembler.Cache["_N"].Value;

            Assert.That(nameGenerator.AutomaticallyShortenNames, Is.EqualTo(automaticallyShortenNames));
            Assert.That(nameGenerator.UseTargetDefaultMaximum, Is.EqualTo(useTargetDefaultMaximum));
            Assert.That(nameGenerator.UserDefinedMaximum, Is.EqualTo(userDefinedMaximum));
        }

        /// <summary>
        /// Verifies that the setting to verbalize the default value of a custom property is read, and that it is true when the
        /// file does not contain it
        /// </summary>
        /// <param name="attribute">
        /// The XML attribute that contains the setting
        /// </param>
        /// <param name="expected">
        /// The expected value
        /// </param>
        [TestCase("", true)]
        [TestCase("verbalizeDefaultValue='true'", true)]
        [TestCase("verbalizeDefaultValue='false'", false)]
        public void Verify_that_verbalizeDefaultValue_is_read(string attribute, bool expected)
        {
            var assembler = Read("<orm:ORMModel id='_M'/><cp:CustomPropertyGroup id='_G' name='Group' isDefault='false'><cp:PropertyDefinitions>"
                                 + $"<cp:Definition id='_D' name='Property' category='Category' dataType='String' ORMTypes='EntityType' {attribute}/>"
                                 + "</cp:PropertyDefinitions></cp:CustomPropertyGroup>");

            var customPropertyDefinition = (CustomProperties.CustomPropertyDefinition)assembler.Cache["_D"].Value;

            Assert.That(customPropertyDefinition.VerbalizeDefaultValue, Is.EqualTo(expected));
        }

        /// <summary>
        /// Reads the content of an .orm file into an object graph
        /// </summary>
        /// <param name="content">
        /// The XML inside the root element
        /// </param>
        /// <returns>
        /// The <see cref="Assembler"/> that contains the object graph
        /// </returns>
        private static Assembler Read(string content)
        {
            var file = "<ormRoot:ORM2 xmlns:ormRoot='http://schemas.neumont.edu/ORM/2006-04/ORMRoot' xmlns:orm='http://schemas.neumont.edu/ORM/2006-04/ORMCore' xmlns:cp='http://schemas.neumont.edu/ORM/2007-11/CustomProperties'>"
                       + content
                       + "</ormRoot:ORM2>";

            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(file)))
            {
                var assembler = new Assembler();
                assembler.Synchronize(new OrmXmlReader { Strict = true }.Read(stream).ToList());

                return assembler;
            }
        }
    }
}
