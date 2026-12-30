using HardcoreRules.Server.Internal;

namespace HardcoreRules.Common;

internal class FileLocationTests
{
    [Test]
    public void EnsureSptServerExists()
    {
        string pathToSptServer = Path.Combine(RunFromSptInstallDirectoryService.GetPathToSptInstallDirectory(), "SPT.Server.dll");
        Assert.IsTrue(File.Exists(pathToSptServer), $"Could not find {pathToSptServer}");
    }
}
