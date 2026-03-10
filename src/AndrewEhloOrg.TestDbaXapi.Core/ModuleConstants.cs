using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace AndrewEhloOrg.TestDbaXapi.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-dba-xapi:access";
            public const string Create = "test-dba-xapi:create";
            public const string Read = "test-dba-xapi:read";
            public const string Update = "test-dba-xapi:update";
            public const string Delete = "test-dba-xapi:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestDbaXapiEnabled { get; } = new()
            {
                Name = "TestDbaXapi.Enabled",
                GroupName = "TestDbaXapi|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestDbaXapiEnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
