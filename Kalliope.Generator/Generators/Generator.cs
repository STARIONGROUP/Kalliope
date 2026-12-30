// -------------------------------------------------------------------------------------------------
// <copyright file="Generator.cs" company="Starion Group S.A.">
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
    using System.IO;
    using System.Linq;
    using System.Text;

    using HandlebarsDotNet;

    using Kalliope.Generator.Helpers;

    using Microsoft.CodeAnalysis;
    using Microsoft.CodeAnalysis.CSharp;
    using Microsoft.CodeAnalysis.Formatting;

    /// <summary>
    /// Abstract superclass from which all generators should derive
    /// </summary>
    public abstract class Generator
    {
        /// <summary>
        /// The <see cref="IHandlebars"/> environment with the helpers that the templates use
        /// </summary>
        private readonly IHandlebars handlebars;

        /// <summary>
        /// The compiled templates, by name
        /// </summary>
        private readonly Dictionary<string, HandlebarsTemplate<object, object>> templates = new Dictionary<string, HandlebarsTemplate<object, object>>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Generator"/> class.
        /// </summary>
        protected Generator()
        {
            var configuration = new HandlebarsConfiguration
            {
                // the output is C#, in which characters such as < and " may not be escaped
                NoEscape = true,

                // a name that does not exist is a mistake in a template
                ThrowOnUnresolvedBindingExpression = true
            };

            // the names of the helpers contain a dot
            configuration.Compatibility.RelaxedHelperNaming = true;

            this.handlebars = Handlebars.Create(configuration);
            this.handlebars.RegisterHelpers();
        }

        /// <summary>
        /// Loads the templates used by the generator
        /// </summary>
        public abstract void LoadTemplates();

        /// <summary>
        /// Generate the source code
        /// </summary>
        /// <param name="outputDirectory">
        /// The output Directory where the source code files will be generated
        /// </param>
        public virtual void Generate(DirectoryInfo outputDirectory)
        {
            if (!this.templates.Any())
            {
                throw new InvalidOperationException("The templates need to be loaded before the Generate method can be invoked");
            }
            
            if (!outputDirectory.Exists)
            {
                throw new DirectoryNotFoundException($"The directory with path: {outputDirectory.FullName} does not exist.");
            }

            foreach (var fileInfo in outputDirectory.EnumerateFiles())
            {
                fileInfo.Delete();
            }
        }
        
        /// <summary>
        /// Loads and compiles a template
        /// </summary>
        /// <param name="name">
        /// The name of the template excluding the extension
        /// </param>
        protected void LoadTemplate(string name)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Templates", $"{name}.hbs");

            this.templates.Add(name, this.handlebars.Compile(File.ReadAllText(path)));
        }

        /// <summary>
        /// Renders a template
        /// </summary>
        /// <param name="templateName">
        /// The name of the template
        /// </param>
        /// <param name="content">
        /// The content that is provided to the template
        /// </param>
        /// <returns>
        /// returns the generated code
        /// </returns>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when the template has not been loaded
        /// </exception>
        protected string Render(string templateName, object content)
        {
            if (!this.templates.TryGetValue(templateName, out var template))
            {
                throw new KeyNotFoundException($"The template {templateName} has not been loaded");
            }

            return this.CodeCleanup(RemoveRedundantEmptyLines(template(content)));
        }

        /// <summary>
        /// Writes the generated code to a file
        /// </summary>
        /// <param name="outputDirectory">
        /// The directory in which the file is created
        /// </param>
        /// <param name="fileName">
        /// The name of the file
        /// </param>
        /// <param name="code">
        /// The generated code
        /// </param>
        protected static void Write(DirectoryInfo outputDirectory, string fileName, string code)
        {
            File.WriteAllText(Path.Combine(outputDirectory.FullName, fileName), code, Encoding.UTF8);
        }

        /// <summary>
        /// Removes the empty lines that a template leaves where a block is not rendered or is the last one: an empty line that is followed
        /// by another empty line, or by a line with a closing brace
        /// </summary>
        /// <param name="code">
        /// The code from which the empty lines are removed
        /// </param>
        /// <returns>
        /// The code without redundant empty lines, in which each line ends with a line feed
        /// </returns>
        private static string RemoveRedundantEmptyLines(string code)
        {
            var lines = StringNormalization.NormalizeLineEndings(code).Split('\n');
            var stringBuilder = new StringBuilder();

            // the text after the last line feed is not a line
            for (var i = 0; i < lines.Length - 1; i++)
            {
                if (lines[i] == string.Empty && (lines[i + 1] == string.Empty || lines[i + 1].Contains('}')))
                {
                    continue;
                }

                stringBuilder.Append(lines[i]).Append('\n');
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// perform code cleanup
        /// </summary>
        /// <param name="generatedCode">
        /// The generated code that needs to be cleaned
        /// </param>
        /// <returns>
        /// cleaned up code
        /// </returns>
        protected virtual string CodeCleanup(string generatedCode)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(generatedCode);

            generatedCode = generatedCode.Replace("&nbsp;", " ", StringComparison.OrdinalIgnoreCase);
            var workspace = new AdhocWorkspace();
            var syntaxTree = CSharpSyntaxTree.ParseText(generatedCode);
            var root = syntaxTree.GetRoot();
            var formattedSyntaxNode = Formatter.Format(root, workspace);
            generatedCode = formattedSyntaxNode.SyntaxTree.GetText().ToString();

            return generatedCode;
        }
    }
}
