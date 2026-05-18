using LessonsSheet.Dto.Settings;
using LessonsSheet.Settings.Interfaces;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LessonsSheet.Settings
{
    ///<inheritdoc cref="ISettingsManager"/>
    public class JsonSettingsManager : ISettingsManager
    {
        private readonly string mFileName = $"{AppDomain.CurrentDomain.BaseDirectory}settings.json";

        private JToken mFileContent
        {
            get { return JToken.Parse(File.ReadAllText(mFileName)); }
            set { File.WriteAllText(mFileName, value.ToString()); }
        }

        public List<SettingsGroup> GetAllSettings()
        {
            var settingsGroups = mFileContent.ToObject<SettingsGroup[]>().ToList();
            // замена всех long на int
            foreach(var group in settingsGroups)
            {
                foreach(var setting in group.Settings)
                {
                    if (setting.Value.GetType() == typeof(long))
                        setting.Value = ToInt((long)setting.Value);
                }
            }
            return settingsGroups;
        }

        public bool SaveSettings(List<SettingsGroup> settingsGroups)
        {
            try
            {
                var token = JToken.FromObject(settingsGroups);
                mFileContent = token;

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public object ConstructorSettingsGet(string key)
        {
            return GetSetting("constructorSettings", key);
        }

        public T ConstructorSettingsGet<T>(string key)
        {
            return GetSetting<T>("constructorSettings", key);
            //return (T)ConstructorSettingsGet(key);
        }

        public object AppSettingsGet(string key)
        {
            return GetSetting("appSettings", key);
        }

        public T AppSettingsGet<T>(string key)
        {
            return GetSetting<T>("appSettings", key);
            //return (T)AppSettingsGet(key);
        }

        private T GetSetting<T>(string categoryKey, string key)
        {
            var result = GetSetting(categoryKey, key);
            if (typeof(T) == typeof(int)
                && result.GetType() == typeof(long))
                result = (int)result;
            else
                result = (T)result;

            return (T)result;
        }

        private object GetSetting(string categoryKey, string key)
        {
            try
            {
                var settingGroup = mFileContent.ToObject<SettingsGroup[]>().FirstOrDefault(sg => sg.CategoryKey == categoryKey);
                if (settingGroup == null)
                    throw new Exception("Указанная категория настроек не найдена");

                var result = settingGroup.Settings.FirstOrDefault(s => s.SettingKey == key);
                if (result != null)
                    return result.Value;
                else
                    throw new Exception("Указанная настройка не найдена");
            }
            catch(Exception ex)
            {
                throw new Exception($"Произошла ошибка в ходе получения значения настройки ({ex.Message})");
            }
        }

        private static int ToInt(long num)
        {
            return (int)num;
        }
    }
}
