using ApplicationDevelopment_HiramSinta.Models;

namespace TestProject1;

[TestFixture]
public class AssistModelTests
{
    [Test]
    public void NewAssist_DefaultStatus_IsPending()
    {
        var assist = new AssistModel();

        Assert.That(assist.Status, Is.EqualTo("Pending"));
    }

    [Test]
    public void AssistModel_EmptyStatus_FailsValidation()
    {
        var assist = new AssistModel { Status = "" };

        var results = ValidationHelper.Validate(assist);

        Assert.That(results.Any(r => r.MemberNames.Contains(nameof(AssistModel.Status))), Is.True);
    }

    [Test]
    public void AssistModel_StatusExceedsMaxLength_FailsValidation()
    {
        var assist = new AssistModel { Status = new string('X', 31) };

        var results = ValidationHelper.Validate(assist);

        Assert.That(results.Any(r => r.MemberNames.Contains(nameof(AssistModel.Status))), Is.True);
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(5, true)]
    [TestCase(6, false)]
    public void AssistModel_HelperRating_ValidatesRangeOneToFive(int rating, bool expectedValid)
    {
        var assist = new AssistModel { HelperRating = rating };

        var results = ValidationHelper.Validate(assist);

        Assert.That(results.Count == 0, Is.EqualTo(expectedValid));
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(5, true)]
    [TestCase(6, false)]
    public void AssistModel_RequestorRating_ValidatesRangeOneToFive(int rating, bool expectedValid)
    {
        var assist = new AssistModel { RequestorRating = rating };

        var results = ValidationHelper.Validate(assist);

        Assert.That(results.Count == 0, Is.EqualTo(expectedValid));
    }
}
