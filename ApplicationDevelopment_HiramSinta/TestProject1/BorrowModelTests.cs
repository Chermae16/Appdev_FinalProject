using ApplicationDevelopment_HiramSinta.Models;

namespace TestProject1;

[TestFixture]
public class BorrowModelTests
{
    [Test]
    public void NewBorrow_DefaultValues_AreCorrect()
    {
        var borrow = new BorrowModel();

        Assert.That(borrow.Status, Is.EqualTo("Pending"));
        Assert.That(borrow.Quantity, Is.EqualTo(1));
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(3, true)]
    [TestCase(5, true)]
    [TestCase(6, false)]
    public void BorrowModel_OwnerRating_ValidatesRangeOneToFive(int rating, bool expectedValid)
    {
        var borrow = new BorrowModel { OwnerRating = rating };

        var results = ValidationHelper.Validate(borrow);

        Assert.That(results.Count == 0, Is.EqualTo(expectedValid));
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(5, true)]
    [TestCase(6, false)]
    public void BorrowModel_BorrowerRating_ValidatesRangeOneToFive(int rating, bool expectedValid)
    {
        var borrow = new BorrowModel { BorrowerRating = rating };

        var results = ValidationHelper.Validate(borrow);

        Assert.That(results.Count == 0, Is.EqualTo(expectedValid));
    }
}
