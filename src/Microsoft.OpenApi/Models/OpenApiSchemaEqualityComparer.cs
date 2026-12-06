using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        private static readonly Type[] s_structuralTypes =
        {
            typeof(OpenApiSchema),
            typeof(OpenApiDiscriminator),
            typeof(OpenApiExternalDocs),
            typeof(OpenApiXml)
        };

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

            // Hash the scalar fields. Equal schemas necessarily share these values.
            // Deliberately exclude recursive members so cyclic graphs remain safe.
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

        private static bool AreEqual(
            object? x,
            object? y,
            HashSet<ReferencePair> visited)
        {
            if (ReferenceEquals(x, y))
            {
                return true;
            }

            if (x is null || y is null || x.GetType() != y.GetType())
            {
                return false;
            }

            if (x is JsonNode xNode && y is JsonNode yNode)
            {
                return JsonNode.DeepEquals(xNode, yNode);
            }

            // Extensions do not define a structural equality contract.
            if (x is IOpenApiExtension || y is IOpenApiExtension)
            {
                return ReferenceEquals(x, y);
            }

            // Track reference pairs before traversing schemas or collections.
            // This prevents recursive schema graphs from causing stack overflows.
            if (!x.GetType().IsValueType &&
                !visited.Add(new ReferencePair(x, y)))
            {
                return true;
            }

            // Non-OpenApiSchema implementations are reference holders. Their getters
            // may resolve references against a document or have side effects.
            // Concrete OpenApiSchema instances continue to structural comparison below.
            if ((x is IOpenApiSchema || y is IOpenApiSchema) &&
                (x is not OpenApiSchema || y is not OpenApiSchema))
            {
                return ReferenceEquals(x, y);
            }

            if (x is IDictionary xDictionary && y is IDictionary yDictionary)
            {
                if (xDictionary.Count != yDictionary.Count)
                {
                    return false;
                }

                foreach (DictionaryEntry entry in xDictionary)
                {
                    if (!yDictionary.Contains(entry.Key) ||
                        !AreEqual(entry.Value, yDictionary[entry.Key], visited))
                    {
                        return false;
                    }
                }

                return true;
            }

            if (x is ISet<string> xSet && y is ISet<string> ySet)
            {
                return xSet.SetEquals(ySet);
            }

            if (x is IEnumerable xEnumerable && y is IEnumerable yEnumerable &&
                x is not string)
            {
                var xEnumerator = xEnumerable.GetEnumerator();
                var yEnumerator = yEnumerable.GetEnumerator();

                try
                {
                    while (true)
                    {
                        var hasX = xEnumerator.MoveNext();
                        var hasY = yEnumerator.MoveNext();

                        if (hasX != hasY)
                        {
                            return false;
                        }

                        if (!hasX)
                        {
                            return true;
                        }

                        if (!AreEqual(xEnumerator.Current, yEnumerator.Current, visited))
                        {
                            return false;
                        }
                    }
                }
                finally
                {
                    (xEnumerator as IDisposable)?.Dispose();
                    (yEnumerator as IDisposable)?.Dispose();
                }
            }

            var type = x.GetType();

            if (!s_structuralTypes.Contains(type))
            {
                return x.Equals(y);
            }

            foreach (var property in GetComparableProperties(type))
            {
                if (!AreEqual(
                    property.GetValue(x),
                    property.GetValue(y),
                    visited))
                {
                    return false;
                }
            }

            if (x is OpenApiSchema leftSchema && y is OpenApiSchema rightSchema)
            {
                return leftSchema.IsExclusiveMaximum == rightSchema.IsExclusiveMaximum &&
                       leftSchema.IsExclusiveMinimum == rightSchema.IsExclusiveMinimum &&
                       leftSchema.WasConstExplicitlySet == rightSchema.WasConstExplicitlySet;
            }

            return true;
        }

        private static IEnumerable<PropertyInfo> GetComparableProperties(Type type)
        {
#pragma warning disable IL2070 // These are fixed OpenAPI model types whose public properties are compared.
            return type
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
#pragma warning restore IL2070
                .Where(property =>
                    property.CanRead &&
                    property.GetIndexParameters().Length == 0)
                .OrderBy(property => property.Name, StringComparer.Ordinal);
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
                return ReferenceEquals(_x, other._x) &&
                       ReferenceEquals(_y, other._y);
            }

            public override bool Equals(object? obj)
            {
                return obj is ReferencePair other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return (RuntimeHelpers.GetHashCode(_x) * 397) ^
                           RuntimeHelpers.GetHashCode(_y);
                }
            }
        }
    }
}