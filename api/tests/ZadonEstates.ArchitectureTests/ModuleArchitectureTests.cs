using System.Reflection;
using NetArchTest.Rules;

namespace ZadonEstates.ArchitectureTests;

// GEN-ARC-02: Domain depends on nothing external
// GEN-ARC-03: Modules never cross-reference each other's tables
public class ModuleArchitectureTests
{
    private static readonly string[] ModuleNames =
        ["Identity", "Listings", "Search", "Leads", "Verification", "Payments", "Notifications", "Admin"];

    [Fact]
    public void Domain_ShouldNotDependOn_Application()
    {
        foreach (string module in ModuleNames)
        {
            Assembly? domainAssembly = GetAssembly($"ZadonEstates.Modules.{module}.Domain");
            if (domainAssembly is null)
            {
                continue;
            }

            TestResult result = Types.InAssembly(domainAssembly)
                .ShouldNot()
                .HaveDependencyOn($"ZadonEstates.Modules.{module}.Application")
                .GetResult();

            Assert.True(result.IsSuccessful,
                $"[GEN-ARC-02] {module}.Domain must not depend on {module}.Application. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
        }
    }

    [Fact]
    public void Domain_ShouldNotDependOn_Infrastructure()
    {
        foreach (string module in ModuleNames)
        {
            Assembly? domainAssembly = GetAssembly($"ZadonEstates.Modules.{module}.Domain");
            if (domainAssembly is null)
            {
                continue;
            }

            TestResult result = Types.InAssembly(domainAssembly)
                .ShouldNot()
                .HaveDependencyOn($"ZadonEstates.Modules.{module}.Infrastructure")
                .GetResult();

            Assert.True(result.IsSuccessful,
                $"[GEN-ARC-02] {module}.Domain must not depend on {module}.Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
        }
    }

    [Fact]
    public void Application_ShouldNotDependOn_Infrastructure()
    {
        foreach (string module in ModuleNames)
        {
            Assembly? appAssembly = GetAssembly($"ZadonEstates.Modules.{module}.Application");
            if (appAssembly is null)
            {
                continue;
            }

            TestResult result = Types.InAssembly(appAssembly)
                .ShouldNot()
                .HaveDependencyOn($"ZadonEstates.Modules.{module}.Infrastructure")
                .GetResult();

            Assert.True(result.IsSuccessful,
                $"[GEN-ARC-02] {module}.Application must not depend on {module}.Infrastructure. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
        }
    }

    [Theory]
    [MemberData(nameof(GetCrossModulePairs))]
    public void Modules_ShouldNotCrossReference_OtherModuleInternals(string sourceModule, string targetModule)
    {
        Assembly? appAssembly = GetAssembly($"ZadonEstates.Modules.{sourceModule}.Application");
        if (appAssembly is null)
        {
            return;
        }

        // Cross-module dependency on Infrastructure is never allowed (GEN-ARC-03)
        TestResult result = Types.InAssembly(appAssembly)
            .ShouldNot()
            .HaveDependencyOn($"ZadonEstates.Modules.{targetModule}.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"[GEN-ARC-03] {sourceModule}.Application must not access {targetModule}.Infrastructure directly. Use IFacade or integration events.");
    }

    public static IEnumerable<object[]> GetCrossModulePairs()
    {
        string[] modules = ["Identity", "Listings", "Search", "Leads", "Verification", "Payments", "Notifications", "Admin"];
        return from source in modules
               from target in modules
               where source != target
               select new object[] { source, target };
    }

    private static Assembly? GetAssembly(string name)
    {
        try { return Assembly.Load(name); }
        catch { return null; }
    }
}
