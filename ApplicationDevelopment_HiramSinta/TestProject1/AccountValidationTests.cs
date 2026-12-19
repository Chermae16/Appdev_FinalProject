using ApplicationDevelopment_HiramSinta.Models.ViewModels;
using Microsoft.AspNetCore.Http;

namespace TestProject1;

[TestFixture]
public class AccountValidationTests
{
    private static IFormFile CreateFakeIdPicture()
    {
        var stream = new MemoryStream(new byte[] { 1, 2, 3, 4 });
        return new FormFile(stream, 0, stream.Length, "IDPicture", "id.png");
    }

    [Test]
    public void LoginViewModel_ValidData_PassesValidation()
    {
        var vm = new LoginViewModel
        {
            Email = "student@iskolarngbayan.pup.edu.ph",
            StudentId = "2024-00001-MN-0",
            Password = "StrongPassword123!"
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void LoginViewModel_InvalidEmail_FailsValidation()
    {
        var vm = new LoginViewModel
        {
            Email = "not-an-email",
            StudentId = "2024-00001-MN-0",
            Password = "StrongPassword123!"
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Please enter a valid email address."), Is.True);
    }

    [Test]
    public void LoginViewModel_StudentIdTooLong_FailsValidation()
    {
        var vm = new LoginViewModel
        {
            Email = "student@pup.edu.ph",
            StudentId = "2024-00001-MN-00",
            Password = "StrongPassword123!"
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Student ID must be YYYY-XXXXX-XX-0"), Is.True);
    }

    [Test]
    public void LoginViewModel_MissingPassword_FailsValidation()
    {
        var vm = new LoginViewModel
        {
            Email = "student@pup.edu.ph",
            StudentId = "2024-00001-MN-0",
            Password = ""
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Password is required."), Is.True);
    }

    [Test]
    public void RegisterViewModel_ValidData_PassesValidation()
    {
        var vm = new RegisterViewModel
        {
            LastName = "Dela Cruz",
            FirstName = "Juan",
            Email = "juan@pup.edu.ph",
            StudentId = "2024-00001-MN-0",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            IDPicture = CreateFakeIdPicture()
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void RegisterViewModel_MismatchedPasswords_FailsValidation()
    {
        var vm = new RegisterViewModel
        {
            LastName = "Dela Cruz",
            FirstName = "Juan",
            Email = "juan@pup.edu.ph",
            StudentId = "2024-00001-MN-0",
            Password = "Password123!",
            ConfirmPassword = "DifferentPassword!",
            IDPicture = CreateFakeIdPicture()
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Passwords do not match."), Is.True);
    }

    [Test]
    public void RegisterViewModel_MissingIdPicture_FailsValidation()
    {
        var vm = new RegisterViewModel
        {
            LastName = "Dela Cruz",
            FirstName = "Juan",
            Email = "juan@pup.edu.ph",
            StudentId = "2024-00001-MN-0",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            IDPicture = null
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "ID Picture is required."), Is.True);
    }
}
