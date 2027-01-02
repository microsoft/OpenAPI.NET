using System.Collections.Generic;
using Xunit;

namespace Microsoft.OpenApi.Tests;

public class OpenApiSchemaEqualityComparerTests
{
    [Fact]
    public void Equals_DictionaryKeyReferencesOwningSchema_DoesNotRecurseInfinitely()
    {
        var leftSchema = new OpenApiSchema();
        var rightSchema = new OpenApiSchema();

        leftSchema.Metadata = new Dictionary<string, object>
        {
            ["map"] = new Dictionary<OpenApiSchema, string>
            {
                [leftSchema] = "value"
            }
        };

        rightSchema.Metadata = new Dictionary<string, object>
        {
            ["map"] = new Dictionary<OpenApiSchema, string>
            {
                [rightSchema] = "value"
            }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(leftSchema, rightSchema));
    }

    [Fact]
    public void Equals_SetAndListWithSameItems_AreNotEqual()
    {
        var leftSchema = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["items"] = new HashSet<int> { 1, 2, 3 }
            }
        };

        var rightSchema = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["items"] = new List<int> { 1, 2, 3 }
            }
        };

        Assert.False(OpenApiSchemaEqualityComparer.Instance.Equals(leftSchema, rightSchema));
    }
    [Fact]
    public void Equals_RequiredSetsWithDuplicateOrdinalValues_HaveEqualHashCodes()
    {
        var left = new OpenApiSchema
        {
            Required = new HashSet<string>(ReferenceEqualityComparer.Instance)
            {
                new string("name".ToCharArray()),
                new string("name".ToCharArray())
            }
        };

        var right = new OpenApiSchema
        {
            Required = new HashSet<string>(System.StringComparer.Ordinal) { "name" }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
        Assert.Equal(
            OpenApiSchemaEqualityComparer.Instance.GetHashCode(left),
            OpenApiSchemaEqualityComparer.Instance.GetHashCode(right));
    }

    [Fact]
    public void Equals_ArraySegmentAndListForAllOf_AreEqual()
    {
        IOpenApiSchema[] items =
        [
            new OpenApiSchema { Type = JsonSchemaType.String },
            new OpenApiSchema { Type = JsonSchemaType.Integer }
        ];

        var left = new OpenApiSchema
        {
            AllOf = new System.ArraySegment<IOpenApiSchema>(items)
        };

        var right = new OpenApiSchema
        {
            AllOf = new List<IOpenApiSchema>(items)
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_ArraySegmentAndListInMetadata_AreEqual()
    {
        var left = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new System.ArraySegment<string>(new[] { "one", "two" })
            }
        };

        var right = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new List<string> { "one", "two" }
            }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_SelfReferencingArraySegmentsInMetadata_AreEqual()
    {
        object[] leftItems = new object[2];
        object[] rightItems = new object[2];

        var leftSegment = new System.ArraySegment<object>(leftItems);
        var rightSegment = new System.ArraySegment<object>(rightItems);

        leftItems[0] = leftSegment;
        leftItems[1] = "same";
        rightItems[0] = rightSegment;
        rightItems[1] = "same";

        var left = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object> { ["values"] = leftSegment }
        };
        var right = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object> { ["values"] = rightSegment }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_SelfReferencingArraySegmentsWithDifferentValues_AreNotEqual()
    {
        object[] leftItems = new object[2];
        object[] rightItems = new object[2];

        var leftSegment = new System.ArraySegment<object>(leftItems);
        var rightSegment = new System.ArraySegment<object>(rightItems);

        leftItems[0] = leftSegment;
        leftItems[1] = "left";
        rightItems[0] = rightSegment;
        rightItems[1] = "right";

        var left = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object> { ["values"] = leftSegment }
        };
        var right = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object> { ["values"] = rightSegment }
        };

        Assert.False(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_GenericOnlyReadOnlyDictionariesWithStringKeys_AreEqual()
    {
        var left = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new GenericOnlyReadOnlyDictionary<string, object>(
                    new Dictionary<string, object> { ["first"] = "one", ["second"] = 2 })
            }
        };

        var right = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new GenericOnlyReadOnlyDictionary<string, object>(
                    new Dictionary<string, object> { ["second"] = 2, ["first"] = "one" })
            }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_GenericOnlyReadOnlyDictionariesWithTypedValues_AreEqual()
    {
        var left = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new GenericOnlyReadOnlyDictionary<string, IOpenApiSchema>(
                    new Dictionary<string, IOpenApiSchema>
                    {
                        ["first"] = new OpenApiSchema { Type = JsonSchemaType.String }
                    })
            }
        };

        var right = new OpenApiSchema
        {
            Metadata = new Dictionary<string, object>
            {
                ["values"] = new GenericOnlyReadOnlyDictionary<string, IOpenApiSchema>(
                    new Dictionary<string, IOpenApiSchema>
                    {
                        ["first"] = new OpenApiSchema { Type = JsonSchemaType.String }
                    })
            }
        };

        Assert.True(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_DictionariesWithOrdinalDuplicateStringKeys_UsesOneToOneMatching()
    {
        var leftValues = new Dictionary<string, object>(ReferenceEqualityComparer.Instance)
        {
            [new string("a".ToCharArray())] = 1,
            [new string("a".ToCharArray())] = 1
        };
        var rightValues = new Dictionary<string, object>(ReferenceEqualityComparer.Instance)
        {
            [new string("a".ToCharArray())] = 1,
            [new string("b".ToCharArray())] = 1
        };

        var left = new OpenApiSchema { Metadata = new Dictionary<string, object> { ["values"] = leftValues } };
        var right = new OpenApiSchema { Metadata = new Dictionary<string, object> { ["values"] = rightValues } };

        Assert.False(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
        Assert.False(OpenApiSchemaEqualityComparer.Instance.Equals(right, left));
    }

    [Fact]
    public void Equals_UrisWithDifferentFragments_AreNotEqual()
    {
        var comparer = OpenApiSchemaEqualityComparer.Instance;

        Assert.False(comparer.Equals(
            new OpenApiSchema { Schema = new System.Uri("https://example.com/schema#one") },
            new OpenApiSchema { Schema = new System.Uri("https://example.com/schema#two") }));

        Assert.False(comparer.Equals(
            new OpenApiSchema { ExternalDocs = new OpenApiExternalDocs { Url = new System.Uri("https://example.com/docs#one") } },
            new OpenApiSchema { ExternalDocs = new OpenApiExternalDocs { Url = new System.Uri("https://example.com/docs#two") } }));

        Assert.False(comparer.Equals(
            new OpenApiSchema { Xml = new OpenApiXml { Namespace = new System.Uri("https://example.com/xml#one") } },
            new OpenApiSchema { Xml = new OpenApiXml { Namespace = new System.Uri("https://example.com/xml#two") } }));
    }

    [Fact]
    public void Equals_DictionariesWithDifferentNestedSchemaValues_AreNotEqual()
    {
        var left = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["name"] = new OpenApiSchema { Type = JsonSchemaType.String }
            }
        };

        var right = new OpenApiSchema
        {
            Properties = new Dictionary<string, IOpenApiSchema>
            {
                ["name"] = new OpenApiSchema { Type = JsonSchemaType.Integer }
            }
        };

        Assert.False(OpenApiSchemaEqualityComparer.Instance.Equals(left, right));
    }

    [Fact]
    public void Equals_UrisWithDifferentPathOrFragmentCasing_AreNotEqual()
    {
        var comparer = OpenApiSchemaEqualityComparer.Instance;

        Assert.False(comparer.Equals(
            new OpenApiSchema { Schema = new System.Uri("https://example.com/schema#Name") },
            new OpenApiSchema { Schema = new System.Uri("https://example.com/schema#name") }));

        Assert.False(comparer.Equals(
            new OpenApiSchema { Schema = new System.Uri("https://example.com/Schema") },
            new OpenApiSchema { Schema = new System.Uri("https://example.com/schema") }));
    }

    private sealed class GenericOnlyReadOnlyDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, TValue> _values;

        public GenericOnlyReadOnlyDictionary(Dictionary<TKey, TValue> values)
        {
            _values = values;
        }

        public TValue this[TKey key] => _values[key];
        public IEnumerable<TKey> Keys => _values.Keys;
        public IEnumerable<TValue> Values => _values.Values;
        public int Count => _values.Count;
        public bool ContainsKey(TKey key) => _values.ContainsKey(key);
        public bool TryGetValue(TKey key, out TValue value) => _values.TryGetValue(key, out value);
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => _values.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
