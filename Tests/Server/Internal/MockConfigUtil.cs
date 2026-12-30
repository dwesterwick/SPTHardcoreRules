using HardcoreRules.Utils;
using SPTarkov.Server.Core.Helpers.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardcoreRules.Server.Internal
{
    internal class MockConfigUtil : ConfigUtil
    {
        // The build copies the config files that ship with the mod here
        protected override string ConfigFileDirectory => Path.Combine(AppContext.BaseDirectory, "config");

        public MockConfigUtil(ModHelper modHelper) : base(modHelper) { }
    }
}
