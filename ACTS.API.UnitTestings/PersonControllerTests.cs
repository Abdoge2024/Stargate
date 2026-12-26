using System.Text.Json;
using ACTS.API.Business.Data.Entities;
using ACTS.API.Business.Dtos;
using ACTS.API.Business.Repositories.interfaces;
using ACTS.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ACTS.API.UnitTestings
{
    public class PersonControllerTests
    {
        private readonly Mock<IPerson> _person = new();
        private readonly PersonController _controller;

        public PersonControllerTests()
        {
            _controller = new PersonController(_person.Object, TestHelpers.CreateMapper());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetPeople_ReturnsEveryone_IncludingNonAstronauts()
        {
            _person.Setup(p => p.GetAllPersonAsync()).ReturnsAsync(
                new List<Person> { TestHelpers.RetiredAstronaut(), TestHelpers.NonAstronaut() });

            var result = Assert.IsType<OkObjectResult>(await _controller.GetPeople());

            var people = TestHelpers.Body(result).GetProperty("people");
            Assert.Equal(2, people.GetArrayLength());
            Assert.Equal("David Chen", people[0].GetProperty("name").GetString());
            Assert.Equal("Jane Doe", people[1].GetProperty("name").GetString());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetPeople_ReturnsEmptyList_WhenThereAreNoPeople()
        {
            _person.Setup(p => p.GetAllPersonAsync()).ReturnsAsync(new List<Person>());

            var result = Assert.IsType<OkObjectResult>(await _controller.GetPeople());

            Assert.Equal(0, TestHelpers.Body(result).GetProperty("people").GetArrayLength());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetPersonByName_ReturnsAstronautDetails()
        {
            _person.Setup(p => p.GetPersonByName("David Chen"))
                .ReturnsAsync(TestHelpers.RetiredAstronaut());

            var result = Assert.IsType<OkObjectResult>(
                await _controller.GetPersonByName("David Chen"));

            var person = TestHelpers.Body(result).GetProperty("person");
            Assert.Equal(4, person.GetProperty("personId").GetInt32());
            Assert.Equal("COL", person.GetProperty("currentRank").GetString());
            Assert.Equal("RETIRED", person.GetProperty("currentDutyTitle").GetString());
            Assert.Equal(new DateTime(2008, 2, 1), person.GetProperty("careerStartDate").GetDateTime());
            Assert.Equal(new DateTime(2022, 12, 31), person.GetProperty("careerEndDate").GetDateTime());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetPersonByName_ReturnsNullAstronautFields_ForNonAstronaut()
        {
            _person.Setup(p => p.GetPersonByName("Jane Doe"))
                .ReturnsAsync(TestHelpers.NonAstronaut());

            var result = Assert.IsType<OkObjectResult>(
                await _controller.GetPersonByName("Jane Doe"));

            var person = TestHelpers.Body(result).GetProperty("person");
            Assert.Equal(JsonValueKind.Null, person.GetProperty("currentRank").ValueKind);
            Assert.Equal(JsonValueKind.Null, person.GetProperty("currentDutyTitle").ValueKind);
            Assert.Equal(JsonValueKind.Null, person.GetProperty("careerStartDate").ValueKind);
            Assert.Equal(JsonValueKind.Null, person.GetProperty("careerEndDate").ValueKind);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetPersonByName_Returns404_WhenNameIsUnknown()
        {
            _person.Setup(p => p.GetPersonByName("Nobody")).ReturnsAsync((Person?)null);

            var result = Assert.IsType<NotFoundObjectResult>(
                await _controller.GetPersonByName("Nobody"));

            Assert.Contains("Nobody", TestHelpers.Body(result).GetProperty("message").GetString());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task CreatePerson_Returns201_WithTheNewPerson()
        {
            _person.Setup(p => p.CreatePersonAsync(It.Is<Person>(x => x.Name == "Tom Reed")))
                .ReturnsAsync(new Person { Id = 8, Name = "Tom Reed" });

            var result = Assert.IsType<CreatedAtActionResult>(
                await _controller.CreatePerson(new PersonNameRequest { Name = "Tom Reed" }));

            Assert.Equal(nameof(PersonController.GetPersonByName), result.ActionName);
            Assert.Equal("Tom Reed", result.RouteValues!["name"]);
            Assert.Equal(8, TestHelpers.Body(result)
                .GetProperty("person").GetProperty("personId").GetInt32());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task CreatePerson_LetsDuplicateErrorReachTheMiddleware()
        {
            _person.Setup(p => p.CreatePersonAsync(It.IsAny<Person>()))
                .ThrowsAsync(new InvalidOperationException("'Tom Reed' already exists."));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _controller.CreatePerson(new PersonNameRequest { Name = "Tom Reed" }));
        }
        [Fact]
        public async Task UpdatePerson_ReturnsTheRenamedPerson()
        {
            _person.Setup(p => p.UpdatePersonNameAsync("Tom Reed", "Thomas Reed"))
                .ReturnsAsync(new Person { Id = 8, Name = "Thomas Reed" });

            var result = Assert.IsType<OkObjectResult>(await _controller.UpdatePerson(
                "Tom Reed", new PersonNameRequest { Name = "Thomas Reed" }));

            Assert.Equal("Thomas Reed", TestHelpers.Body(result)
                .GetProperty("person").GetProperty("name").GetString());
        }

        [Fact]
        public async Task UpdatePerson_LetsNotFoundErrorReachTheMiddleware()
        {
            _person.Setup(p => p.UpdatePersonNameAsync("Nobody", "Someone"))
                .ThrowsAsync(new KeyNotFoundException("'Nobody' was not found."));

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.UpdatePerson(
                "Nobody", new PersonNameRequest { Name = "Someone" }));
        }



    }
}