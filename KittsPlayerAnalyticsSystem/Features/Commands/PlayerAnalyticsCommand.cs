using CommandSystem;
using KittsPlayerAnalyticsSystem.Features.Enums;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KittsPlayerAnalyticsSystem.Features.Commands;

[CommandHandler(typeof(ClientCommandHandler))]
[CommandHandler(typeof(RemoteAdminCommandHandler))]
internal sealed class PlayerAnalyticsCommand : ICommand
{
    public string Command { get; } = "playeranalytics";
    public string[] Aliases { get; } = ["analytics", "panalytic", "panalytics", "pa"];
    public string Description { get; } = "View Player Analytics";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (!sender.HasPermissions(KittsPlayerAnalyticsSystem.Config.PlayerAnalyticsPermission))
        {
            response = "<color=red>You do not have the required permissions.</color>";
            return false;
        }

        if (arguments.Count < 2)
        {
            response =
                "<color=yellow>Usage: playeranalytics " + "<type> <timeperiod>" + " </color>\n" +
                "<color=yellow>Types: joined, left, other, all</color>\n" +
                "<color=yellow>Periods: 1d, 3d, 1w, 3w, 1m, 3m, 6m, 1y, all</color>";
            return false;
        }

        string typeArg = arguments.At(0).ToLower();
        string timeArg = arguments.At(1).ToLower();

        PlayerAnalyticsType? typeFilter = typeArg switch
        {
            "joined" => PlayerAnalyticsType.Joined,
            "left" => PlayerAnalyticsType.Left,
            "other" => PlayerAnalyticsType.Other,
            "all" => null,
            _ => null
        };

        TimePeriod? periodFilter = timeArg switch
        {
            "1d" => TimePeriod.OneDay,
            "3d" => TimePeriod.ThreeDays,
            "1w" => TimePeriod.OneWeek,
            "3w" => TimePeriod.ThreeWeeks,
            "1m" => TimePeriod.OneMonth,
            "3m" => TimePeriod.ThreeMonths,
            "6m" => TimePeriod.SixMonths,
            "1y" => TimePeriod.OneYear,
            "all" => TimePeriod.All,
            _ => null
        };

        if (periodFilter == null)
        {
            response = $"Invalid time period '{timeArg}'. Use 1d, 3d, 1w, 3w, 1m, 3m, 6m, 1y, or all.";
            return false;
        }

        string output;

        if (typeFilter == null)
        {
            IEnumerable<PlayerAnalyticsType> allTypes = Enum.GetValues(typeof(PlayerAnalyticsType)).Cast<PlayerAnalyticsType>();
            output = $"Player Analytics (All Types) - Period: {periodFilter}\n";

            foreach (PlayerAnalyticsType t in allTypes)
                output += PlayerAnalyticsManager.GetPrettyColouredPlayerAnalytics(periodFilter.Value, t);
        }
        else
            output = PlayerAnalyticsManager.GetPrettyColouredPlayerAnalytics(periodFilter.Value, typeFilter.Value);

        response = output.Length > 7000 ? output[..7000] + "\n<color=red>[Output truncated]</color>" : output;
        Log.Debug("PlayerAnalyticsCommand", $"{Player.Get(sender)?.DisplayName ?? "Console"} ran playeranalytics {typeArg} {timeArg}");
        return true;
    }
}
