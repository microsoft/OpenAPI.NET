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
}