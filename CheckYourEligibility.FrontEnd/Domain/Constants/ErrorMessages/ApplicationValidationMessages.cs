// Ignore Spelling: FSM

namespace CheckYourEligibility.FrontEnd.Domain.Constants.ErrorMessages;

public static class ValidationMessages
{
    public const string NI_and_NASS =
        "National Insurance number or asylum support reference number is required, not both";

    public const string DOB = "Date of birth is required:- (yyyy-mm-dd)";
    public const string ChildDOB = "Child Date of birth is required:- (yyyy-mm-dd)";
    public const string LastName = "LastName is required";
    public const string FirstName = "FirstName is required";
    public const string ChildLastName = "Child LastName is required";
    public const string ChildFirstName = "Child FirstName is required";
    public const string NI = "Invalid National Insurance number";
    public const string NI_or_NASS = "National Insurance number or asylum support reference number is required";
    public const string RequiredNASS = "Asylum support reference number is required";
    public const string InvalidNASS = "Enter an asylum support reference number in the correct format";
}