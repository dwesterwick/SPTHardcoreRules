using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HardcoreRules.Server.Internal
{
    internal static class RunFromSptInstallDirectoryService
    {
        private static string CurrentDirectory => AppContext.BaseDirectory;

        private static string _pathToSptInstallDirectory = null!;
        private static string PathToSptInstallDirectory
        {
            get
            {
                if (_pathToSptInstallDirectory == null)
                {
                    _pathToSptInstallDirectory = GetPathToSptInstallDirectory();
                }

                return _pathToSptInstallDirectory;
            }
        }

        public static void RunFromSptInstallDirectory(Action action)
        {
            Directory.SetCurrentDirectory(PathToSptInstallDirectory);
            action();
            Directory.SetCurrentDirectory(CurrentDirectory);
        }

        public static TOut RunFromSptInstallDirectory<TIn, TOut>(Func<TIn, TOut> func, TIn value)
        {
            Directory.SetCurrentDirectory(PathToSptInstallDirectory);
            TOut output = func(value);
            Directory.SetCurrentDirectory(CurrentDirectory);

            return output;
        }

        public static string GetSptRootDirectory()
        {
            string? sptInstallPath = typeof(RunFromSptInstallDirectoryService).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attribute => attribute.Key == "SPTInstallPath")?.Value;

            if (string.IsNullOrEmpty(sptInstallPath))
            {
                throw new InvalidOperationException("Set the SPT_INSTALL_PATH environment variable, or pass -p:SPTInstallPath=<folder>, to run the tests");
            }

            return Path.GetFullPath(sptInstallPath);
        }

        public static string GetPathToSptInstallDirectory()
        {
            string sptInstallPath = Path.Combine(GetSptRootDirectory(), "SPT_Runtime");
            if (!Directory.Exists(sptInstallPath))
            {
                throw new DirectoryNotFoundException($"Could not find directory {sptInstallPath}");
            }

            return sptInstallPath;
        }
    }
}
