using System.ComponentModel;

namespace KittsPlayerAnalyticsSystem;

public class Config
{
    /// <summary>
    /// Is plugin enabled.
    /// </summary>
    [Description("Is plugin enabled")]
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Sends debug logs to console.
    /// </summary>
    [Description("Sends debug logs to console")]
    public bool Debug { get; set; } = false;

#if MONGODB
    /// <summary>
    /// MongoDB URI.
    /// </summary>
    [Description("MongoDB URI")]
    public string MongoDBURI { get; set; } = "mongodb://username:password@ip:port/";

    /// <summary>
    /// MongoDB name.
    /// </summary>
    [Description("MongoDB name")]
    public string MongoDBName { get; set; } = "KittsPlayerAnalyticsSystem";

    /// <summary>
    /// MongoDB collection name.
    /// </summary>
    [Description("MongoDB collection name")]
    public string MongoDBCollectionName { get; set; } = "PlayerAnalyticsData";
#endif

    /// <summary>
    /// Permission for warn command.
    /// </summary>
    [Description("Permission for player analytics command")]
    public string PlayerAnalyticsPermission { get; set; } = "kts.playeranalytics";
}
