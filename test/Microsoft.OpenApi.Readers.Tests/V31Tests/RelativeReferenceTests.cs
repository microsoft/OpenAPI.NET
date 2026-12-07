using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Microsoft.OpenApi.Reader;
using Xunit;

namespace Microsoft.OpenApi.Readers.Tests.V31Tests
{
    public class RelativeReferenceTests
    {
        private const string SampleFolderPath = "V31Tests/ReferenceSamples";

        [Fact]
        public async Task ParseInlineLocalReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "inlineLocalReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schemaType = actual.Paths["/item"].Operations[HttpMethod.Get].Parameters[0].Schema.Type;

            // Assert
            Assert.Equal(JsonSchemaType.Number, schemaType);
        }

        [Fact]
        public async Task ParseInlineExternalReferenceWorks()
        {
            // Arrange
            var expected = new JsonArray
            {
                new JsonObject
                {
                    ["name"] = "thing",
                    ["description"] = "a thing"
                }
            };

            var path = Path.Join(Directory.GetCurrentDirectory(), SampleFolderPath);

            var settings = new OpenApiReaderSettings
            {
                LoadExternalRefs = true,
                BaseUrl = new(path),
            };
            settings.AddYamlReader();

            // Act
            var actual = (await OpenApiDocument.LoadAsync(Path.Join(SampleFolderPath, "inlineExternalReference.yaml"), settings, token: TestContext.Current.CancellationToken)).Document;
            var exampleValue = actual.Paths["/items"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Examples["item-list"].Value;

            // Assert
            Assert.NotNull(exampleValue);
            Assert.IsType<JsonArray>(exampleValue);
            Assert.Equal(expected.ToJsonString(), exampleValue.ToJsonString());
        }

        [Fact]
        public async Task ParseComponentExternalReferenceWorks()
        {
            // Arrange
            var path = Path.Join(Directory.GetCurrentDirectory(), SampleFolderPath);
            var settings = new OpenApiReaderSettings
            {
                LoadExternalRefs = true,
                BaseUrl = new(path),
            };
            settings.AddYamlReader();

            // Act
            var actual = (await OpenApiDocument.LoadAsync(Path.Join(SampleFolderPath, "componentExternalReference.yaml"), settings, token: TestContext.Current.CancellationToken)).Document;
            var securitySchemeValue = actual.Components.SecuritySchemes["customapikey"];

            // Assert
            Assert.Equal("x-api-key", securitySchemeValue.Name);
        }

        [Fact]
        public async Task ParseRootInlineJsonSchemaReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "rootInlineSchemaReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Paths["/item"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
        }

        [Fact]
        public async Task ParseSubschemaInlineJsonSchemaReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "subschemaInlineSchemaReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Paths["/items"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema.Items;

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
        }

        [Fact]
        public async Task ParseRootComponentJsonSchemaReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "rootComponentSchemaReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Components.Schemas["specialitem"];

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
            Assert.Equal("Item", schema.Title);
        }

        [Fact]
        public async Task ParseSubschemaComponentJsonSchemaReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "subschemaComponentSchemaReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Components.Schemas["items"].Items;

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
        }

        [Fact]
        public async Task ParseInternalComponentSubschemaJsonSchemaReferenceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "internalComponentsSubschemaReference.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var addressSchema = actual.Paths["/person/{id}/address"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;
            var itemsSchema = actual.Paths["/human"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

            // Assert
            Assert.Equal(JsonSchemaType.Object, addressSchema.Type);
            Assert.Equal(JsonSchemaType.Integer, itemsSchema.Type);
        }

        [Fact]
        public async Task ParseExternalComponentSubschemaJsonSchemaReferenceWorks()
        {
            // Arrange
            var path = Path.Join(Directory.GetCurrentDirectory(), SampleFolderPath);
            var settings = new OpenApiReaderSettings
            {
                LoadExternalRefs = true,
                BaseUrl = new(path),
            };
            settings.AddYamlReader();

            // Act
            var actual = (await OpenApiDocument.LoadAsync(Path.Join(SampleFolderPath, "externalComponentSubschemaReference.yaml"), settings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Paths["/person/{id}"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
        }

        [Fact]
        public async Task ParseExternalInlineSubschemaUsingAnchorWorks()
        {
            var tempDirectory = Path.Join(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);

            var rootPath = Path.Join(tempDirectory, "root.yaml");
            var externalPath = Path.Join(tempDirectory, "OAS-schemas.yaml");

            await File.WriteAllTextAsync(rootPath,
            @"openapi: 3.1.0
info:
  title: T
  version: 1.0.0
paths:
  /person/{id}:
    get:
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                $ref: 'OAS-schemas.yaml#address'
", TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(externalPath,
            @"
openapi: 3.1.0
info:
  title: OpenAPI document containing reusable components
  version: 1.0.0
components:
  schemas:
    person:
      type: object
      properties:
        address:
          $anchor: address
          type: object
", TestContext.Current.CancellationToken);

            try
            {
                var settings = new OpenApiReaderSettings
                {
                    LoadExternalRefs = true,
                    BaseUrl = new Uri(rootPath),
                };
                settings.AddYamlReader();

                var result = await OpenApiDocument.LoadAsync(rootPath, settings, token: TestContext.Current.CancellationToken);
                var schema = result.Document.Paths["/person/{id}"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

                Assert.Equal(JsonSchemaType.Object, schema.Type);
            }
            finally
            {
                Directory.Delete(tempDirectory, true);
            }
        }

        [Fact]
        public async Task ExternalJsonSchemaFragmentReferenceDoesNotResolve()
        {
            var tempDirectory = Path.Join(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);

            var rootPath = Path.Join(tempDirectory, "root.yaml");
            var externalPath = Path.Join(tempDirectory, "OAS-schemas.yaml");

            await File.WriteAllTextAsync(rootPath,
            @"openapi: 3.1.0
info:
  title: T
  version: 1.0.0
paths:
  /person/{id}:
    get:
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                $ref: 'OAS-schemas.yaml#/person/properties/address'
", TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(externalPath,
            @"
person:
  type: object
  properties:
    address:
      type: object
", TestContext.Current.CancellationToken);

            try
            {
                var settings = new OpenApiReaderSettings
                {
                    LoadExternalRefs = true,
                    BaseUrl = new Uri(rootPath),
                };
                settings.AddYamlReader();

                var result = await OpenApiDocument.LoadAsync(rootPath, settings, token: TestContext.Current.CancellationToken);
                var schema = result.Document.Paths["/person/{id}"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;
                var schemaReference = Assert.IsType<OpenApiSchemaReference>(schema);

                Assert.True(schemaReference.UnresolvedReference);
                Assert.Null(schema.Type);
            }
            finally
            {
                Directory.Delete(tempDirectory, true);
            }
        }

        [Fact]
        public async Task ParseReferenceToInternalComponentUsingDollarIdWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "internalComponentReferenceUsingId.yaml");

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Paths["/person/{id}"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

            // Assert
            Assert.Equal(JsonSchemaType.Object, schema.Type);
        }

        [Fact]
        public async Task ParseReferenceToInternalSubschemaUsingDollarIdWorks()
        {
            var tempDirectory = Path.Join(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);

            var rootPath = Path.Join(tempDirectory, "root.yaml");

            await File.WriteAllTextAsync(rootPath,
            @"openapi: 3.1.0
info:
  title: T
  version: 1.0.0
paths:
  /person/{id}/address:
    get:
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                $ref: 'https://schemas.acme.org/address'
components:
  schemas:
    person:
      $id: 'https://schemas.acme.org/person'
      type: object
      properties:
        address:
          $id: 'address'
          type: object
          properties:
            street:
              type: string
", TestContext.Current.CancellationToken);

            try
            {
                var result = await OpenApiDocument.LoadAsync(rootPath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken);
                var schema = result.Document.Paths["/person/{id}/address"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;

                Assert.Equal(JsonSchemaType.Object, schema.Type);
                Assert.Equal(JsonSchemaType.String, schema.Properties["street"].Type);
            }
            finally
            {
                Directory.Delete(tempDirectory, true);
            }
        }

        [Fact]
        public async Task ParseLocalReferenceToJsonSchemaResourceWorks()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "localReferenceToJsonSchemaResource.yaml");
            var stringWriter = new StringWriter();
            var writer = new OpenApiYamlWriter(stringWriter);

            // Act
            var actual = (await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken)).Document;
            var schema = actual.Components.Schemas["a"].Properties["b"].Properties["c"].Properties["b"];
            schema.SerializeAsV31(writer);

            // Assert
            Assert.Equal(JsonSchemaType.Object | JsonSchemaType.Null, schema.Type);
        }

        [Fact]
        public async Task ParseExternalSchemaReferencedDirectlyAndReExportedAtRootWorks()
        {
            var tempDirectory = Path.Join(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);

            var rootPath = Path.Join(tempDirectory, "root.yaml");
            var sharedPath = Path.Join(tempDirectory, "shared.yaml");

            await File.WriteAllTextAsync(rootPath,
            @"openapi: 3.1.0
info:
  title: T
  version: 1.0.0
paths:
  /a:
    get:
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                type: object
                properties:
                  meta:
                    $ref: './shared.yaml#/Leaf'
components:
  schemas:
    Leaf:
      $ref: './shared.yaml#/Leaf'
", TestContext.Current.CancellationToken);

            await File.WriteAllTextAsync(sharedPath,
            @"Leaf:
  type: object
  properties:
    x:
      type: string
    y:
      type: integer
", TestContext.Current.CancellationToken);

            try
            {
                var settings = new OpenApiReaderSettings
                {
                    LoadExternalRefs = true,
                    BaseUrl = new Uri(rootPath),
                };
                settings.AddYamlReader();

                var result = await OpenApiDocument.LoadAsync(rootPath, settings, token: TestContext.Current.CancellationToken);
                var responseSchema = result.Document.Paths["/a"].Operations[HttpMethod.Get].Responses["200"].Content["application/json"].Schema;
                var metaSchema = responseSchema.Properties["meta"];
                var leafSchema = result.Document.Components.Schemas["Leaf"];

                Assert.NotNull(result.Document);
                Assert.DoesNotContain(result.Diagnostic.Errors, error => error.Message.Contains("Circular reference detected while resolving schema", StringComparison.Ordinal));
                Assert.DoesNotContain(result.Diagnostic.Warnings, warning => warning.Message.Contains("Circular reference detected while resolving schema", StringComparison.Ordinal));
                Assert.IsType<OpenApiSchemaReference>(metaSchema);
                Assert.IsType<OpenApiSchemaReference>(leafSchema);
            }
            finally
            {
                Directory.Delete(tempDirectory, true);
            }
        }

        [Fact]
        public void ResolveSubSchema_ShouldTraverseKnownKeywords()
        {
            var schema = new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["a"] = new OpenApiSchema
                    {
                        Properties = new Dictionary<string, IOpenApiSchema>
                        {
                            ["b"] = new OpenApiSchema { Type = JsonSchemaType.String }
                        }
                    }
                }
            };

            var path = new[] { "properties", "a", "properties", "b" };

            var result = OpenApiWorkspace.ResolveSubSchema(schema, path, []);

            Assert.NotNull(result);
            Assert.Equal(JsonSchemaType.String, result!.Type);
        }

        public static IEnumerable<object[]> SubSchemaKeywordPropertyPaths =>
            [
                [new[] { "properties", "properties" }],
                [new[] { "properties", "allOf" }]
            ];


        [Theory]
        [MemberData(nameof(SubSchemaKeywordPropertyPaths))]
        public void ResolveSubSchema_ShouldHandleUserDefinedKeywordNamedProperty(string[] pathSegments)
        {
            var schema = new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["properties"] = new OpenApiSchema { Type = JsonSchemaType.String },
                    ["allOf"] = new OpenApiSchema { Type = JsonSchemaType.String }
                }
            };

            var result = OpenApiWorkspace.ResolveSubSchema(schema, pathSegments, []);

            Assert.NotNull(result);
            Assert.Equal(JsonSchemaType.String, result!.Type);
        }

        [Fact]
        public void ResolveSubSchema_ShouldRecurseIntoAllOfComposition()
        {
            var schema = new OpenApiSchema
            {
                AllOf =
                [
                    new OpenApiSchema
                    {
                        Properties = new Dictionary<string, IOpenApiSchema>
                        {
                            ["x"] = new OpenApiSchema { Type = JsonSchemaType.Integer }
                        }
                    }
                ]
            };

            var path = new[] { "allOf", "0", "properties", "x" };

            var result = OpenApiWorkspace.ResolveSubSchema(schema, path, []);

            Assert.NotNull(result);
            Assert.Equal(JsonSchemaType.Integer, result!.Type);
        }
        [Fact]
        public async Task ShouldResolveRelativeSubReference()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "relativeSubschemaReference.json");

            // Act
            var (actual, _) = await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken);

            var fooComponentSchema = actual.Components.Schemas["Foo"];
            var seq1Property = fooComponentSchema.Properties["seq1"];
            Assert.NotNull(seq1Property);
            var seq2Property = fooComponentSchema.Properties["seq2"];
            Assert.NotNull(seq2Property);
            Assert.Equal(JsonSchemaType.Array, seq2Property.Items.Type);
            Assert.Equal(JsonSchemaType.String, seq2Property.Items.Items.Type);
        }
        [Fact]
        public async Task ShouldResolveRelativeSubReferenceUsingParsingContext()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "relativeSubschemaReference.json");
            using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var jsonNode = await JsonNode.ParseAsync(fs, cancellationToken: TestContext.Current.CancellationToken);
            var schemaJsonNode = jsonNode["components"]?["schemas"]?["Foo"];
            Assert.NotNull(schemaJsonNode);
            var diagnostic = new OpenApiDiagnostic();
            var parsingContext = new ParsingContext(diagnostic);
            parsingContext.StartObject("components");
            parsingContext.StartObject("schemas");
            parsingContext.StartObject("Foo");
            var document = new OpenApiDocument();

            // Act
            var fooComponentSchema = parsingContext.ParseFragment<OpenApiSchema>(schemaJsonNode, OpenApiSpecVersion.OpenApi3_1, document);
            document.AddComponent("Foo", fooComponentSchema);
            var seq1Property = fooComponentSchema.Properties["seq1"];
            Assert.NotNull(seq1Property);
            var seq2Property = fooComponentSchema.Properties["seq2"];
            Assert.NotNull(seq2Property);
            Assert.Equal(JsonSchemaType.Array, seq2Property.Items.Type);
            Assert.Equal(JsonSchemaType.String, seq2Property.Items.Items.Type);
        }
        [Fact]
        public void ShouldFailToResolveRelativeSubReferenceFromTheObjectModel()
        {
            var document = new OpenApiDocument
            {
                Info = new OpenApiInfo { Title = "Test API", Version = "1.0.0" },
            };
            document.Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>
                {
                    ["Foo"] = new OpenApiSchema
                    {
                        Properties = new Dictionary<string, IOpenApiSchema>
                        {
                            ["seq1"] = new OpenApiSchema { Type = JsonSchemaType.Array | JsonSchemaType.Null, Items = new OpenApiSchema { Type = JsonSchemaType.Array, Items = new OpenApiSchema { Type = JsonSchemaType.String } } },
                            ["seq2"] = new OpenApiSchema { Type = JsonSchemaType.Array | JsonSchemaType.Null, Items = new OpenApiSchemaReference("#/properties/seq1/items", document) }
                        }
                    }
                }
            };
            document.RegisterComponents();

            var fooComponentSchema = document.Components.Schemas["Foo"];
            var seq1Property = fooComponentSchema.Properties["seq1"];
            Assert.NotNull(seq1Property);
            var seq2Property = fooComponentSchema.Properties["seq2"];
            Assert.NotNull(seq2Property);
            Assert.Throws<ArgumentException>(() => seq2Property.Items.Type);
            // it's impossible to resolve relative references from the object model only because we don't have a way to get to 
            // the parent object to build the full path for the reference.


            // #/properties/seq1/items
            // #/components/schemas/Foo/properties/seq1/items
        }
        [Fact]
        public void ShouldResolveAbsoluteSubReferenceFromTheObjectModel()
        {
            var document = new OpenApiDocument
            {
                Info = new OpenApiInfo { Title = "Test API", Version = "1.0.0" },
            };
            document.Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>
                {
                    ["Foo"] = new OpenApiSchema
                    {
                        Properties = new Dictionary<string, IOpenApiSchema>
                        {
                            ["seq1"] = new OpenApiSchema { Type = JsonSchemaType.Array | JsonSchemaType.Null, Items = new OpenApiSchema { Type = JsonSchemaType.Array, Items = new OpenApiSchema { Type = JsonSchemaType.String } } },
                            ["seq2"] = new OpenApiSchema { Type = JsonSchemaType.Array | JsonSchemaType.Null, Items = new OpenApiSchemaReference("#/components/schemas/Foo/properties/seq1/items", document) }
                        }
                    }
                }
            };
            document.RegisterComponents();

            var fooComponentSchema = document.Components.Schemas["Foo"];
            var seq1Property = fooComponentSchema.Properties["seq1"];
            Assert.NotNull(seq1Property);
            var seq2Property = fooComponentSchema.Properties["seq2"];
            Assert.NotNull(seq2Property);
            Assert.Equal(JsonSchemaType.Array, seq2Property.Items.Type);
            Assert.Equal(JsonSchemaType.String, seq2Property.Items.Items.Type);
        }
        [Fact]
        public async Task ShouldResolveRecursiveRelativeSubReference()
        {
            // Arrange
            var filePath = Path.Join(SampleFolderPath, "recursiveRelativeSubschemaReference.json");

            // Act
            var (actual, _) = await OpenApiDocument.LoadAsync(filePath, SettingsFixture.ReaderSettings, token: TestContext.Current.CancellationToken);

            var fooComponentSchema = actual.Components.Schemas["Foo"];
            var fooSchemaParentProperty = fooComponentSchema.Properties["parent"];
            Assert.NotNull(fooSchemaParentProperty);
            var fooSchemaParentPropertyTagsProperty = fooSchemaParentProperty.Properties["tags"];
            Assert.NotNull(fooSchemaParentPropertyTagsProperty);
            Assert.Equal(JsonSchemaType.Array | JsonSchemaType.Null, fooSchemaParentPropertyTagsProperty.Type);
            Assert.Equal(JsonSchemaType.Object, fooSchemaParentPropertyTagsProperty.Items.Type);

            var fooSchemaTagsProperty = fooComponentSchema.Properties["tags"];
            Assert.NotNull(fooSchemaTagsProperty);
            Assert.Equal(JsonSchemaType.Array | JsonSchemaType.Null, fooSchemaTagsProperty.Type);
            Assert.Equal(JsonSchemaType.Object, fooSchemaTagsProperty.Items.Type);
        }
        [Fact]
        public async Task ShouldResolveReferencesInSchemasFromSystemTextJson()
        {
            var filePath = Path.Join(SampleFolderPath, "STJSchema.json");
            using var fs = File.OpenRead(filePath);
            var jsonNode = await JsonNode.ParseAsync(fs, cancellationToken: TestContext.Current.CancellationToken);

            var parsingContext = new ParsingContext(new OpenApiDiagnostic());
            var document = new OpenApiDocument();
            var schema = parsingContext.ParseFragment<OpenApiSchema>(jsonNode, OpenApiSpecVersion.OpenApi3_1, document);
            Assert.NotNull(schema);

            document.AddComponent("Foo", schema);
            var tagsProperty = Assert.IsType<OpenApiSchemaReference>(schema.Properties["tags"]);
            // this is the reference that is generated by STJ schema generator which does not have OAI in context.
            Assert.Equal("#/properties/parent/properties/tags", tagsProperty.Reference.ReferenceV3);
            // this is the reference that needs to be used in the document for components resolution.
            var absoluteReferenceId = $"#/components/schemas/Foo{tagsProperty.Reference.ReferenceV3.Replace("#", string.Empty)}";
            schema.Properties["tags"] = new OpenApiSchemaReference(absoluteReferenceId, document);
            var updatedTagsProperty = Assert.IsType<OpenApiSchemaReference>(schema.Properties["tags"]);
            Assert.Equal(absoluteReferenceId, updatedTagsProperty.Reference.ReferenceV3);
            Assert.Equal(JsonSchemaType.Array | JsonSchemaType.Null, updatedTagsProperty.Type);
            Assert.Equal(JsonSchemaType.Object, updatedTagsProperty.Items.Type);


            // doing the same for the parent property

            var parentProperty = Assert.IsType<OpenApiSchema>(schema.Properties["parent"]);
            var parentSubProperty = Assert.IsType<OpenApiSchemaReference>(parentProperty.Properties["parent"]);
            Assert.Equal("#/properties/parent", parentSubProperty.Reference.ReferenceV3);
            parentProperty.Properties["parent"] = new OpenApiSchemaReference($"#/components/schemas/Foo{parentSubProperty.Reference.ReferenceV3.Replace("#", string.Empty)}", document);
            var updatedParentSubProperty = Assert.IsType<OpenApiSchemaReference>(parentProperty.Properties["parent"]);
            Assert.Equal(JsonSchemaType.Object | JsonSchemaType.Null, updatedParentSubProperty.Type);

            var pathItem = new OpenApiPathItem
            {
                Operations = new Dictionary<HttpMethod, OpenApiOperation>
                {
                    [HttpMethod.Post] = new OpenApiOperation
                    {
                        Responses = new OpenApiResponses
                        {
                            ["200"] = new OpenApiResponse
                            {
                            }
                        },
                        RequestBody = new OpenApiRequestBody
                        {
                            Content = new Dictionary<string, IOpenApiMediaType>
                            {
                                ["application/json"] = new OpenApiMediaType
                                {
                                    Schema = new OpenApiSchemaReference("#/components/schemas/Foo", document)
                                }
                            }
                        }
                    }
                }
            };
            document.Paths.Add("/", pathItem);

            var requestBodySchema = pathItem.Operations[HttpMethod.Post].RequestBody.Content["application/json"].Schema;
            Assert.NotNull(requestBodySchema);
            var requestBodyTagsProperty = Assert.IsType<OpenApiSchemaReference>(requestBodySchema.Properties["tags"]);
            Assert.Equal(JsonSchemaType.Object, requestBodyTagsProperty.Items.Type);
        }

        [Fact]
        public void ExitsEarlyOnCyclicalReferences()
        {
            var document = new OpenApiDocument
            {
                Info = new OpenApiInfo { Title = "Test API", Version = "1.0.0" },
            };
            var categorySchema = new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["name"] = new OpenApiSchema { Type = JsonSchemaType.String },
                    ["parent"] = new OpenApiSchemaReference("#/components/schemas/Category", document),
                    // this is intentionally wrong and cyclical reference
                    // it tests whether we're going in an infinite resolution loop
                    ["tags"] = new OpenApiSchemaReference("#/components/schemas/Category/properties/parent/properties/tags", document)
                }
            };
            document.AddComponent("Category", categorySchema);
            document.RegisterComponents();

            var tagsSchemaRef = Assert.IsType<OpenApiSchemaReference>(categorySchema.Properties["tags"]);
            Assert.Throws<InvalidOperationException>(() => tagsSchemaRef.Items);
            Assert.Equal("#/components/schemas/Category/properties/parent/properties/tags", tagsSchemaRef.Reference.ReferenceV3);
            Assert.Throws<InvalidOperationException>(() => tagsSchemaRef.Target);

            var parentSchemaRef = Assert.IsType<OpenApiSchemaReference>(categorySchema.Properties["parent"]);
            Assert.Equal("#/components/schemas/Category", parentSchemaRef.Reference.ReferenceV3);
            Assert.NotNull(parentSchemaRef.Target);
        }

        [Fact]
        public void ParseDocumentWithRelativeReferenceWithoutFragmentDoesNotThrowUriFormatException()
        {
            var openApi = """
            {
              "openapi": "3.1.1",
              "info": { "title": "Repro", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "Request": {
                    "type": "object",
                    "properties": { "attemptId": { "$ref": "schemas/uuid.schema.json" } }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            var diagnostic = readResult.Diagnostic;

            Assert.NotNull(doc);
            Assert.Empty(diagnostic.Errors);

            var requestSchema = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Request"]);
            var attemptIdRef = Assert.IsType<OpenApiSchemaReference>(requestSchema.Properties["attemptId"]);
            Assert.True(attemptIdRef.Reference.IsExternal);
            Assert.Equal("schemas/uuid.schema.json", attemptIdRef.Reference.ExternalResource);
            Assert.Equal("schemas/uuid.schema.json", attemptIdRef.Reference.Id);

            Assert.Null(attemptIdRef.Target);

            using var writer = new StringWriter();
            doc.SerializeAsV31(new OpenApiJsonWriter(writer));
            var serialized = writer.ToString();
            Assert.Contains("\"$ref\": \"schemas/uuid.schema.json\"", serialized);
            Assert.DoesNotContain("#/components/schemas/schemas/uuid.schema.json", serialized);
        }

        [Fact]
        public void ParseDocumentWithExternalNonSchemaReferenceCollidingWithDocumentNamePreservesComponentFragment()
        {
            var openApi = """
            {
              "openapi": "3.1.1",
              "info": { "title": "Repro", "version": "1" },
              "paths": {
                "/items": {
                  "get": {
                    "parameters": [
                      { "$ref": "common.json#/components/parameters/common.json" }
                    ],
                    "responses": {
                      "200": { "$ref": "common.json#/components/responses/common.json" }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            var diagnostic = readResult.Diagnostic;

            Assert.NotNull(doc);
            Assert.Empty(diagnostic.Errors);

            var pathItem = doc.Paths["/items"];
            var operation = pathItem.Operations[HttpMethod.Get];

            var paramRef = Assert.IsType<OpenApiParameterReference>(operation.Parameters[0]);
            Assert.True(paramRef.Reference.IsExternal);
            Assert.Equal("common.json", paramRef.Reference.ExternalResource);
            Assert.Equal("common.json", paramRef.Reference.Id);
            Assert.Equal("common.json#/components/parameters/common.json", paramRef.Reference.ReferenceV3);

            var responseRef = Assert.IsType<OpenApiResponseReference>(operation.Responses["200"]);
            Assert.True(responseRef.Reference.IsExternal);
            Assert.Equal("common.json", responseRef.Reference.ExternalResource);
            Assert.Equal("common.json", responseRef.Reference.Id);
            Assert.Equal("common.json#/components/responses/common.json", responseRef.Reference.ReferenceV3);

            using var writer = new StringWriter();
            doc.SerializeAsV31(new OpenApiJsonWriter(writer));
            var serialized = writer.ToString();
            Assert.Contains("\"$ref\": \"common.json#/components/parameters/common.json\"", serialized);
            Assert.Contains("\"$ref\": \"common.json#/components/responses/common.json\"", serialized);
            Assert.DoesNotContain("\"$ref\": \"common.json\"", serialized);
        }

        [Fact]
        public void ParseRelativePointerWithComponentsPropertyNameResolvesSubschema()
        {
            var openApi = """
            {
              "openapi": "3.1.1",
              "info": { "title": "Components property test", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "Foo": {
                    "type": "object",
                    "properties": {
                      "components": {
                        "type": "object",
                        "properties": {
                          "id": { "type": "integer" }
                        }
                      },
                      "idCopy": { "$ref": "#/properties/components/properties/id" }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);
            Assert.Empty(readResult.Diagnostic.Errors);

            var fooSchema = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Foo"]);
            var idCopyRef = Assert.IsType<OpenApiSchemaReference>(fooSchema.Properties["idCopy"]);

            Assert.Equal("#/components/schemas/Foo/properties/components/properties/id", idCopyRef.Reference.ReferenceV3);
            Assert.NotNull(idCopyRef.Target);
            Assert.Equal(JsonSchemaType.Integer, idCopyRef.Target.Type);
        }

        [Fact]
        public void ParseOpenApi30StandaloneRelativeReferenceWithDirectoryResolvesAgainstWorkspace()
        {
            var openApi = """
            {
              "openapi": "3.0.1",
              "info": { "title": "V30 relative standalone", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "Request": {
                    "type": "object",
                    "properties": {
                      "attemptId": { "$ref": "schemas/uuid.schema.json" }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);
            Assert.Empty(readResult.Diagnostic.Errors);
            doc.BaseUri = new Uri("https://example.com/api/openapi.json");

            var targetSchema = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uuid" };
            doc.Workspace.RegisterComponent("https://example.com/api/schemas/uuid.schema.json", targetSchema);

            var requestSchema = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Request"]);
            var attemptIdRef = Assert.IsType<OpenApiSchemaReference>(requestSchema.Properties["attemptId"]);

            Assert.True(attemptIdRef.Reference.IsExternal);
            Assert.Equal("schemas/uuid.schema.json", attemptIdRef.Reference.ExternalResource);
            Assert.Equal("uuid.schema.json", attemptIdRef.Reference.Id);
            Assert.Equal("schemas/uuid.schema.json", attemptIdRef.Reference.ReferenceV3);
            Assert.Same(targetSchema, attemptIdRef.Target);
        }

        [Fact]
        public void SchemaRefByBareNameDoesNotResolveLocalSchema()
        {
            var openApi = """
            {
              "openapi": "3.1.0",
              "info": { "title": "Bare name ref test", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "Dog": { "type": "string" },
                  "Owner": {
                    "type": "object",
                    "properties": {
                      "pet": { "$ref": "Dog" }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);

            var ownerSchema = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Owner"]);
            var petRef = Assert.IsType<OpenApiSchemaReference>(ownerSchema.Properties["pet"]);

            Assert.True(petRef.Reference.IsExternal);
            Assert.Null(petRef.Target);
        }

        [Fact]
        public async Task FragmentlessRefWithDynamicRefPreservesRefAndResolvesRefTarget()
        {
            var openApi = """
            {
              "openapi": "3.1.0",
              "info": { "title": "Combined ref and dynamicRef", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "DynamicNode": {
                    "type": "object",
                    "$dynamicAnchor": "node"
                  },
                  "Holder": {
                    "type": "object",
                    "properties": {
                      "item": {
                        "$ref": "uuid.schema.json",
                        "$dynamicRef": "#node"
                      }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);
            doc.BaseUri = new Uri("https://example.com/api/openapi.json");

            var refTarget = new OpenApiSchema { Type = JsonSchemaType.String, Format = "uuid" };
            doc.Workspace.RegisterComponent("https://example.com/api/uuid.schema.json", refTarget);

            var holder = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Holder"]);
            var itemRef = Assert.IsType<OpenApiSchemaReference>(holder.Properties["item"]);

            Assert.False(itemRef.Reference.IsDynamicRefOnly);
            Assert.Same(refTarget, itemRef.Target);

            var serialized = await doc.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1, TestContext.Current.CancellationToken);
            Assert.Contains("\"$ref\": \"uuid.schema.json\"", serialized);
            Assert.Contains("\"$dynamicRef\": \"#node\"", serialized);
        }

        [Fact]
        public async Task EqualRefAndDynamicRefPreservesRefAndResolvesComponentTarget()
        {
            var openApi = """
            {
              "openapi": "3.1.0",
              "info": { "title": "Equal ref and dynamicRef", "version": "1" },
              "paths": {},
              "components": {
                "schemas": {
                  "Foo": {
                    "type": "string"
                  },
                  "Holder": {
                    "type": "object",
                    "properties": {
                      "item": {
                        "$ref": "#/components/schemas/Foo",
                        "$dynamicRef": "#/components/schemas/Foo"
                      }
                    }
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);

            var foo = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Foo"]);
            var holder = Assert.IsType<OpenApiSchema>(doc.Components.Schemas["Holder"]);
            var itemRef = Assert.IsType<OpenApiSchemaReference>(holder.Properties["item"]);

            Assert.False(itemRef.Reference.IsDynamicRefOnly);
            Assert.Same(foo, itemRef.Target);

            var serialized = await doc.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1, TestContext.Current.CancellationToken);
            Assert.Contains("\"$ref\": \"#/components/schemas/Foo\"", serialized);
            Assert.Contains("\"$dynamicRef\": \"#/components/schemas/Foo\"", serialized);
        }

        [Fact]
        public void ParsedSecuritySchemeReferenceAsRequirementKeySerializesSchemeId()
        {
            var openApi = """
            {
              "openapi": "3.1.0",
              "info": { "title": "Security requirement key", "version": "1" },
              "paths": {
                "/test": {
                  "get": {
                    "security": [
                      { "Auth": [] }
                    ],
                    "responses": {
                      "200": { "description": "OK" }
                    }
                  }
                }
              },
              "components": {
                "securitySchemes": {
                  "Auth": {
                    "type": "http",
                    "scheme": "bearer"
                  }
                }
              }
            }
            """;

            var readResult = OpenApiDocument.Parse(openApi, "json");
            var doc = readResult.Document;
            Assert.NotNull(doc);

            var parsedSchemeRef = doc.Paths["/test"].Operations[HttpMethod.Get].Security[0].Keys.First();
            var reusedRequirement = new OpenApiSecurityRequirement
            {
                [parsedSchemeRef] = []
            };

            foreach (Action<IOpenApiWriter> serialize in new Action<IOpenApiWriter>[]
            {
                reusedRequirement.SerializeAsV3,
                reusedRequirement.SerializeAsV31,
                reusedRequirement.SerializeAsV32
            })
            {
                using var sw = new System.IO.StringWriter();
                var writer = new OpenApiJsonWriter(sw);
                serialize(writer);
                var json = sw.ToString();
                Assert.Contains("\"Auth\": []", json);
                Assert.DoesNotContain("#/components/securitySchemes/Auth", json);
            }
        }

        [Fact]
        public async Task PublicConstructorComponentRefWithEqualDynamicRefRetainsRefAndResolvesTarget()
        {
            var foo = new OpenApiSchema { Type = JsonSchemaType.Object };
            var doc = new OpenApiDocument
            {
                Info = new OpenApiInfo { Title = "Public constructor", Version = "1" }
            };
            doc.AddComponent("Foo", foo);

            var schemaRef = new OpenApiSchemaReference("Foo", doc)
            {
                DynamicRef = "#/components/schemas/Foo"
            };
            doc.AddComponent("Holder", new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema> { ["item"] = schemaRef }
            });
            doc.RegisterComponents();

            Assert.False(schemaRef.Reference.IsDynamicRefOnly);
            Assert.Same(foo, schemaRef.Target);

            var serialized = await doc.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1, TestContext.Current.CancellationToken);
            Assert.Contains("\"$ref\": \"#/components/schemas/Foo\"", serialized);
            Assert.Contains("\"$dynamicRef\": \"#/components/schemas/Foo\"", serialized);
        }
    }
}
