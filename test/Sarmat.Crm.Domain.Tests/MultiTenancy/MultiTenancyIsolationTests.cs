using System;
using System.Threading.Tasks;
using Shouldly;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using Xunit;

namespace Sarmat.Crm.MultiTenancy;

public abstract class MultiTenancyIsolationTests<TStartupModule> : CrmDomainTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IIdentityUserRepository _userRepository;
    private readonly IdentityUserManager _userManager;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDataFilter _dataFilter;

    protected MultiTenancyIsolationTests()
    {
        _userRepository = GetRequiredService<IIdentityUserRepository>();
        _userManager = GetRequiredService<IdentityUserManager>();
        _currentTenant = GetRequiredService<ICurrentTenant>();
        _dataFilter = GetRequiredService<IDataFilter>();
    }

    [Fact]
    public async Task Tenant_A_user_must_not_be_visible_under_Tenant_B_filter()
    {
        MultiTenancyConsts.IsEnabled.ShouldBeTrue();

        var tenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var userName = "iso-user-" + Guid.NewGuid().ToString("N")[..8];

        await WithUnitOfWorkAsync(async () =>
        {
            using (_currentTenant.Change(tenantA))
            {
                var user = new IdentityUser(Guid.NewGuid(), userName, userName + "@alpha.test", tenantA);
                var createResult = await _userManager.CreateAsync(user, "1q2w3E*");
                createResult.Succeeded.ShouldBeTrue(string.Join("; ", createResult.Errors));
            }
        });

        await WithUnitOfWorkAsync(async () =>
        {
            using (_currentTenant.Change(tenantB))
            {
                var found = await _userRepository.FindByNormalizedUserNameAsync(userName.ToUpperInvariant());
                found.ShouldBeNull("Tenant B must not see Tenant A users through the multi-tenant data filter.");
            }
        });

        await WithUnitOfWorkAsync(async () =>
        {
            using (_currentTenant.Change(tenantA))
            {
                var found = await _userRepository.FindByNormalizedUserNameAsync(userName.ToUpperInvariant());
                found.ShouldNotBeNull();
                found!.TenantId.ShouldBe(tenantA);
            }
        });
    }

    [Fact]
    public async Task Disabling_IMultiTenant_filter_is_explicit_and_can_see_cross_tenant_rows()
    {
        var tenantA = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        var userName = "cross-user-" + Guid.NewGuid().ToString("N")[..8];

        await WithUnitOfWorkAsync(async () =>
        {
            using (_currentTenant.Change(tenantA))
            {
                var user = new IdentityUser(Guid.NewGuid(), userName, userName + "@alpha.test", tenantA);
                var createResult = await _userManager.CreateAsync(user, "1q2w3E*");
                createResult.Succeeded.ShouldBeTrue(string.Join("; ", createResult.Errors));
            }
        });


        await WithUnitOfWorkAsync(async () =>
        {
            using (_currentTenant.Change(null))
            using (_dataFilter.Disable<IMultiTenant>())
            {
                var found = await _userRepository.FindByNormalizedUserNameAsync(userName.ToUpperInvariant());
                found.ShouldNotBeNull("Host operations that disable the filter can see tenant rows — must stay audited and rare.");
                found!.TenantId.ShouldBe(tenantA);
            }
        });
    }
}
