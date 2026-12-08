namespace UnitTests.Complete.UniverseRequestsTesting;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class UniverseInfoTest
{
    [Test]
    public async Task GetUniversePlaying()
    {
        var client = Globals.Client;
        var response = await client.Universe.GetGameDataFromUniverse(Globals.TestUniverseId);
        Assert.That(response, Is.Not.Null);
        Assert.That(response.Playing >= 0, Is.True);
    }
}