#if MONGODB
using KittsPlayerAnalyticsSystem.Features.Enums;
using KittsPlayerAnalyticsSystem.Features.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;

namespace KittsPlayerAnalyticsSystem.Features.Database;

internal static class DatabaseMongo
{
    private static MongoClient _client;
    private static IMongoDatabase _db;
    private static IMongoCollection<PlayerAnalyticData> _playerAnalyticDataCollection;

    public static void Init()
    {
        _client = new MongoClient(KittsPlayerAnalyticsSystem.Config.MongoDBURI);
        _db = _client.GetDatabase(KittsPlayerAnalyticsSystem.Config.MongoDBName);
        _playerAnalyticDataCollection = _db.GetCollection<PlayerAnalyticData>(KittsPlayerAnalyticsSystem.Config.MongoDBCollectionName);

        CreateIndexes();
    }

    private static void CreateIndexes()
    {
        _playerAnalyticDataCollection.Indexes.CreateOne(
            new CreateIndexModel<PlayerAnalyticData>(
                Builders<PlayerAnalyticData>.IndexKeys
                    .Ascending(a => a.Type)
                    .Descending(a => a.Date)
            )
        );
    }

    public static void Stop()
    {
        _playerAnalyticDataCollection = null;
        _client = null;
        _db = null;
    }

    public static void AddPlayerAnalytic(PlayerAnalyticData playerAnalyticData) =>
        _playerAnalyticDataCollection.InsertOne(playerAnalyticData);

    public static IReadOnlyList<PlayerAnalyticData> GetPlayerAnalytics(TimePeriod period, PlayerAnalyticsType type)
    {
        DateTime fromDate = GetFromDate(period);

        FilterDefinition<PlayerAnalyticData> filter = Builders<PlayerAnalyticData>.Filter.And(
            Builders<PlayerAnalyticData>.Filter.Eq(a => a.Type, type.ToString()),
            Builders<PlayerAnalyticData>.Filter.Gte(a => a.Date, fromDate)
        );

        return _playerAnalyticDataCollection
            .Find(filter)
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
