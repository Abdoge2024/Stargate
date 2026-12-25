using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Repositories.interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;
using System.Text.Json;

namespace ACTS.API.UnitTestings
{
    public class AstronautDutyControllerTests
    {
        private readonly Mock<IPerson> _person = new();
        private readonly Mock<IAstronaut> _astronaut = new();
        private readonly AstronautDutyController _controller;

        public AstronautDutyControllerTests()
        {
            _controller = new AstronautDutyController(
                _person.Object, _astronaut.Object, TestHelpers.CreateMapper());
        }

        private static AstronautDutyRequestDTO NewDuty(string name = "Tom Reed") => new()
        {
            Name = name,
            Rank = "1LT",
            DutyTitle = "Pilot",
            DutyStartDate = new DateTime(2024, 1, 15)
        };

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetDuties_ReturnsThePersonAndTheirDuties()
        {
            _person.Setup(p => p.GetPersonByName("David Chen"))
                .ReturnsAsync(TestHelpers.RetiredAstronaut());
            _astronaut.Setup(a => a.GetDutiesAsync(4)).ReturnsAsync(new List<AstronautDuty>
            {
                new() { Id = 7, PersonId = 4, Rank = "COL", DutyTitle = "RETIRED",
                        DutyStartDate = new DateTime(2023, 1, 1) },
                new() { Id = 6, PersonId = 4, Rank = "COL", DutyTitle = "Commander",
                        DutyStartDate = new DateTime(2014, 6, 1),
                        DutyEndDate = new DateTime(2022, 12, 31) }
            });

            var result = Assert.IsType<OkObjectResult>(
                await _controller.GetAstronautDutiesByName("David Chen"));

            var body = TestHelpers.Body(result);
            var duties = body.GetProperty("astronautDuties");
            Assert.Equal("David Chen", body.GetProperty("person").GetProperty("name").GetString());
            Assert.Equal(2, duties.GetArrayLength());
            Assert.Equal("RETIRED", duties[0].GetProperty("dutyTitle").GetString());
            Assert.Equal(JsonValueKind.Null, duties[0].GetProperty("dutyEndDate").ValueKind);
            Assert.Equal(new DateTime(2022, 12, 31), duties[1].GetProperty("dutyEndDate").GetDateTime());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetDuties_ReturnsEmptyList_ForNonAstronaut()
        {
            _person.Setup(p => p.GetPersonByName("Jane Doe"))
                .ReturnsAsync(TestHelpers.NonAstronaut());
            _astronaut.Setup(a => a.GetDutiesAsync(2)).ReturnsAsync(new List<AstronautDuty>());

            var result = Assert.IsType<OkObjectResult>(
                await _controller.GetAstronautDutiesByName("Jane Doe"));

            Assert.Equal(0, TestHelpers.Body(result)
                .GetProperty("astronautDuties").GetArrayLength());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetDuties_Returns404_AndSkipsTheDutySearch_WhenNameIsUnknown()
        {
            _person.Setup(p => p.GetPersonByName("Nobody")).ReturnsAsync((Person?)null);

            var result = Assert.IsType<NotFoundObjectResult>(
                await _controller.GetAstronautDutiesByName("Nobody"));

            Assert.Contains("Nobody", TestHelpers.Body(result).GetProperty("message").GetString());
            _astronaut.Verify(a => a.GetDutiesAsync(It.IsAny<int>()), Times.Never);
        }
        /// <summary>
        /// /
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task CreateDuty_Returns201_WithTheNewId()
        {
            _astronaut.Setup(a => a.AddDutyAsync(
                    "Tom Reed", "1LT", "Pilot", new DateTime(2024, 1, 15)))
                .ReturnsAsync(new AstronautDuty { Id = 11 });

            var result = Assert.IsType<CreatedAtActionResult>(
                await _controller.CreateAstronautDuty(NewDuty()));

            Assert.Equal(nameof(AstronautDutyController.GetAstronautDutiesByName), result.ActionName);
            Assert.Equal("Tom Reed", result.RouteValues!["name"]);
            Assert.Equal(11, TestHelpers.Body(result).GetProperty("id").GetInt32());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task CreateDuty_LetsNotFoundErrorReachTheMiddleware()
        {
            _astronaut.Setup(a => a.AddDutyAsync("Nobody", It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new KeyNotFoundException("'Nobody' was not found."));

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _controller.CreateAstronautDuty(NewDuty("Nobody")));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task CreateDuty_LetsRuleErrorReachTheMiddleware()
        {
            _astronaut.Setup(a => a.AddDutyAsync(It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<DateTime>()))
                .ThrowsAsync(new InvalidOperationException("'Tom Reed' is already retired."));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _controller.CreateAstronautDuty(NewDuty()));
        }
    }
}