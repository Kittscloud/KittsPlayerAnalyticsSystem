#if MONGODB
using MongoDB.Bson.Serialization.Attributes;
#endif
using System;

namespace KittsPlayerAnalyticsSystem.Features.Models;

public sealed class PlayerAnalyticData
{
#if MONGODB
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string ObjectId = null;

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
#endif
    public DateTime Date = DateTime.UtcNow;

    public string PlayerName;
    public string UserId;

    public string Type;
}
