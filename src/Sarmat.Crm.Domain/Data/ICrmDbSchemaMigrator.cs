using System.Threading.Tasks;

namespace Sarmat.Crm.Data;

public interface ICrmDbSchemaMigrator
{
    Task MigrateAsync();
}
