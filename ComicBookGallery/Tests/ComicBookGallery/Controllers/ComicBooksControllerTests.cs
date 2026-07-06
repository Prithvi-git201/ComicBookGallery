using Xunit;
using Microsoft.AspNetCore.Mvc;
using ComicBookGallery.Controllers;
using FluentAssertions;
using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace ComicBookGallery.Tests.Controllers
{
    /// <summary>
    /// Comprehensive test suite for ComicBooksController
    /// Tests all action methods, ViewBag data, and return types
    /// </summary>
    public class ComicBooksControllerTests
    {
        private readonly ComicBooksController _controller;

        public ComicBooksControllerTests()
        {
            _controller = new ComicBooksController();
        }

        [Fact]
        public void ComicBooksController_ShouldBeInstantiable()
        {
            // Arrange & Act
            var controller = new ComicBooksController();

            // Assert
            controller.Should().NotBeNull();
            controller.Should().BeOfType<ComicBooksController>();
        }

        [Fact]
        public void ComicBooksController_ShouldInheritFromController()
        {
            // Arrange & Act
            var controller = new ComicBooksController();

            // Assert
            controller.Should().BeAssignableTo<Controller>();
        }

        [Fact]
        public void Detail_ShouldReturnViewResult()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public void Detail_ShouldSetSeriesTitle_InViewBag()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewData.Should().ContainKey("SeriesTitle");
            result.ViewData["SeriesTitle"].Should().Be("The Amazing Spider-Man");
        }

        [Fact]
        public void Detail_ShouldSetIssueNumber_InViewBag()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewData.Should().ContainKey("IssueNumber");
            result.ViewData["IssueNumber"].Should().Be(700);
        }

        [Fact]
        public void Detail_ShouldSetDescription_InViewBag()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewData.Should().ContainKey("Description");
            var description = result.ViewData["Description"] as string;
            description.Should().NotBeNullOrEmpty();
            description.Should().Contain("Final issue!");
            description.Should().Contain("Doctor Octopus");
            description.Should().Contain("Spider-Man");
        }

        [Fact]
        public void Detail_ShouldSetArtists_InViewBag()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewData.Should().ContainKey("Artists");
            var artists = result.ViewData["Artists"] as string[];
            artists.Should().NotBeNull();
            artists.Should().NotBeEmpty();
        }

        [Fact]
        public void Detail_ShouldSetCorrectNumberOfArtists_InViewBag()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().HaveCount(5);
        }

        [Fact]
        public void Detail_ShouldIncludeScriptArtist_InArtistsArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().Contain("Script: Dan Slott");
        }

        [Fact]
        public void Detail_ShouldIncludePencilsArtist_InArtistsArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().Contain("Pencils: Humberto Ramos");
        }

        [Fact]
        public void Detail_ShouldIncludeInksArtist_InArtistsArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().Contain("Inks: Victor Olazaba");
        }

        [Fact]
        public void Detail_ShouldIncludeColorsArtist_InArtistsArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().Contain("Colors: Edgar Delgado");
        }

        [Fact]
        public void Detail_ShouldIncludeLettersArtist_InArtistsArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().Contain("Letters: Chris Eliopoulos");
        }

        [Fact]
        public void Detail_ShouldReturnViewResult_WithDefaultViewName()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewName.Should().BeNullOrEmpty(); // Default view name
        }

        [Fact]
        public void Detail_ShouldSetAllRequiredViewBagProperties()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            result!.ViewData.Should().ContainKey("SeriesTitle");
            result.ViewData.Should().ContainKey("IssueNumber");
            result.ViewData.Should().ContainKey("Description");
            result.ViewData.Should().ContainKey("Artists");
        }

        [Fact]
        public void Detail_ShouldSetIssueNumber_AsInteger()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var issueNumber = result!.ViewData["IssueNumber"];
            issueNumber.Should().BeOfType<int>();
            ((int)issueNumber!).Should().BeGreaterThan(0);
        }

        [Fact]
        public void Detail_ShouldSetDescription_WithHtmlContent()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var description = result!.ViewData["Description"] as string;
            description.Should().Contain("<p>");
            description.Should().Contain("</p>");
            description.Should().Contain("<strong>");
            description.Should().Contain("</strong>");
        }

        [Fact]
        public void Detail_ShouldSetArtists_AsStringArray()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"];
            artists.Should().BeOfType<string[]>();
        }

        [Fact]
        public void Detail_ShouldNotReturnNull()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail();

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public void Detail_ShouldReturnIActionResult()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail();

            // Assert
            result.Should().BeAssignableTo<IActionResult>();
        }

        [Fact]
        public void Detail_ViewBagSeriesTitle_ShouldNotBeEmpty()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var seriesTitle = result!.ViewData["SeriesTitle"] as string;
            seriesTitle.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Detail_ViewBagDescription_ShouldNotBeEmpty()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var description = result!.ViewData["Description"] as string;
            description.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public void Detail_ArtistsArray_ShouldContainOnlyNonEmptyStrings()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().NotBeNull();
            artists.Should().OnlyContain(artist => !string.IsNullOrWhiteSpace(artist));
        }

        [Fact]
        public void Detail_ArtistsArray_ShouldHaveCorrectFormat()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result = controller.Detail() as ViewResult;

            // Assert
            result.Should().NotBeNull();
            var artists = result!.ViewData["Artists"] as string[];
            artists.Should().NotBeNull();
            artists.Should().OnlyContain(artist => artist.Contains(":"));
        }

        [Fact]
        public void Detail_ShouldBeCallableMultipleTimes()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result1 = controller.Detail();
            var result2 = controller.Detail();

            // Assert
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1.Should().BeOfType<ViewResult>();
            result2.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public void Detail_ShouldReturnConsistentData_OnMultipleCalls()
        {
            // Arrange
            var controller = new ComicBooksController();

            // Act
            var result1 = controller.Detail() as ViewResult;
            var result2 = controller.Detail() as ViewResult;

            // Assert
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1!.ViewData["SeriesTitle"].Should().Be(result2!.ViewData["SeriesTitle"]);
            result1.ViewData["IssueNumber"].Should().Be(result2.ViewData["IssueNumber"]);
        }

        [Fact]
        public void ComicBooksController_ShouldHaveDetailMethod()
        {
            // Arrange
            var controller = new ComicBooksController();
            var methodInfo = controller.GetType().GetMethod("Detail");

            // Act & Assert
            methodInfo.Should().NotBeNull();
            methodInfo!.ReturnType.Should().Be(typeof(IActionResult));
        }

        [Fact]
        public void Detail_Method_ShouldBePublic()
        {
            // Arrange
            var controller = new ComicBooksController();
            var methodInfo = controller.GetType().GetMethod("Detail");

            // Act & Assert
            methodInfo.Should().NotBeNull();
            methodInfo!.IsPublic.Should().BeTrue();
        }

        [Fact]
        public void Detail_Method_ShouldNotHaveParameters()
        {
            // Arrange
            var controller = new ComicBooksController();
            var methodInfo = controller.GetType().GetMethod("Detail");

            // Act & Assert
            methodInfo.Should().NotBeNull();
            methodInfo!.GetParameters().Should().BeEmpty();
        }
    }
}
