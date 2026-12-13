using Soenneker.Tests.HostedUnit;


namespace Soenneker.Utils.Random.Security.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class RandomSecurityUtilTests : HostedUnitTest
{
    public RandomSecurityUtilTests(Host host) : base(host)
    {

    }

    [Test]
    public void Samples_stay_in_the_half_open_unit_interval()
    {
        for (int i = 0; i < 4096; i++)
        {
            decimal fraction = RandomSecurityUtil.GetRandomFraction();
            double value = RandomSecurityUtil.NextDouble();
            if (fraction is < 0m or >= 1m || !(value >= 0 && value < 1))
                throw new System.InvalidOperationException("Sample was outside [0, 1).");
        }
    }
}
