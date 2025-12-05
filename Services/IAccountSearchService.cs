using DemoBankApp.Models;

namespace DemoBankApp.Services
{
    public interface IAccountSearchService
    {
        IList<AccountModel> GetAllAccounts();
        IList<AccountModel> SearchByName(string name);
        IList<AccountModel> SearchByPersonalIdentifier(string identifier);
    }
}
