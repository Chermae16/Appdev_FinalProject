using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.ViewModels;

namespace TestProject1;

[TestFixture]
public class ServiceValidationTests
{
    [Test]
    public void ServiceForm_ValidData_PassesValidation()
    {
        var vm = new ServicesFormModel
        {
            Title = "Math Tutoring",
            Price = 250.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void ServiceForm_MissingTitle_FailsValidation()
    {
        var vm = new ServicesFormModel
        {
            Title = "",
            Price = 250.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Title is required."), Is.True);
    }

    [Test]
    public void ServiceForm_TitleExceedsMaxLength_FailsValidation()
    {
        var vm = new ServicesFormModel
        {
            Title = new string('S', 151),
            Price = 100.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.MemberNames.Contains(nameof(ServicesFormModel.Title))), Is.True);
    }

    [TestCase(0)]
    [TestCase(-50)]
    public void ServiceForm_InvalidPrice_FailsValidation(decimal price)
    {
        var vm = new ServicesFormModel
        {
            Title = "Graphic Design",
            Price = price
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Price must be greater than 0."), Is.True);
    }

    [Test]
    public void Service_NewInstance_HasExpectedDefaults()
    {
        var service = new Service();

        Assert.That(service.IsAvailable, Is.True);
        Assert.That(service.Title, Is.EqualTo(string.Empty));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Service_InvalidPrice_FailsValidation(decimal price)
    {
        var service = new Service { Title = "Photography", Price = price };

        var results = ValidationHelper.Validate(service);

        Assert.That(results.Any(r => r.ErrorMessage == "Price cannot be negative."), Is.True);
    }
}
