using KittsPlayerAnalyticsSystem.Features.Database;
using KittsPlayerAnalyticsSystem.Features.Enums;
using KittsPlayerAnalyticsSystem.Features.Models;
using LabApi.Features.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KittsPlayerAnalyticsSystem.Features;

public static class PlayerAnalyticsManager
{
    #region Adding PlayerAnalytic
    /// <summary>
    /// Action called when an <see cref="PlayerAnalyticData"/> is added.
    /// </summary>
    public static event Action<PlayerAnalyticData> PlayerAnalyticAdded;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="player"><see cref="Player"/> to add analytic to</param>
    /// <param name="type"><see cref="PlayerAnalyticsType"/> of analytic added</param>
    public static void AddPlayerAnalytic(this Player player, PlayerAnalyticsType type)
    {
        if (player.ReferenceHub.authManager.DoNotTrack)
            return;

        PlayerAnalyticData playerAnalyticData = new()
        {
            PlayerName = player.DisplayName,
            UserId = player.UserId,
            Type = type.ToString(),
            Date = DateTime.UtcNow
        };

#if MONGODB
        DatabaseMongo.AddPlayerAnalytic(playerAnalyticData);
#else
        DatabaseJson.AddPlayerAnalytic(playerAnalyticData);
#endif

        PlayerAnalyticAdded?.Invoke(playerAnalyticData);

        Log.Debug("Database.AddInfraction", $"Player analytic of {type} added to {player.DisplayName}");
    }
    #endregion

    #region Getting PlayerAnalytics
    /// <summary>
    /// Gets a list of all <see cref="PlayerAnalyticData"/>.
    /// </summary>
    /// <param name="period">Time period of <see cref="PlayerAnalyticData"/>s</param>
    /// <param name="type">Type of <see cref="PlayerAnalyticData"/></param>
    /// <returns>List of <see cref="PlayerAnalyticData"/>s matching time period and type.</returns>
    public static IReadOnlyList<PlayerAnalyticData> GetPlayerAnalytics(TimePeriod period, PlayerAnalyticsType type)
    {
#if MONGODB
        return DatabaseMongo.GetPlayerAnalytics(period, type);
#else
        return DatabaseJson.GetPlayerAnalytics(period, type);
#endif
    }

    /// <summary>
    /// Gets a list of all <see cref="PlayerAnalyticData"/> matching the time period.
    /// </summary>
    /// <param name="period">Time period of <see cref="PlayerAnalyticData"/>s</param>
    /// <returns>List of all <see cref="PlayerAnalyticData"/>s matching time period.</returns>
    public static IReadOnlyList<PlayerAnalyticData> GetPlayerAnalytics(TimePeriod period)
    {
        IReadOnlyList<PlayerAnalyticData> playerAnalyticDatas = [];

        foreach (PlayerAnalyticsType t in EnumUtils<PlayerAnalyticsType>.Values)
        {
#if MONGODB
            playerAnalyticDatas.Concat(DatabaseMongo.GetPlayerAnalytics(period, t));
#else
            playerAnalyticDatas.Concat(DatabaseJson.GetPlayerAnalytics(period, t));
#endif
        }

        return playerAnalyticDatas;
    }

    /// <summary>
    /// Gets a pretty string of target <see cref="PlayerAnalyticData"/>.
    /// </summary>
    /// <param name="analyticData">Target <see cref="PlayerAnalyticData"/>.</param>
    /// <returns>Pretty string of target <see cref="PlayerAnalyticData"/>.</returns>
    public static string GetPrettyPlayerAnalytic(PlayerAnalyticData analyticData) =>
        $"{analyticData.Type} | " +
        $"Date: {analyticData.Date:yyyy-MM-dd HH:mm} | " +
        $"Player: {analyticData.PlayerName} ({analyticData.UserId})";

    /// <summary>
    /// Gets a pretty string from a list of <see cref="PlayerAnalyticData"/>s.
    /// </summary>
    /// <param name="analyticDatas">List of <see cref="PlayerAnalyticData"/>s.</param>
    /// <returns>Pretty string from analytics list.</returns>
    public static string GetPrettyPlayerAnalytics(List<PlayerAnalyticData> analyticDatas)
    {
        if (analyticDatas.Count == 0)
            return "No analytics found.";

        StringBuilder sb = new();
        int index = 1;

        foreach (PlayerAnalyticData a in analyticDatas)
        {
            sb.AppendLine($"[{index}] {GetPrettyPlayerAnalytic(a)}");
            index++;
        }

        return sb.ToString().TrimEnd();
    }

    /// <summary>
    /// Gets a pretty string of all analytics matching the time period and type.
    /// </summary>
    /// <param name="period">Time period of analytics.</param>
    /// <param name="type">Analytics type.</param>
    /// <returns>Pretty string of analytics.</returns>
    public static string GetPrettyPlayerAnalytics(TimePeriod period, PlayerAnalyticsType type)
    {
#if MONGODB
        return GetPrettyPlayerAnalytics([.. DatabaseMongo.GetPlayerAnalytics(period, type)]);
#else
        return GetPrettyPlayerAnalytics([.. DatabaseJson.GetPlayerAnalytics(period, type)]);
#endif
    }

    /// <summary>
    /// Gets a pretty string of all analytics matching the time period.
    /// </summary>
    /// <param name="period">Target <see cref="TimePeriod"/>.</param>
    /// <returns>Pretty string of player analytics.</returns>
    public static string GetPrettyPlayerAnalytics(TimePeriod period) =>
        GetPrettyPlayerAnalytics([.. GetPlayerAnalytics(period)]);

    /// <summary>
    /// Gets a pretty coloured string of target <see cref="PlayerAnalyticData"/>.
    /// </summary>
    /// <param name="analyticData">Target <see cref="PlayerAnalyticData"/>.</param>
    /// <returns>Pretty coloured string of target <see cref="PlayerAnalyticData"/>.</returns>
    public static string GetPrettyColouredPlayerAnalytic(PlayerAnalyticData analyticData) =>
        $"<color=yellow>{analyticData.Type}</color> | " +
        $"<color=#00FFFF>{analyticData.Date:yyyy-MM-dd HH:mm}</color> | " +
        $"<color=#FFA500>{analyticData.PlayerName}</color> <color=grey>({analyticData.UserId})</color>";

    /// <summary>
    /// Gets a pretty coloured string from a list of <see cref="PlayerAnalyticData"/>s.
    /// </summary>
    /// <param name="analyticDatas">List of <see cref="PlayerAnalyticData"/>s.</param>
    /// <returns>Pretty coloured string from analytics list.</returns>
    public static string GetPrettyColouredPlayerAnalytics(List<PlayerAnalyticData> analyticDatas)
    {
        if (analyticDatas.Count == 0)
            return "<color=green>No analytics found.</color>";

        StringBuilder sb = new();
        int index = 1;

        foreach (PlayerAnalyticData a in analyticDatas)
        {
            sb.AppendLine(
            $"<color=#AAAAAA>[{index}]</color> {GetPrettyColouredPlayerAnalytic(a)}");
            index++;
        }

        return sb.ToString().TrimEnd();
    }

    /// <summary>
    /// Gets a pretty coloured string of all <see cref="PlayerAnalyticData"/>s matching the time period and type
    /// </summary>
    /// <param name="period">Time period of analytics.</param>
    /// <param name="type">Analytics type.</param>
    /// <returns>Pretty coloured string of analytics.</returns>
    public static string GetPrettyColouredPlayerAnalytics(TimePeriod period, PlayerAnalyticsType type)
    {
#if MONGODB
        return GetPrettyColouredPlayerAnalytics([.. DatabaseMongo.GetPlayerAnalytics(period, type)]);
#else
        return GetPrettyColouredPlayerAnalytics([.. DatabaseJson.GetPlayerAnalytics(period, type)]);
#endif
    }

    /// <summary>
    /// Gets a pretty coloured string of all <see cref="PlayerAnalyticData"/>s matching time period.
    /// </summary>
    /// <param name="period">Target <see cref="TimePeriod"/>.</param>
    /// <returns>Pretty coloured string of player analytics.</returns>
    public static string GetPrettyColouredPlayerAnalytics(TimePeriod period) =>
        GetPrettyColouredPlayerAnalytics([.. GetPlayerAnalytics(period)]);
    #endregion
}
