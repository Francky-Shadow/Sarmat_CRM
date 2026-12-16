using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using IdentityRole = Volo.Abp.Identity.IdentityRole;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace Sarmat.Crm.Data;

/// <summary>
/// Seeds two fictional demo tenants for local Development only.
/// Controlled by configuration key Crm:SeedDemoTenants (must be false/absent in Production and automated tests).
/// </summary>
public class DemoTenantDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    public const string DemoAlphaName = "demo-alpha";
    public const string DemoBetaName = "demo-beta";
    public const string DemoAdminUserName = "admin";
    public const string DemoAdminPassword = "1q2w3E*";
    public const string AdminRoleName = "admin";

    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantManager _tenantManager;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly ICurrentTenant _currentTenant;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DemoTenantDataSeedContributor> _logger;

    public DemoTenantDataSeedContributor(
        ITenantRepository tenantRepository,
        ITenantManager tenantManager,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        ICurrentTenant currentTenant,
        IGuidGenerator guidGenerator,
        IConfiguration configuration,
        ILogger<DemoTenantDataSeedContributor> logger)
    {
        _tenantRepository = tenantRepository;
        _tenantManager = tenantManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _currentTenant = currentTenant;
        _guidGenerator = guidGenerator;
        _configuration = configuration;
        _logger = logger;
    }

    public virtual async Task SeedAsync(DataSeedContext context)
    {
        if (!ShouldSeedDemoData())
        {
            return;
        }

        // Host-side tenant creation only.
        if (context.TenantId != null)
        {
            return;
        }

        await EnsureDemoTenantAsync(DemoAlphaName, "Demo Alpha SARL", "admin@demo-alpha.local");
        await EnsureDemoTenantAsync(DemoBetaName, "Demo Beta SA", "admin@demo-beta.local");
    }

    private bool ShouldSeedDemoData()
    {
        // Explicit opt-in only — never default to true (safe for tests and Production).
        return _configuration.GetValue("Crm:SeedDemoTenants", defaultValue: false);
    }

    private async Task EnsureDemoTenantAsync(string name, string displayName, string adminEmail)
    {
        var existing = await _tenantRepository.FindByNameAsync(name);
        if (existing == null)
        {
            existing = await _tenantManager.CreateAsync(name);
            await _tenantRepository.InsertAsync(existing, autoSave: true);
            _logger.LogInformation("Created demo tenant {TenantName} ({TenantId})", name, existing.Id);
        }

        using (_currentTenant.Change(existing.Id))
        {
            if (await _roleManager.FindByNameAsync(AdminRoleName) == null)
            {
                var role = new IdentityRole(_guidGenerator.Create(), AdminRoleName, existing.Id)
                {
                    IsStatic = true,
                    IsPublic = true
                };
                CheckIdentityResult(await _roleManager.CreateAsync(role));
            }

            var admin = await _userManager.FindByNameAsync(DemoAdminUserName);
            if (admin != null)
            {
                return;
            }

            admin = new IdentityUser(_guidGenerator.Create(), DemoAdminUserName, adminEmail, existing.Id)
            {
                Name = displayName
            };

            CheckIdentityResult(await _userManager.CreateAsync(admin, DemoAdminPassword));
            CheckIdentityResult(await _userManager.AddToRoleAsync(admin, AdminRoleName));
            _logger.LogInformation("Created demo admin for tenant {TenantName}", name);
        }
    }

    private static void CheckIdentityResult(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        var message = string.Join("; ", result.Errors.Select(e => $"{e.Code}:{e.Description}"));
        throw new AbpException("Identity operation failed: " + message);
    }
}
