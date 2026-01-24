using KittsPlayerAnalyticsSystem.Features.Enums;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;

namespace KittsPlayerAnalyticsSystem.Features.Events;

internal sealed class PlayerAnalyticEvents : CustomEventsHandler
{
    public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        if (!ev.Player.DoNotTrack)
            ev.Player.AddPlayerAnalytic(PlayerAnalyticsType.Joined);
    }

    public override void OnPlayerLeft(PlayerLeftEventArgs ev)
    {
        if (!ev.Player.DoNotTrack)
            ev.Player.AddPlayerAnalytic(PlayerAnalyticsType.Left);
    }
}

