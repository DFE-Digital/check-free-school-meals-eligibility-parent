using CheckYourEligibility.FrontEnd.Boundary.Requests;
using CheckYourEligibility.FrontEnd.Domain.Constants.ErrorMessages;
using CheckYourEligibility.FrontEnd.Domain.Validation;
using FluentAssertions;

namespace CheckYourEligibility.FrontEnd.Tests.Validation;

[TestFixture]
public class ApplicationRequestValidatorNassTests
{
    [Test]
    public void Validate_InvalidNass_ReturnsValidationError()
    {
        var request = new ApplicationRequest
        {
            Data = new ApplicationRequestData
            {
                ParentFirstName = "Homer",
                ParentLastName = "Simpson",
                ParentEmail = "homer@example.com",
                ParentNationalInsuranceNumber = null,
                ParentNationalAsylumSeekerServiceNumber = "a12345678",
                ParentDateOfBirth = "1980-01-01",
                ChildFirstName = "Bart",
                ChildLastName = "Simpson",
                ChildDateOfBirth = "2015-01-01"
            }
        };

        var validator = new ApplicationRequestValidator();

        var result = validator.Validate(request);

        result.Errors.Should().Contain(
            x => x.PropertyName.EndsWith(
                     nameof(ApplicationRequestData.ParentNationalAsylumSeekerServiceNumber)) &&
                 x.ErrorMessage == ValidationMessages.InvalidNASS);
    }

    [TestCase("123456789")]
    [TestCase("12/34/56789")]
    public void Validate_ValidNass_ReturnsNoValidationError(string nass)
    {
        var request = new ApplicationRequest
        {
            Data = new ApplicationRequestData
            {
                ParentFirstName = "Homer",
                ParentLastName = "Simpson",
                ParentEmail = "homer@example.com",
                ParentNationalInsuranceNumber = null,
                ParentNationalAsylumSeekerServiceNumber = nass,
                ParentDateOfBirth = "1980-01-01",
                ChildFirstName = "Bart",
                ChildLastName = "Simpson",
                ChildDateOfBirth = "2015-01-01"
            }
        };

        var result = new ApplicationRequestValidator().Validate(request);

        result.Errors.Should().BeEmpty();
    }

    [TestCase("123456789")]
    [TestCase("12/34/56789")]
    public void ValidateCheckEligibilityRequest_ValidNass_ReturnsNoValidationError(string nass)
    {
        var request = new CheckEligibilityRequestData_Fsm
        {
            LastName = "Simpson",
            DateOfBirth = "1980-01-01",
            NationalAsylumSeekerServiceNumber = nass
        };

        var result = new CheckEligibilityRequestDataValidator_Fsm().Validate(request);

        result.Errors.Should().BeEmpty();
    }
}
