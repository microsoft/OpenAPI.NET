using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace Microsoft.OpenApi
{
    /// <summary>
    /// Provides structural equality for OpenApiSchema instances.
    /// </summary>
    internal sealed class OpenApiSchemaEqualityComparer : IEqualityComparer<OpenApiSchema>
    {
        internal static readonly OpenApiSchemaEqualityComparer Instance = new();

        public bool Equals(OpenApiSchema? x, OpenApiSchema? y)
        {
            return AreEqual(x, y, new HashSet<ReferencePair>());
        }

        public int GetHashCode(OpenApiSchema obj)
        {
            if (obj is null)
            {
                return 0;
            }

            unchecked
            {
                var hash = 17;
                hash = hash * 31 + (obj.Title?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Schema?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Id?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Comment?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Type?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Format?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Description?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Maximum?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Minimum?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.ExclusiveMaximum?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.ExclusiveMinimum?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MaxLength?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MinLength?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MultipleOf?.GetHashCode() ?? 0);
                hash = hash * 31 + obj.ReadOnly.GetHashCode();
                hash = hash * 31 + obj.WriteOnly.GetHashCode();
                hash = hash * 31 + obj.IsExclusiveMaximum.GetHashCode();
                hash = hash * 31 + obj.IsExclusiveMinimum.GetHashCode();
                hash = hash * 31 + obj.WasConstExplicitlySet.GetHashCode();
                return hash;
            }
        }

        private static bool AreEqual(object? x, object? y, HashSet<ReferencePair> visited)
        {
            if (ReferenceEquals(x, y))
            {
                return true;
            }

            if (x is null || y is null)
            {
                return false;
            }

            if (x is JsonNode xNode && y is JsonNode yNode)
            {
                return JsonNode.DeepEquals(xNode, yNode);
            }

            if (x is IOpenApiExtension || y is IOpenApiExtension)
            {
                return ReferenceEquals(x, y);
            }

            if (!x.GetType().IsValueType && !visited.Add(new ReferencePair(x, y)))
            {
                return true;
            }

            if (x is OpenApiSchema leftSchema && y is OpenApiSchema rightSchema)
            {
                // Derived types may add state that this comparer cannot inspect safely.
                if (leftSchema.GetType() != typeof(OpenApiSchema) ||
                    rightSchema.GetType() != typeof(OpenApiSchema))
                {
                    return false;
                }

                return AreEqual(leftSchema.Title, rightSchema.Title, visited) &&
                    AreEqual(leftSchema.Schema, rightSchema.Schema, visited) &&
                    AreEqual(leftSchema.Id, rightSchema.Id, visited) &&
                    AreEqual(leftSchema.Comment, rightSchema.Comment, visited) &&
                    AreEqual(leftSchema.Vocabulary, rightSchema.Vocabulary, visited) &&
                    AreEqual(leftSchema.DynamicRef, rightSchema.DynamicRef, visited) &&
                    AreEqual(leftSchema.DynamicAnchor, rightSchema.DynamicAnchor, visited) &&
                    AreEqual(leftSchema.Definitions, rightSchema.Definitions, visited) &&
                    AreEqual(leftSchema.Anchor, rightSchema.Anchor, visited) &&
                    AreEqual(leftSchema.ExclusiveMaximum, rightSchema.ExclusiveMaximum, visited) &&
                    AreEqual(leftSchema.ExclusiveMinimum, rightSchema.ExclusiveMinimum, visited) &&
                    AreEqual(leftSchema.Type, rightSchema.Type, visited) &&
                    AreEqual(leftSchema.Const, rightSchema.Const, visited) &&
                    AreEqual(leftSchema.Format, rightSchema.Format, visited) &&
                    AreEqual(leftSchema.Description, rightSchema.Description, visited) &&
                    AreEqual(leftSchema.Maximum, rightSchema.Maximum, visited) &&
                    AreEqual(leftSchema.Minimum, rightSchema.Minimum, visited) &&
                    AreEqual(leftSchema.MaxLength, rightSchema.MaxLength, visited) &&
                    AreEqual(leftSchema.MinLength, rightSchema.MinLength, visited) &&
                    AreEqual(leftSchema.Pattern, rightSchema.Pattern, visited) &&
                    AreEqual(leftSchema.MultipleOf, rightSchema.MultipleOf, visited) &&
                    AreEqual(leftSchema.Default, rightSchema.Default, visited) &&
                    AreEqual(leftSchema.ReadOnly, rightSchema.ReadOnly, visited) &&
                    AreEqual(leftSchema.WriteOnly, rightSchema.WriteOnly, visited) &&
                    AreEqual(leftSchema.AllOf, rightSchema.AllOf, visited) &&
                    AreEqual(leftSchema.OneOf, rightSchema.OneOf, visited) &&
                    AreEqual(leftSchema.AnyOf, rightSchema.AnyOf, visited) &&
                    AreEqual(leftSchema.Not, rightSchema.Not, visited) &&
                    AreEqual(leftSchema.Required, rightSchema.Required, visited) &&
                    AreEqual(leftSchema.Items, rightSchema.Items, visited) &&
                    AreEqual(leftSchema.MaxItems, rightSchema.MaxItems, visited) &&
                    AreEqual(leftSchema.MinItems, rightSchema.MinItems, visited) &&
                    AreEqual(leftSchema.UniqueItems, rightSchema.UniqueItems, visited) &&
                    AreEqual(leftSchema.Contains, rightSchema.Contains, visited) &&
                    AreEqual(leftSchema.MaxContains, rightSchema.MaxContains, visited) &&
                    AreEqual(leftSchema.MinContains, rightSchema.MinContains, visited) &&
                    AreEqual(leftSchema.Properties, rightSchema.Properties, visited) &&
                    AreEqual(leftSchema.PatternProperties, rightSchema.PatternProperties, visited) &&
                    AreEqual(leftSchema.MaxProperties, rightSchema.MaxProperties, visited) &&
                    AreEqual(leftSchema.MinProperties, rightSchema.MinProperties, visited) &&
                    AreEqual(leftSchema.AdditionalPropertiesAllowed, rightSchema.AdditionalPropertiesAllowed, visited) &&
                    AreEqual(leftSchema.AdditionalProperties, rightSchema.AdditionalProperties, visited) &&
                    AreEqual(leftSchema.Discriminator, rightSchema.Discriminator, visited) &&
#pragma warning disable CS0618 // Type or member is obsolete
                    AreEqual(leftSchema.Example, rightSchema.Example, visited) &&
#pragma warning restore CS0618 // Type or member is obsolete
                    AreEqual(leftSchema.Examples, rightSchema.Examples, visited) &&
                    AreEqual(leftSchema.Enum, rightSchema.Enum, visited) &&
                    AreEqual(leftSchema.UnevaluatedProperties, rightSchema.UnevaluatedProperties, visited) &&
                    AreEqual(leftSchema.UnevaluatedPropertiesSchema, rightSchema.UnevaluatedPropertiesSchema, visited) &&
                    AreEqual(leftSchema.ContentEncoding, rightSchema.ContentEncoding, visited) &&
                    AreEqual(leftSchema.ContentMediaType, rightSchema.ContentMediaType, visited) &&
                    AreEqual(leftSchema.ContentSchema, rightSchema.ContentSchema, visited) &&
                    AreEqual(leftSchema.PropertyNames, rightSchema.PropertyNames, visited) &&
                    AreEqual(leftSchema.DependentSchemas, rightSchema.DependentSchemas, visited) &&
                    AreEqual(leftSchema.If, rightSchema.If, visited) &&
                    AreEqual(leftSchema.Then, rightSchema.Then, visited) &&
                    AreEqual(leftSchema.Else, rightSchema.Else, visited) &&
                    AreEqual(leftSchema.ExternalDocs, rightSchema.ExternalDocs, visited) &&
                    AreEqual(leftSchema.Deprecated, rightSchema.Deprecated, visited) &&
                    AreEqual(leftSchema.Xml, rightSchema.Xml, visited) &&
                    AreEqual(leftSchema.Extensions, rightSchema.Extensions, visited) &&
                    AreEqual(leftSchema.UnrecognizedKeywords, rightSchema.UnrecognizedKeywords, visited) &&
                    AreEqual(leftSchema.Metadata, rightSchema.Metadata, visited) &&
                    AreEqual(leftSchema.DependentRequired, rightSchema.DependentRequired, visited) &&
                    leftSchema.IsExclusiveMaximum == rightSchema.IsExclusiveMaximum &&
                    leftSchema.IsExclusiveMinimum == rightSchema.IsExclusiveMinimum &&
                    leftSchema.WasConstExplicitlySet == rightSchema.WasConstExplicitlySet;
            }

            if (x is OpenApiDiscriminator leftDiscriminator && y is OpenApiDiscriminator rightDiscriminator)
            {
                return AreEqual(leftDiscriminator.PropertyName, rightDiscriminator.PropertyName, visited) &&
                    AreEqual(leftDiscriminator.Mapping, rightDiscriminator.Mapping, visited) &&
                    AreEqual(leftDiscriminator.Extensions, rightDiscriminator.Extensions, visited) &&
                    AreEqual(leftDiscriminator.DefaultMapping, rightDiscriminator.DefaultMapping, visited);
            }

            if (x is OpenApiExternalDocs leftDocs && y is OpenApiExternalDocs rightDocs)
            {
                return AreEqual(leftDocs.Description, rightDocs.Description, visited) &&
                    AreEqual(leftDocs.Url, rightDocs.Url, visited) &&
                    AreEqual(leftDocs.Extensions, rightDocs.Extensions, visited);
            }

            if (x is OpenApiXml leftXml && y is OpenApiXml rightXml)
            {
                return AreEqual(leftXml.Name, rightXml.Name, visited) &&
                    AreEqual(leftXml.Namespace, rightXml.Namespace, visited) &&
                    AreEqual(leftXml.Prefix, rightXml.Prefix, visited) &&
                    AreEqual(leftXml.NodeType, rightXml.NodeType, visited) &&
                    AreEqual(leftXml.Extensions, rightXml.Extensions, visited);
            }

            if (x is IDictionary leftDictionary && y is IDictionary rightDictionary)
            {
                if (leftDictionary.Count != rightDictionary.Count)
                {
                    return false;
                }

                foreach (DictionaryEntry entry in leftDictionary)
                {
                    var found = false;

                    foreach (DictionaryEntry candidate in rightDictionary)
                    {
                        var keysEqual = entry.Key is string leftKey && candidate.Key is string rightKey
                            ? StringComparer.Ordinal.Equals(leftKey, rightKey)
                            : Equals(entry.Key, candidate.Key);

                        if (keysEqual)
                        {
                            if (!AreEqual(entry.Value, candidate.Value, visited))
                            {
                                return false;
                            }

                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        return false;
                    }
                }

                return true;
            }

            if (x is ISet<string> leftSet && y is ISet<string> rightSet)
            {
                return new HashSet<string>(leftSet, StringComparer.Ordinal).SetEquals(rightSet);
            }

            if (x is IEnumerable leftEnumerable && y is IEnumerable rightEnumerable && x is not string && y is not string)
            {
                var leftEnumerator = leftEnumerable.GetEnumerator();
                var rightEnumerator = rightEnumerable.GetEnumerator();

                try
                {
                    while (true)
                    {
                        var hasLeft = leftEnumerator.MoveNext();
                        var hasRight = rightEnumerator.MoveNext();

                        if (hasLeft != hasRight)
                        {
                            return false;
                        }

                        if (!hasLeft)
                        {
                            return true;
                        }

                        if (!AreEqual(leftEnumerator.Current, rightEnumerator.Current, visited))
                        {
                            return false;
                        }
                    }
                }
                finally
                {
                    (leftEnumerator as IDisposable)?.Dispose();
                    (rightEnumerator as IDisposable)?.Dispose();
                }
            }

            return x.GetType() == y.GetType() && x.Equals(y);
        }

        private readonly struct ReferencePair : IEquatable<ReferencePair>
        {
            private readonly object _x;
            private readonly object _y;

            public ReferencePair(object x, object y)
            {
                _x = x;
                _y = y;
            }

            public bool Equals(ReferencePair other)
            {
                return ReferenceEquals(_x, other._x) && ReferenceEquals(_y, other._y);
            }

            public override bool Equals(object? obj)
            {
                return obj is ReferencePair other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (RuntimeHelpers.GetHashCode(_x) * 397) ^ RuntimeHelpers.GetHashCode(_y);
                }
            }
        }
    }
}