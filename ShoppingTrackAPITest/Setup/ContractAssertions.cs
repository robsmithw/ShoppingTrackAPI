using System;
using System.Linq;
using System.Text.Json;

using Xunit;

namespace ShoppingTrackAPITest.Setup
{
    /// <summary>
    /// Assertions that pin the serialized JSON contract of API payloads to
    /// the baseline documented in docs/api-contract-baseline.md.
    /// </summary>
    public static class ContractAssertions
    {
        /// <param name="json">A JSON array payload; its first element's property
        /// names are compared with <paramref name="expectedProperties"/>.</param>
        public static void AssertArrayElementPropertySet(string json, params string[] expectedProperties)
        {
            AssertNotEmptyPayload(json);

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            Assert.Equal(JsonValueKind.Array, root.ValueKind);
            Assert.True(root.GetArrayLength() > 0, "expected at least one element to inspect");

            AssertPropertySet(root[0], expectedProperties);
        }

        /// <param name="json">A JSON object payload whose property names are
        /// compared with <paramref name="expectedProperties"/>.</param>
        public static void AssertObjectPropertySet(string json, params string[] expectedProperties)
        {
            AssertNotEmptyPayload(json);

            using var document = JsonDocument.Parse(json);
            AssertPropertySet(document.RootElement, expectedProperties);
        }

        private static void AssertPropertySet(JsonElement element, string[] expectedProperties)
        {
            Assert.Equal(JsonValueKind.Object, element.ValueKind);

            var actualProperties = element.EnumerateObject()
                .Select(property => property.Name)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToList();
            var expected = expectedProperties
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(expected, actualProperties);
        }

        private static void AssertNotEmptyPayload(string json)
        {
            Assert.False(string.IsNullOrWhiteSpace(json), "expected a JSON payload but the body was empty");
        }
    }
}
