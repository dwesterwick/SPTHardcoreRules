using HardcoreRules.Services;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using System.Reflection;

namespace HardcoreRules.Server;

internal class DependencyInjectionTests
{
    [Test]
    public void ClassesWithSharedStateAreSingletons()
    {
        // Routers add themselves to a static list, so SPT must not create them more than once.
        // The toggle and translation services keep state between requests.
        Type[] types = typeof(HardcoreRules_Server).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(Router).IsAssignableFrom(type))
            .Append(typeof(ToggleHardcoreRulesService))
            .Append(typeof(TranslationService))
            .ToArray();

        Assert.IsTrue(types.Length > 2, "Found no routers");

        foreach (Type type in types)
        {
            Assert.AreEqual(InjectionType.Singleton, type.GetCustomAttribute<Injectable>()?.InjectionType, $"{type.Name} is not a singleton");
        }
    }
}
