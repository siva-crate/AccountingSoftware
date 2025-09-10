using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Interfaces;
using AccountingSoftware.Utils;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AccountingSoftware.Services.Implementations
{
    public class JournalEntryService : IJournalEntryService
    {
        private readonly IJournalEntryRepository _repository;
        private readonly IJournalEntryLineService _service;
        private readonly IChartOfAccountsService _chartOfAccountsService;
        private readonly ILedgerService _ledgerService;

        public JournalEntryService(IJournalEntryRepository repository,JournalEntryLineService service, IChartOfAccountsService chartOfAccountsService, ILedgerService ledgerService)
        {

            _repository = repository;
            _service = service;
            _chartOfAccountsService = chartOfAccountsService;
            _ledgerService=ledgerService;
        }

        public JournalEntryDTO CreateJournalEntry(AddJournalEntryDTO dto)
        {
            // Check for unique JournalNo
            if (_repository.GetJournalEntryByJournalNo(dto.JournalNo) != null)
                return null; // JournalNo already exists

            if (dto.JournalEntryLines == null || dto.JournalEntryLines.Count < 2)
                return null; // At least two lines required

            var accountIds = new HashSet<int>();
            decimal totalDebit = 0, totalCredit = 0;

            // Check all account numbers exist in COA
            var allCoaAccountIds = _chartOfAccountsService.GetAllAccounts().Select(a => a.AccountID).ToHashSet();

            foreach (var line in dto.JournalEntryLines)
            {
                // Only one of Debit or Credit must have a value (not both, not neither)
                bool hasDebit = line.Debit > 0;
                bool hasCredit = line.Credit > 0;
                if (hasDebit == hasCredit)
                    return null; // Each line must have either Debit or Credit, not both or neither

                // Account numbers must be unique
                if (!accountIds.Add(line.AccountID))
                    return null; // Account numbers must be unique

                // Account number must exist in COA
                if (!allCoaAccountIds.Contains(line.AccountID))
                    return null; // AccountID not found in Chart of Accounts

                totalDebit += line.Debit;
                totalCredit += line.Credit;
            }

            // Sums must match
            if (totalDebit != totalCredit)
                return null;

            JournalEntry entity = Mapper.ToEntity(dto);
            JournalEntry res = _repository.CreateJournalEntry(entity);

            var lines = new List<JournalEntryLine>();
            foreach (var line in dto.JournalEntryLines)
            {
                var insertLine = new JournalEntryLine
                {
                    JournalID = entity.JournalID,
                    AccountID = line.AccountID,
                    Debit = line.Debit,
                    Credit = line.Credit,
                    CreatedAt = DateTime.Now,
                    LF=String.Empty,
                    JournalEntry= null,
                    ChartOfAccounts =null


                }
            ;
                lines.Add(insertLine);
            }

            foreach (JournalEntryLine line in lines)
            {

                var lineRes=_service.CreateJournalEntryLine(line);

                var accountDetails =_chartOfAccountsService.GetAccountById(lineRes.AccountID);
                var ledgers = _ledgerService.GetLedgersByAccountId(lineRes.AccountID);
                decimal previousBalance;
                if (ledgers.Any())
                {
                    var lastLedger = ledgers.OrderByDescending(l => l.EntryDate).ThenByDescending(l => l.LedgerID).First();
                    previousBalance = lastLedger.RunningBalance;
                }
                else
                {
                    previousBalance = accountDetails.OpeningBalance;
                }

                var ledgerData=new Ledger()
                {
                    AccountID = lineRes.AccountID,
                    JournalID = lineRes.JournalID,
                    Debit = lineRes.Debit,
                    Credit = lineRes.Credit,
                    EntryDate = res.EntryDate,
                    RunningBalance = previousBalance +lineRes.Debit - lineRes.Credit
                };

                _ledgerService.CreateLedgerAccount(ledgerData);




            }

            return Mapper.ToDto(res);
        }
        public JournalEntryDTO GetJournalEntryById(long journalId) { 
            
            var res= _repository.GetJournalEntryById(journalId); 
            return Mapper.ToDto(res);

        }
        public JournalEntryDTO GetJournalEntryByJournalNo(string journalNo) { var res= _repository.GetJournalEntryByJournalNo(journalNo); return Mapper.ToDto(res);  }
        public List<JournalEntryDTO> GetAllJournalEntries() { var res=  _repository.GetAllJournalEntries(); return res.Select(x => Mapper.ToDto(x)).ToList(); }
        public List<JournalEntryDTO> GetJournalEntryByEntryDate(DateTime entryDate) { var res = _repository.GetJournalEntryByEntryDate(entryDate); return res.Select(x => Mapper.ToDto(x)).ToList(); }
        public List<JournalEntryDTO> GetJournalEntryByDateRange(DateTime startDate, DateTime endDate) { var res= _repository.GetJournalEntryByDateRange(startDate, endDate); return res.Select(x => Mapper.ToDto(x)).ToList(); }
    }
}