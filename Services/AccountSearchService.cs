using DemoBankApp.Models;

namespace DemoBankApp.Services
{
    public class AccountSearchService : IAccountSearchService
    {
        public IList<AccountModel> GetAllAccounts()
        {
            throw new NotImplementedException();
        }

        public IList<AccountModel> SearchByName(string name)
        {
            throw new NotImplementedException();
        }

        public IList<AccountModel> SearchByPersonalIdentifier(string identifier)
        {
            throw new NotImplementedException();
        }
    }
}
