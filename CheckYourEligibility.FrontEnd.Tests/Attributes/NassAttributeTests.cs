using System.ComponentModel.DataAnnotations;
using CheckYourEligibility.FrontEnd.Domain.Constants.ErrorMessages;
using CheckYourEligibility.FrontEnd.Models;
using CheckYourEligibility.FrontEnd.Tests.Attributes.Derived;
using FluentAssertions;

namespace CheckYourEligibility.FrontEnd.Tests.Attributes;

public class NassAttributeTests
{
    private TestableNassAttribute _nassAttribute { get; set; }
    private ValidationContext _validationContext { get; set; }
    private Parent _parent { get; set; }

    [SetUp]
    public void Setup()
    {
        _parent = new Parent
        {
            IsNassSelected = true,
            IsNinoSelected = false
        };
        _nassAttribute = new TestableNassAttribute();
        _validationContext = new ValidationContext(_parent);
    }

    [TestCase(null, ValidationMessages.RequiredNASS)]
    [TestCase("111", ValidationMessages.InvalidNASS)]
    [TestCase("a12345678", ValidationMessages.InvalidNASS)]
    [TestCase("12-34-56789", ValidationMessages.InvalidNASS)]
    [TestCase("1234567890", ValidationMessages.InvalidNASS)]
    [TestCase("12/34/5678", ValidationMessages.InvalidNASS)]
    public void Given_Nass_When_InvalidOrNull_Should_ReturnErrorMessage(string? nass,
        string? errorMessage)
    {
        // Act
        var result = _nassAttribute.NassIsValid(nass, _validationContext);

        // Assert
        Assert.That(result.ErrorMessage, Is.EqualTo(errorMessage));
    }

    [TestCase("123456789")]
    [TestCase("12/34/56789")]
    public void Given_Nass_When_Valid_Should_ReturnNull(string? nass)
    {
        // Act
        var result = _nassAttribute.NassIsValid(nass, _validationContext);

        // Assert
        result.Should().BeEquivalentTo<ValidationResult>(ValidationResult.Success);
        result.Should().BeEquivalentTo(result);
    }
}