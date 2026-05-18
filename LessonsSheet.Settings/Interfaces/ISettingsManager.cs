using LessonsSheet.Dto.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace LessonsSheet.Settings.Interfaces
{
    /// <summary>
    /// Обрабатывает взаимодействие с данными-настройками из внешних источников
    /// </summary>
    public interface ISettingsManager
    {
        /// <summary>
        /// Получить настройку приложения по специальному ключу
        /// </summary>
        /// <param name="key">Относительно полный ключ вида "keyA:keyB: ... :keyX".</param>
        object AppSettingsGet(string key);

        T AppSettingsGet<T>(string key);

        /// <summary>
        /// Получить настройку конструктора по специальному ключу
        /// </summary>
        /// <param name="key">Относительно полный ключ вида "keyA:keyB: ... :keyX".</param>
        object ConstructorSettingsGet(string key);

        T ConstructorSettingsGet<T>(string key);

        List<SettingsGroup> GetAllSettings();

        bool SaveSettings(List<SettingsGroup> settingsGroups);
    }
}
