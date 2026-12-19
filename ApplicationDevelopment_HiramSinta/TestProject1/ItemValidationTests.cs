using ApplicationDevelopment_HiramSinta.Models;
using ApplicationDevelopment_HiramSinta.ViewModels;

namespace TestProject1;

[TestFixture]
public class ItemValidationTests
{
    [Test]
    public void ItemForm_ValidData_PassesValidation()
    {
        var vm = new ItemFormViewModel
        {
            Title = "Electric Drill",
            Quantity = 2,
            Price = 150.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void ItemForm_MissingTitle_FailsValidation()
    {
        var vm = new ItemFormViewModel
        {
            Title = "",
            Quantity = 1,
            Price = 50.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Title is required."), Is.True);
    }

    [Test]
    public void ItemForm_TitleExceedsMaxLength_FailsValidation()
    {
        var vm = new ItemFormViewModel
        {
            Title = new string('A', 151),
            Quantity = 1,
            Price = 50.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.MemberNames.Contains(nameof(ItemFormViewModel.Title))), Is.True);
    }

    [TestCase(0)]
    [TestCase(-10)]
    public void ItemForm_InvalidPrice_FailsValidation(decimal price)
    {
        var vm = new ItemFormViewModel
        {
            Title = "Camping Tent",
            Quantity = 1,
            Price = price
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Price must be greater than 0."), Is.True);
    }

    [Test]
    public void ItemForm_NegativeQuantity_FailsValidation()
    {
        var vm = new ItemFormViewModel
        {
            Title = "Camera Tripod",
            Quantity = -1,
            Price = 100.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results.Any(r => r.ErrorMessage == "Quantity cannot be negative."), Is.True);
    }

    [Test]
    public void ItemForm_ZeroQuantity_PassesValidation()
    {
        var vm = new ItemFormViewModel
        {
            Title = "Camera Tripod",
            Quantity = 0,
            Price = 100.00m
        };

        var results = ValidationHelper.Validate(vm);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public void Item_NewInstance_HasExpectedDefaults()
    {
        var item = new Item();

        Assert.That(item.Quantity, Is.EqualTo(0));
        Assert.That(item.IsAvailable, Is.True);
        Assert.That(item.Title, Is.EqualTo(string.Empty));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Item_InvalidPrice_FailsValidation(decimal price)
    {
        var item = new Item { Title = "Laptop Stand", Price = price };

        var results = ValidationHelper.Validate(item);

        Assert.That(results.Any(r => r.ErrorMessage == "Price cannot be negative."), Is.True);
    }
}
