namespace UnitTests.Complete.UniverseRequestsTesting;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class UniverseInfoTest
{
    [Test]
    public async Task GetUniversePlaying()
    {
        var client = Globals.Client;
        var response = await client.Universe.GetGameDataFromUniverse(new long[] { Globals.TestUniverseId }, "playing");
        Assert.That(response.Value, Is.Not.Null);
        Assert.That(response.Value!.Playing >= 0, Is.True);
    }
}