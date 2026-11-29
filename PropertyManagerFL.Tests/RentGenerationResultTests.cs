using Newtonsoft.Json;
using PropertyManagerFL.Application.ViewModels.Recebimentos;

namespace PropertyManagerFL.Tests;

public class RentGenerationResultTests
{
    [Theory]
    [InlineData("Generated", RentGenerationStatus.Generated)]
    [InlineData("NoActiveLeases", RentGenerationStatus.NoActiveLeases)]
    [InlineData("NoEligibleRents", RentGenerationStatus.NoEligibleRents)]
    [InlineData("Error", RentGenerationStatus.Error)]
    public void Result_DeserializesStringStatusFromApi(string status, RentGenerationStatus expected)
    {
        var json = $"{{\"Status\":\"{status}\",\"Payments\":[],\"ErrorDetail\":null}}";

        var result = JsonConvert.DeserializeObject<RentGenerationResult>(json);

        Assert.NotNull(result);
        Assert.Equal(expected, result!.Status);
        Assert.Empty(result.Payments);
    }
}
