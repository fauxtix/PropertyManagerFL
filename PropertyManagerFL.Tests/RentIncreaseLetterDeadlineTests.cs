using System.Globalization;
using PropertyManagerFLApplication.Utilities;

namespace PropertyManagerFL.Tests;

public class RentIncreaseLetterDeadlineTests
{
    [Theory]
    [InlineData("2027-02-27", "2027-03-30", 30, RentIncreaseLetterDeadlineStatus.TooEarly)]
    [InlineData("2027-02-28", "2027-03-30", 30, RentIncreaseLetterDeadlineStatus.Valid)]
    [InlineData("2027-03-15", "2027-03-30", 30, RentIncreaseLetterDeadlineStatus.Valid)]
    [InlineData("2027-03-30", "2027-03-30", 30, RentIncreaseLetterDeadlineStatus.Valid)]
    [InlineData("2027-03-31", "2027-03-30", 30, RentIncreaseLetterDeadlineStatus.Expired)]
    [InlineData("2027-01-01", "2027-03-30", 0, RentIncreaseLetterDeadlineStatus.NoDeadlineConfigured)]
    [InlineData("2027-01-01", "0001-01-01", 30, RentIncreaseLetterDeadlineStatus.NoDeadlineConfigured)]
    public void Evaluate_ReturnsExpectedStatus(string today, string leaseEnd, int noticeDays, RentIncreaseLetterDeadlineStatus expected)
    {
        var result = RentIncreaseLetterDeadline.Evaluate(
            DateTime.Parse(today, CultureInfo.InvariantCulture),
            DateTime.Parse(leaseEnd, CultureInfo.InvariantCulture),
            noticeDays);

        Assert.Equal(expected, result);
    }
}
