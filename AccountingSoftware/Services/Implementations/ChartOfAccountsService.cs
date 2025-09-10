using AccountingSoftware.Models.DTO;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Interfaces;
using AccountingSoftware.Utils;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Services.Implementations
{
    public class ChartOfAccountsService : IChartOfAccountsService
    {
        private readonly IChartOfAccountsRepository _repository;

        public ChartOfAccountsService(IChartOfAccountsRepository repository)
        {
            _repository = repository;
        }

        public ChartOfAccountsDTO GetAccountById(int id)
        {
            var entity = _repository.GetAccountById(id);
            return entity != null ? Mapper.ToDto(entity) : null;
        }

        public ChartOfAccountsDTO GetAccountDetails(int accountCode)
        {
            var entity = _repository.GetAccountDetails(accountCode);
            return entity != null ? Mapper.ToDto(entity) : null;
        }

        public IList<ChartOfAccountsDTO> GetAllAccounts()
        {
            return _repository.GetAllAccounts().Select(Mapper.ToDto).ToList();
        }

        public ChartOfAccountsDTO CreateAccount(ChartOfAccountsDTO dto)
        {
            var entity = Mapper.ToEntity(dto);
            var res=_repository.GetAccountDetails(entity.AccountCode);
            if(res != null)
            {
                //return Exception("");
                return null;
            }
            res=_repository.GetAccountByAccountName(entity.AccountName);
            if (res != null) {
                return null;
            }

            var created = _repository.createAccount(entity);
            return Mapper.ToDto(created);
        }
    }
}