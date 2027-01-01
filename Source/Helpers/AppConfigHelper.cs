using System;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;

namespace TrayToolkit.Helpers
{
    public static class AppConfigHelper
    {
        private static string configPath = getConfigPath();
        private static NameValueCollection cfg;


        /// <summary>
        /// The settings are stored next to the app, only the Store apps use the user's profile as their folder is read-only
        /// </summary>
        private static string getConfigPath()
        {
            var name = Assembly.GetEntryAssembly().GetName().Name;
            var folder = FileSystemHelper.AppFolder.Contains("WindowsApps")
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), name)
                : FileSystemHelper.AppFolder;

            return Path.Combine(folder, name + ".ini");
        }


        public static bool Exists()
        {
            return File.Exists(configPath);
        }


        public static string Get(string key)
        {
            if (cfg == null)
                load();
            return cfg?[key];
        }


        public static T Get<T>(string key)
            where T : struct
        {
            return Get<T>(key, default(T));
        }


        public static T Get<T>(string key, T defaultValue)
            where T: struct
        {
            var value = Get(key);

            if (typeof(T).IsEnum)
                return Enum.TryParse<T>(value?.ToString(), out T result) ? result : defaultValue;

            return value == null
                ? defaultValue
                : (T)Convert.ChangeType(value, typeof(T));
        }


        public static void Set(string key, object value = null)
        {
            if (cfg == null)
                cfg = new NameValueCollection();

            if (value == null)
                cfg.Remove(key);
            else
                cfg[key] = value.ToString();

            save();
        }


        private static void load()
        {
            cfg = IniHelper.ReadFile(configPath);
        }

        private static void save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(configPath));
            IniHelper.WriteFile(configPath, cfg);
        }
    }
}
