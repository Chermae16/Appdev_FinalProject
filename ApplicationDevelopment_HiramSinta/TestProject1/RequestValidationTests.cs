using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.Models.ViewModels;

namespace TestProject1;

[TestFixture]
public class RequestValidationTests
{
    [Test]
    public void RequestsViewModel_ValidData_PassesValidation()
    {
        var vm = new RequestsViewModel
        {
            Title = "Need Scientific Calculator",
            RequestType = "Item",
            Quantity = 1,
            Description = "Needed for midterm exam."
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void RequestsViewModel_MissingTitle_FailsValidation()
    {
        var vm = new RequestsViewModel
        {
            Title = "",
            RequestType = "Item",
            Quantity = 1
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Title is required."), Is.True);
    }

    [Test]
    public void RequestsViewModel_MissingRequestType_FailsValidation()
    {
        var vm = new RequestsViewModel
        {
            Title = "Need Calculator",
            RequestType = "",
            Quantity = 1
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Request Type is required."), Is.True);
    }

    [Test]
    public void RequestsViewModel_NegativeQuantity_FailsValidation()
    {
        var vm = new RequestsViewModel
        {
            Title = "Need Calculator",
            RequestType = "Item",
            Quantity = -2
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Quantity cannot be negative."), Is.True);
    }

    [Test]
    public void RequestsViewModel_DescriptionExceedsMaxLength_FailsValidation()
    {
        var vm = new RequestsViewModel
        {
            Title = "Need Calculator",
            RequestType = "Item",
            Quantity = 1,
            Description = new string('D', 1001)
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.MemberNames.Contains(nameof(RequestsViewModel.Description))), Is.True);
    }

    [Test]
    public void RequestsModel_NewInstance_HasExpectedDefaults()
    {
        var request = new RequestsModel();

        Assert.That(request.isAccepted, Is.False);
        Assert.That(request.isCompleted, Is.False);
        Assert.That(request.Title, Is.EqualTo(string.Empty));
    }
}
