// -------------------------------------------------------------------------------------------------
// <copyright file="HandlebarsHelpersTestFixture.cs" company="Starion Group S.A.">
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

namespace Kalliope.Generator.Tests
{
    using HandlebarsDotNet;

    using Kalliope.Core;
    using Kalliope.Generator.Helpers;

    using NUnit.Framework;

    /// <summary>
    /// Suite of tests for the <see cref="HandlebarsHelpers"/>
    /// </summary>
    [TestFixture]
    public class HandlebarsHelpersTestFixture
    {
        /// <summary>
        /// The <see cref="IHandlebars"/> environment in which the helpers are registered
        /// </summary>
        private IHandlebars handlebars;

        /// <summary>
        /// Creates the <see cref="IHandlebars"/> environment
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            var configuration = new HandlebarsConfiguration();
            configuration.Compatibility.RelaxedHelperNaming = true;

            this.handlebars = Handlebars.Create(configuration);
            this.handlebars.RegisterHelpers();
        }

        /// <summary>
        /// Verifies that a helper can be written, and be used in a condition, a list and another helper
        /// </summary>
        [Test]
        public void Verify_that_a_helper_can_be_used_in_each_place()
        {
            Assert.That(this.Render("{{Class.QueryGeneralization this}}", typeof(ObjectType)), Is.EqualTo("OrmNamedElement"));
            Assert.That(this.Render("{{#if (Class.QueryIsAbstract this)}}abstract{{else}}concrete{{/if}}", typeof(EntityType)), Is.EqualTo("concrete"));
            Assert.That(this.Render("{{#each (Class.QueryProperties this) as |property|}}{{String.LowerCaseFirstLetter (Property.QueryName property)}};{{/each}}", typeof(RoleText)), Does.Contain("roleIndex;"));
        }

        /// <summary>
        /// Verifies that an empty list is false in a condition
        /// </summary>
        [Test]
        public void Verify_that_an_empty_list_is_false()
        {
            Assert.That(this.Render("{{#if (Class.QueryAllReferenceProperties this)}}yes{{else}}no{{/if}}", typeof(RoleText)), Is.EqualTo("no"));
            Assert.That(this.Render("{{#if (Class.QueryAllReferenceProperties this)}}yes{{else}}no{{/if}}", typeof(ObjectType)), Is.EqualTo("yes"));
        }

        /// <summary>
        /// Verifies that a helper reports an argument that is missing, superfluous or of another type
        /// </summary>
        /// <param name="template">
        /// The template
        /// </param>
        [TestCase("{{Class.QueryGeneralization}}")]
        [TestCase("{{Class.QueryGeneralization this this}}")]
        [TestCase("{{Property.QueryName this}}")]
        public void Verify_that_an_incorrect_argument_is_reported(string template)
        {
            Assert.That(() => this.Render(template, typeof(ObjectType)), Throws.InstanceOf<HandlebarsException>().With.Message.Contains("must have exactly one argument"));
        }

        /// <summary>
        /// Renders a template
        /// </summary>
        /// <param name="template">
        /// The template
        /// </param>
        /// <param name="content">
        /// The content that is provided to the template
        /// </param>
        /// <returns>
        /// The rendered text
        /// </returns>
        private string Render(string template, object content)
        {
            return this.handlebars.Compile(template)(content);
        }
    }
}
