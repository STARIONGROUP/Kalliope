// -------------------------------------------------------------------------------------------------
// <copyright file="OrmModelLoaderTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.OO.Tests
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using Kalliope.OO.Generation;

    using Microsoft.Extensions.Logging;

    using Moq;

    using NUnit.Framework;

    public class OrmModelLoaderTestFixture
    {
        [SetUp]
        public void Setup()
        {
        }

        [TestCase("Bird Identification.orm", false)]
        [TestCase("IT Management data model.orm", false)]
        [TestCase("ORM_Lab1.orm", false)]
        [TestCase("ORM_Lab2.orm", false)]
        [TestCase("ORM_Lab3.orm", false)]
        [TestCase("ORM_Lab4.orm", false)]
        [TestCase("ORM_Lab7.orm", false)]
        [TestCase("ORM_Lab8.orm", false)]
        [TestCase("ReservationModel5.orm", false)]
        [TestCase("Talent.orm", false)]
        public void VerifyThatTestModelsCanBeLoaded(string modelName, bool throws)
        {
            var assemblyFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var ormFileName = Path.Combine(assemblyFolder, "Data", modelName);

            OrmRoot ormRoot = null;

            Assert.That(() => ormRoot = OrmModelLoader.Load(ormFileName), throws ? Throws.InstanceOf<NotSupportedException>() : Throws.Nothing);

            if (!throws)
            {
                Assert.That(ormRoot, Is.Not.Null);
            }
        }

        /// <summary>
        /// Verifies that a model is found when its identifier is not a GUID, as in the templates of NORMA
        /// </summary>
        [Test]
        public void Verify_that_a_model_with_another_kind_of_identifier_is_loaded()
        {
            var ormRoot = OrmModelLoader.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "NewModel.orm"));

            Assert.That(ormRoot?.Model?.Name, Is.EqualTo("NewModel"));
        }

        /// <summary>
        /// Verifies that content that is not supported is logged, or rejected when strict, and that it is skipped by default
        /// </summary>
        [Test]
        public void Verify_that_unsupported_content_is_logged_or_rejected()
        {
            var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"{Guid.NewGuid()}.orm");

            File.WriteAllText(path, "<ormRoot:ORM2 xmlns:orm=\"http://schemas.neumont.edu/ORM/2006-04/ORMCore\" xmlns:ormRoot=\"http://schemas.neumont.edu/ORM/2006-04/ORMRoot\"><orm:ORMModel id=\"_M\" Name=\"Model\"><orm:Unknown/></orm:ORMModel></ormRoot:ORM2>");

            try
            {
                var logger = new Mock<ILogger>();

                var loggerFactory = new Mock<ILoggerFactory>();
                loggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(logger.Object);

                Assert.That(OrmModelLoader.Load(path), Is.Not.Null);
                Assert.That(OrmModelLoader.Load(path, loggerFactory.Object, false), Is.Not.Null);
                Assert.That(logger.Invocations.Count(x => x.Method.Name == nameof(ILogger.Log) && x.Arguments[0].Equals(LogLevel.Warning)), Is.EqualTo(1));
                Assert.That(() => OrmModelLoader.Load(path, null, true), Throws.InstanceOf<NotSupportedException>());
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
