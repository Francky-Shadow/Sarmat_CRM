using System.Linq;
using Shouldly;
using Xunit;

namespace Sarmat.Crm.ArchitectureTests;

public class LayerDependencyTests
{
    [Fact]
    public void Domain_project_must_not_reference_EntityFrameworkCore_or_HttpApi_projects()
    {
        var domainRefs = typeof(CrmDomainModule).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToArray();

        domainRefs.ShouldNotContain("Sarmat.Crm.EntityFrameworkCore");
        domainRefs.ShouldNotContain("Sarmat.Crm.HttpApi");
        domainRefs.ShouldNotContain("Sarmat.Crm.HttpApi.Host");
        domainRefs.ShouldNotContain("Microsoft.EntityFrameworkCore");
    }

    [Fact]
    public void Application_project_must_not_reference_HttpApi_Host()
    {
        var applicationRefs = typeof(CrmApplicationModule).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToArray();

        applicationRefs.ShouldNotContain("Sarmat.Crm.HttpApi.Host");
        applicationRefs.ShouldNotContain("Sarmat.Crm.EntityFrameworkCore");
    }
}
