using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Services.Locales;
using SPTarkov.Server.Core.Utils;

namespace HardcoreRules.Server.Internal;

// Reduced copy of https://github.com/SP-Tushonka/server-csharp/blob/5.0x-dev/SPTushonka.Server/Helpers/DatabaseImporter.cs

public sealed class DatabaseImporter(
    ISptLogger<DatabaseImporter> logger,
    ServerLocalisationService serverLocalisationService,
    ImporterUtil importerUtil
)
{
    private const string SptDataPath = "./SPT_Data/";

    /// <summary>
    /// Read all json files in database folder and map into a json object
    /// </summary>
    public async Task<DatabaseTables?> LoadDatabaseAsync(CancellationToken cancellationToken = default)
    {
        logger.Info(serverLocalisationService.GetText("importing_database"));

        return await importerUtil.LoadRecursiveAsync<DatabaseTables>($"{SptDataPath}database/", cancellationToken: cancellationToken);
    }
}
