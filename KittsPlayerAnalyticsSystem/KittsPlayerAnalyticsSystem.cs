using KittsPlayerAnalyticsSystem.Features;
using KittsPlayerAnalyticsSystem.Features.Database;
using KittsPlayerAnalyticsSystem.Features.Events;
using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using System;

namespace KittsPlayerAnalyticsSystem;

public class KittsPlayerAnalyticsSystem : Plugin
{
    public static Plugin Instance { get; private set; }

    public override string Name { get; } = "KittsPlayerAnalyticsSystem";
    public override string Author { get; } = "Kittscloud";
    public override string Description { get; } = "";
    public override LoadPriority Priority { get; } = LoadPriority.High;
    public override Version Version { get; } = new Version(0, 1, 0);
    public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);

    public static Config Config { get; set; }
    private bool _errorLoadingConfig = false;

    private PlayerAnalyticEvents _playerAnalyticEvents;

    public override void Enable()
    {
        Instance = this;

        if (_errorLoadingConfig)
            Log.Error("Invalid config file, check config file or generate a new one.");

        if (!Config.IsEnabled)
            return;

#if MONGODB
        DatabaseMongo.Init();
#else
        DatabaseJson.Init();
#endif

        _playerAnalyticEvents = new();

        CustomHandlersManager.RegisterEventsHandler(_playerAnalyticEvents);

        Log.Send($"Successfully Enabled {Name}@{Version}", colour: ConsoleColor.Green);
    }

    public override void Disable()
    {
        this.SaveConfig(Config, "config.yml");

        CustomHandlersManager.UnregisterEventsHandler(_playerAnalyticEvents);

        _playerAnalyticEvents = null;

#if MONGODB
        DatabaseMongo.Stop();
#else
        DatabaseJson.Stop();
#endif

        Instance = null;

        Log.Send($"Successfully Disabled {Name}@{Version}", colour: ConsoleColor.Green);
    }

    public override void LoadConfigs()
    {
        _errorLoadingConfig = !this.TryLoadConfig("config.yml", out Config config);
        Config = config ?? new Config();

        base.LoadConfigs();
    }
}