using Sarmat.Crm.Localization;
using Volo.Abp.Application.Services;

namespace Sarmat.Crm;

/* Inherit your application services from this class.
 */
public abstract class CrmAppService : ApplicationService
{
    protected CrmAppService()
    {
        LocalizationResource = typeof(CrmResource);
    }
}
