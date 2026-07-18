#if !MONGODB
using KittsPlayerAnalyticsSystem.Features.Enums;
using KittsPlayerAnalyticsSystem.Features.Models;
using LabApi.Loader;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KittsPlayerAnalyticsSystem.Features.Database;

internal static class DatabaseJson
{
    private static List<PlayerAnalyticData> _jsonCache = [];
    private static string JsonFilePath => Path.Combine(
        KittsPlayerAnalyticsSystem.Instance.GetConfigDirectory().FullName, "PlayerAnalytics.json");

    public static void Init() =>
        LoadJsonCache();

    public static void Stop()
    {
        SaveJsonCache();
        _jsonCache.Clear();
    }

    private static void EnsureJsonFile()
    {
        string dir = KittsPlayerAnalyticsSystem.Instance.GetConfigDirectory().FullName;

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(JsonFilePath))
            File.WriteAllText(JsonFilePath, "[]");
    }

    private static void LoadJsonCache()
    {
        try
        {
            EnsureJsonFile();

            List<PlayerAnalyticData> jsonCache = JsonConvert.DeserializeObject<List<PlayerAnalyticData>>(File.ReadAllText(JsonFilePath));
            if (jsonCache != null)
                _jsonCache = jsonCache;
        }
        catch (Exception e)
        {
            Log.Error("DatabaseJson.LoadJsonCache", $"Error loading JSON cache: {e.Message}");
            Log.Debug("DatabaseJson.LoadJsonCache", e.ToString());
        }
    }

    private static void SaveJsonCache()
    {
        try
        {
            File.WriteAllText(JsonFilePath, JsonConvert.SerializeObject(_jsonCache, Formatting.Indented));
        }
        catch (Exception e)
        {
            Log.Error("DatabaseJson.SaveJsonCache", $"Error saving JSON cache: {e.Message}");
            Log.Debug("DatabaseJson.SaveJsonCache", e.ToString());
        }
    }

    public static void AddPlayerAnalytic(PlayerAnalyticData playerAnalyticData)
    {
        _jsonCache.Add(playerAnalyticData);
        SaveJsonCache();
    }

    public static IReadOnlyList<PlayerAnalyticData> GetPlayerAnalytics(TimePeriod period, PlayerAnalyticsType type)
    {
        DateTime fromDate = GetFromDate(period);

        return _jsonCache
            .Where(a =>
                a.Type == type.ToString() &&
                a.Date >= fromDate
            )
            .ToList()
            .AsReadOnly();
    }

    private static DateTime GetFromDate(TimePeriod period) =>
        period switch
        {
            TimePeriod.OneDay => DateTime.UtcNow.AddDays(-1),
            TimePeriod.ThreeDays => DateTime.UtcNow.AddDays(-3),
            TimePeriod.OneWeek => DateTime.UtcNow.AddDays(-7),
            TimePeriod.ThreeWeeks => DateTime.UtcNow.AddDays(-21),
            TimePeriod.OneMonth => DateTime.UtcNow.AddMonths(-1),
            TimePeriod.ThreeMonths => DateTime.UtcNow.AddMonths(-3),
            TimePeriod.SixMonths => DateTime.UtcNow.AddMonths(-6),
            TimePeriod.OneYear => DateTime.UtcNow.AddYears(-1),
            TimePeriod.All => DateTime.MinValue,
            _ => DateTime.UtcNow.AddDays(-1)
        };
}
#endif
