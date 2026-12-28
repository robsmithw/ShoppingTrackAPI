using System.Collections.Generic;

using FluentAssertions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

using Moq;

using ShoppingTrackAPI.Configuration;

using Xunit;

namespace ShoppingTrackAPIUnitTest.LocalMode
{
    public class LocalModeSettingsTests
    {
        [Theory]
        [InlineData("Local", true)]
        [InlineData("UnitTesting", true)]
        [InlineData("Production", false)]
        [InlineData("Development", false)]
        public void OnIsEnabled_WithoutExplicitFlag_ShouldUseEnvironmentName(string environmentName, bool expected)
        {
            var environment = CreateEnvironment(environmentName);
            var config = CreateConfiguration();

            LocalModeSettings.IsEnabled(config, environment).Should().Be(expected);
        }

        [Theory]
        [InlineData("Local", "false", false)]
        [InlineData("Production", "true", true)]
        public void OnIsEnabled_WithExplicitFlag_ShouldOverrideEnvironmentName(
            string environmentName, string flag, bool expected)
        {
            var environment = CreateEnvironment(environmentName);
            var config = CreateConfiguration(new Dictionary<string, string>
            {
                { LocalModeSettings.EnabledKey, flag }
            });

            LocalModeSettings.IsEnabled(config, environment).Should().Be(expected);
        }

        private static IHostEnvironment CreateEnvironment(string name)
        {
            var mock = new Mock<IHostEnvironment>();
            mock.SetupGet(x => x.EnvironmentName).Returns(name);
            return mock.Object;
        }

        private static IConfiguration CreateConfiguration(Dictionary<string, string> values = null)
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(values ?? new Dictionary<string, string>())
                .Build();
        }
    }
}
