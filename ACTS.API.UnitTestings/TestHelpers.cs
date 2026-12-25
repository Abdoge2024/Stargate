using System.Text.Json;
using ACTS.API.Business.Data.Entities;
using ACTS.API.Mapper;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace ACTS.API.UnitTestings
{
    internal static class TestHelpers
    {
        // Uses the real mapping profile, so mapping mistakes fail these tests too
        public static IMapper CreateMapper() =>
            new MapperConfiguration(
                cfg => cfg.AddProfile<ActsProfile>(),
                NullLoggerFactory.Instance).CreateMapper();

        // Turns a controller result into JSON, the way an API caller sees it
        public static JsonElement Body(ObjectResult result) =>
            JsonSerializer.SerializeToElement(
                result.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        public static Person NonAstronaut() => new() { Id = 2, Name = "Jane Doe" };

        public static Person RetiredAstronaut() => new()
        {
            Id = 4,
            Name = "David Chen",
            AstronautDetail = new AstronautDetail
            {
                Id = 3,
                PersonId = 4,
                CurrentRank = "COL",
                CurrentDutyTitle = "RETIRED",
                CareerStartDate = new DateTime(2008, 2, 1),
                CareerEndDate = new DateTime(2022, 12, 31)
            }
        };
    }
}