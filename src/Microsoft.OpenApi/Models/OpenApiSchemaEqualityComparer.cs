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
                hash = hash * 31 + (obj.Pattern?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MaxItems?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MinItems?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.UniqueItems?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MaxProperties?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.MinProperties?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.AdditionalPropertiesAllowed.GetHashCode());
                hash = hash * 31 + (obj.Deprecated.GetHashCode());
                hash = hash * 31 + (obj.ContentEncoding?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.ContentMediaType?.GetHashCode() ?? 0);
                hash = hash * 31 + (obj.Enum?.Count ?? 0);

                if (obj.Required != null)
                {
                    var requiredHash = 0;
                    var normalizedRequired = new HashSet<string>(obj.Required, StringComparer.Ordinal);
                    foreach (var item in normalizedRequired)
                    {
                        requiredHash ^= StringComparer.Ordinal.GetHashCode(item);
                    }
                    hash = hash * 31 + requiredHash;
                }

                if (obj.Properties != null)
                {
                    var propertiesHash = 0;
                    foreach (var key in obj.Properties.Keys)
                    {
                        propertiesHash ^= StringComparer.Ordinal.GetHashCode(key);
                    }
                    hash = hash * 31 + propertiesHash;
                }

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

            if (x is Uri leftUri && y is Uri rightUri)
            {
                return Uri.Compare(
                    leftUri,
                    rightUri,
                    UriComponents.AbsoluteUri | UriComponents.Fragment,
                    UriFormat.SafeUnescaped,
                    StringComparison.Ordinal) == 0;
            }

            if (x is JsonNode xNode && y is JsonNode yNode)
            {
                return JsonNode.DeepEquals(xNode, yNode);
            }

            if (x is JsonNodeExtension leftExtension &&
                y is JsonNodeExtension rightExtension)
            {
                return JsonNode.DeepEquals(leftExtension.Node, rightExtension.Node);
            }

            if (x is IOpenApiExtension || y is IOpenApiExtension)
            {
                return ReferenceEquals(x, y);
            }

            if ((!x.GetType().IsValueType || !y.GetType().IsValueType ||
                IsArraySegment(x) || IsArraySegment(y)) &&
                !visited.Add(new ReferencePair(x, y)))
            {
                return true;
            }

            if (x is OpenApiSchemaReference leftSchemaReference &&
                y is OpenApiSchemaReference rightSchemaReference)
            {
                return AreEqual(leftSchemaReference.Reference, rightSchemaReference.Reference, visited);
            }

            if (x is JsonSchemaReference leftJsonReference &&
                y is JsonSchemaReference rightJsonReference)
            {
                return AreJsonSchemaReferencesEqual(leftJsonReference, rightJsonReference, visited);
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

            var leftIsDictionary = TryGetDictionaryEntries(x, out var leftDictionaryEntries);
            var rightIsDictionary = TryGetDictionaryEntries(y, out var rightDictionaryEntries);

            if (leftIsDictionary || rightIsDictionary)
            {
                if (!leftIsDictionary || !rightIsDictionary ||
                    leftDictionaryEntries.Count != rightDictionaryEntries.Count)
                {
                    return false;
                }

                // String-keyed maps are the common case for schema properties and metadata.
                // Match them by key directly instead of scanning every right-hand entry.
                var rightStringEntries = new Dictionary<string, object?>(StringComparer.Ordinal);
                var allKeysAreStrings = true;
                var hasDuplicateStringKeys = false;

                foreach (var rightEntry in rightDictionaryEntries)
                {
                    if (rightEntry.Key is not string rightKey)
                    {
                        allKeysAreStrings = false;
                        break;
                    }

                    if (rightStringEntries.ContainsKey(rightKey))
                    {
                        hasDuplicateStringKeys = true;
                    }
                    else
                    {
                        rightStringEntries.Add(rightKey, rightEntry.Value);
                    }
                }

                var leftStringKeys = new HashSet<string>(StringComparer.Ordinal);
                if (allKeysAreStrings && !hasDuplicateStringKeys)
                {
                    // Validate the complete key set before comparing values. If a value
                    // comparison fails, do not retry it through the general matcher with
                    // a visited set that now contains the failed reference pair.
                    foreach (var leftEntry in leftDictionaryEntries)
                    {
                        if (leftEntry.Key is not string leftKey ||
                            !leftStringKeys.Add(leftKey) ||
                            !rightStringEntries.ContainsKey(leftKey))
                        {
                            return false;
                        }
                    }

                    if (allKeysAreStrings)
                    {
                        foreach (var leftEntry in leftDictionaryEntries)
                        {
                            var leftKey = (string)leftEntry.Key;
                            if (!AreEqual(leftEntry.Value, rightStringEntries[leftKey], visited))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                }

                var matchedEntries = new bool[rightDictionaryEntries.Count];

                foreach (var leftEntry in leftDictionaryEntries)
                {
                    var foundMatch = false;

                    for (var i = 0; i < rightDictionaryEntries.Count; i++)
                    {
                        if (matchedEntries[i])
                        {
                            continue;
                        }

                        var rightEntry = rightDictionaryEntries[i];
                        var candidateVisited = new HashSet<ReferencePair>(visited);

                        if (AreEqual(leftEntry.Key, rightEntry.Key, candidateVisited) &&
                            AreEqual(leftEntry.Value, rightEntry.Value, candidateVisited))
                        {
                            visited.UnionWith(candidateVisited);
                            matchedEntries[i] = true;
                            foundMatch = true;
                            break;
                        }
                    }

                    if (!foundMatch)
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

#if NET8_0_OR_GREATER
            if (x is IReadOnlySet<string> leftReadOnlySet && y is IReadOnlySet<string> rightReadOnlySet)
            {
                return new HashSet<string>(leftReadOnlySet, StringComparer.Ordinal).SetEquals(rightReadOnlySet);
            }
#endif

            // Only compare collections as ordered sequences when both expose IList semantics.
            // Dictionaries are handled above and supported string sets are handled separately.
            if ((x is IEnumerable && x is not string && !IsOrderedCollection(x)) ||
                (y is IEnumerable && y is not string && !IsOrderedCollection(y)))
            {
                return false;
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

        private static bool IsArraySegment(object value)
        {
            return value.GetType().IsGenericType &&
                value.GetType().GetGenericTypeDefinition() == typeof(System.ArraySegment<>);
        }

        private static bool IsOrderedCollection(object value)
        {
            return value is IList || value is IList<IOpenApiSchema> ||
                value is IList<JsonNode> || IsArraySegment(value);
        }

        private static bool TryGetDictionaryEntries(
            object value,
            out List<KeyValuePair<object, object?>> entries)
        {
            if (value is IDictionary dictionary)
            {
                entries = new List<KeyValuePair<object, object?>>(dictionary.Count);
                foreach (DictionaryEntry entry in dictionary)
                {
                    if (entry.Key is null)
                    {
                        return false;
                    }

                    entries.Add(new KeyValuePair<object, object?>(entry.Key, entry.Value));
                }

                return true;
            }

            if (value is IReadOnlyDictionary<string, object?> readOnlyDictionary)
            {
                entries = CopyDictionaryEntries(readOnlyDictionary);
                return true;
            }

            if (value is IDictionary<string, object?> genericDictionary)
            {
                entries = CopyDictionaryEntries(genericDictionary);
                return true;
            }

            // Generic-only dictionary implementations are not necessarily also
            // non-generic IDictionary implementations. Dispatch the value types
            // used by the OpenAPI object model without reflection so trimming
            // and NativeAOT can preserve the required interface implementations.
            if (value is IReadOnlyDictionary<string, IOpenApiSchema> readOnlySchemas)
            {
                entries = CopyDictionaryEntries(readOnlySchemas);
                return true;
            }

            if (value is IDictionary<string, IOpenApiSchema> schemas)
            {
                entries = CopyDictionaryEntries(schemas);
                return true;
            }

            if (value is IReadOnlyDictionary<string, IOpenApiExtension> readOnlyExtensions)
            {
                entries = CopyDictionaryEntries(readOnlyExtensions);
                return true;
            }

            if (value is IDictionary<string, IOpenApiExtension> extensions)
            {
                entries = CopyDictionaryEntries(extensions);
                return true;
            }

            if (value is IReadOnlyDictionary<string, JsonNode> readOnlyNodes)
            {
                entries = CopyDictionaryEntries(readOnlyNodes);
                return true;
            }

            if (value is IDictionary<string, JsonNode> nodes)
            {
                entries = CopyDictionaryEntries(nodes);
                return true;
            }

            if (value is IReadOnlyDictionary<string, bool> readOnlyBooleans)
            {
                entries = CopyDictionaryEntries(readOnlyBooleans);
                return true;
            }

            if (value is IDictionary<string, bool> booleans)
            {
                entries = CopyDictionaryEntries(booleans);
                return true;
            }

            if (value is IReadOnlyDictionary<string, HashSet<string>> readOnlyStringSets)
            {
                entries = CopyDictionaryEntries(readOnlyStringSets);
                return true;
            }

            if (value is IDictionary<string, HashSet<string>> stringSets)
            {
                entries = CopyDictionaryEntries(stringSets);
                return true;
            }

            entries = null!;
            return false;
        }

        private static List<KeyValuePair<object, object?>> CopyDictionaryEntries<TValue>(
            IEnumerable<KeyValuePair<string, TValue>> dictionary)
        {
            var entries = new List<KeyValuePair<object, object?>>();
            foreach (var entry in dictionary)
            {
                entries.Add(new KeyValuePair<object, object?>(entry.Key, entry.Value));
            }

            return entries;
        }

        private static bool AreJsonSchemaReferencesEqual(
            JsonSchemaReference left,
            JsonSchemaReference right,
            HashSet<ReferencePair> visited)
        {
            return AreEqual(left.ReferenceV3, right.ReferenceV3, visited) &&
                AreEqual(left.Type, right.Type, visited) &&
                AreEqual(left.Id, right.Id, visited) &&
                AreEqual(left.ExternalResource, right.ExternalResource, visited) &&
                AreEqual(left.IsFragment, right.IsFragment, visited) &&
                AreEqual(left.Description, right.Description, visited) &&
                AreEqual(left.Default, right.Default, visited) &&
                AreEqual(left.Title, right.Title, visited) &&
                AreEqual(left.Deprecated, right.Deprecated, visited) &&
                AreEqual(left.ReadOnly, right.ReadOnly, visited) &&
                AreEqual(left.WriteOnly, right.WriteOnly, visited) &&
                AreEqual(left.Examples, right.Examples, visited) &&
                AreEqual(left.Extensions, right.Extensions, visited) &&
                AreEqual(left.SchemaId, right.SchemaId, visited) &&
                AreEqual(left.Schema, right.Schema, visited) &&
                AreEqual(left.Comment, right.Comment, visited) &&
                AreEqual(left.Vocabulary, right.Vocabulary, visited) &&
                AreEqual(left.DynamicRef, right.DynamicRef, visited) &&
                AreEqual(left.DynamicAnchor, right.DynamicAnchor, visited) &&
                AreEqual(left.Definitions, right.Definitions, visited) &&
                AreEqual(left.Anchor, right.Anchor, visited) &&
                AreEqual(left.ExclusiveMaximum, right.ExclusiveMaximum, visited) &&
                AreEqual(left.ExclusiveMinimum, right.ExclusiveMinimum, visited) &&
                AreEqual(left.SchemaType, right.SchemaType, visited) &&
                AreEqual(left.Format, right.Format, visited) &&
                AreEqual(left.Maximum, right.Maximum, visited) &&
                AreEqual(left.Minimum, right.Minimum, visited) &&
                AreEqual(left.MaxLength, right.MaxLength, visited) &&
                AreEqual(left.MinLength, right.MinLength, visited) &&
                AreEqual(left.Pattern, right.Pattern, visited) &&
                AreEqual(left.MultipleOf, right.MultipleOf, visited) &&
                AreEqual(left.AllOf, right.AllOf, visited) &&
                AreEqual(left.OneOf, right.OneOf, visited) &&
                AreEqual(left.AnyOf, right.AnyOf, visited) &&
                AreEqual(left.Not, right.Not, visited) &&
                AreEqual(left.Required, right.Required, visited) &&
                AreEqual(left.Items, right.Items, visited) &&
                AreEqual(left.MaxItems, right.MaxItems, visited) &&
                AreEqual(left.MinItems, right.MinItems, visited) &&
                AreEqual(left.UniqueItems, right.UniqueItems, visited) &&
                AreEqual(left.Contains, right.Contains, visited) &&
                AreEqual(left.MaxContains, right.MaxContains, visited) &&
                AreEqual(left.MinContains, right.MinContains, visited) &&
                AreEqual(left.Properties, right.Properties, visited) &&
                AreEqual(left.PatternProperties, right.PatternProperties, visited) &&
                AreEqual(left.MaxProperties, right.MaxProperties, visited) &&
                AreEqual(left.MinProperties, right.MinProperties, visited) &&
                AreEqual(left.AdditionalPropertiesAllowed, right.AdditionalPropertiesAllowed, visited) &&
                AreEqual(left.AdditionalProperties, right.AdditionalProperties, visited) &&
                AreEqual(left.Discriminator, right.Discriminator, visited) &&
#pragma warning disable CS0618
                AreEqual(left.Example, right.Example, visited) &&
#pragma warning restore CS0618
                AreEqual(left.Enum, right.Enum, visited) &&
                AreEqual(left.UnevaluatedProperties, right.UnevaluatedProperties, visited) &&
                AreEqual(left.UnevaluatedPropertiesSchema, right.UnevaluatedPropertiesSchema, visited) &&
                AreEqual(left.ExternalDocs, right.ExternalDocs, visited) &&
                AreEqual(left.Xml, right.Xml, visited) &&
                AreEqual(left.UnrecognizedKeywords, right.UnrecognizedKeywords, visited) &&
                AreEqual(left.DependentRequired, right.DependentRequired, visited) &&
                AreEqual(left.ContentEncoding, right.ContentEncoding, visited) &&
                AreEqual(left.ContentMediaType, right.ContentMediaType, visited) &&
                AreEqual(left.ContentSchema, right.ContentSchema, visited) &&
                AreEqual(left.PropertyNames, right.PropertyNames, visited) &&
                AreEqual(left.DependentSchemas, right.DependentSchemas, visited) &&
                AreEqual(left.If, right.If, visited) &&
                AreEqual(left.Then, right.Then, visited) &&
                AreEqual(left.Else, right.Else, visited) &&
                AreEqual(left.Const, right.Const, visited) &&
                left.WasConstExplicitlySet == right.WasConstExplicitlySet;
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
