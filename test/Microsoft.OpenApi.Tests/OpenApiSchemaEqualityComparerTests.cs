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
}
