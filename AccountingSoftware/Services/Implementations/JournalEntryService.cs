using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Repositories.Interfaces;
using AccountingSoftware.Services.Interfaces;
using AccountingSoftware.Utils;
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

        public JournalEntryService(
            IJournalEntryRepository repository,
            JournalEntryLineService service,
            IChartOfAccountsService chartOfAccountsService,
            ILedgerService ledgerService)
        {
            _repository = repository;
            _service = service;
            _chartOfAccountsService = chartOfAccountsService;
            _ledgerService = ledgerService;
        }


        public List<JournalEntryRowDto> GetByJournalEntryRows()
        {
            var AccountNames = new Dictionary<int, string>();
            var JournalEntryNums = new Dictionary<int, string>();
            var JournalEntryDates = new Dictionary<int, DateTime>();
            var data= _chartOfAccountsService.GetAllAccounts();

            var journalEntryRows = new List<JournalEntryRowDto>(); 
            foreach (var account in data)
            {
                AccountNames.Add(account.AccountID, account.AccountName);
            }
            var jeData =_repository.GetAllJournalEntries();
            foreach (var journalEntry in jeData)
            {
                JournalEntryNums.Add(journalEntry.JournalID, journalEntry.JournalNo);
                JournalEntryDates.Add(journalEntry.JournalID, journalEntry.EntryDate);
            }
            var lines = _service.GetAllJournalEntryLines();

            foreach (var line in lines)
            {
                journalEntryRows.Add(new JournalEntryRowDto
                {
                    JournalEntryNumber=JournalEntryNums[line.JournalID],
                    Date = JournalEntryDates[line.JournalID],
                    Particulars =AccountNames[line.AccountID],
                    Debit=line.Debit,
                    Credit=line.Credit
                });
            }


            return journalEntryRows;
        }

        public JournalEntryDTO CreateJournalEntry(AddJournalEntryDTO dto)
        {
            string validationError;
            if (!IsValidJournalEntry(dto, out validationError))
                return null;

            JournalEntry entity = Mapper.ToEntity(dto);
            JournalEntry res = _repository.CreateJournalEntry(entity);

            var lines = BuildJournalEntryLines(dto, res.JournalID);

            foreach (var line in lines)
            {
                // Fix: Convert to entity before passing to service
                var lineResDto = _service.CreateJournalEntryLine(line);
                var lineRes = Mapper.ToEntity(lineResDto);
                UpdateLedgerForLine(lineRes, res.EntryDate);
            }

            return Mapper.ToDto(res);
        }

        // Helper: Validate the incoming DTO for business rules
        private bool IsValidJournalEntry(AddJournalEntryDTO dto, out string errorMessage)
        {
            errorMessage = null;

            if (_repository.GetJournalEntryByJournalNo(dto.JournalNo) != null)
            {
                errorMessage = "JournalNo already exists";
                return false;
            }

            if (dto.JournalEntryLines == null || dto.JournalEntryLines.Count < 2)
            {
                errorMessage = "At least two lines required";
                return false;
            }

            var accountIds = new HashSet<int>();
            decimal totalDebit = 0, totalCredit = 0;
            var allCoaAccountIds = _chartOfAccountsService.GetAllAccounts().Select(a => a.AccountID).ToHashSet();

            foreach (var line in dto.JournalEntryLines)
            {
                bool hasDebit = line.Debit > 0;
                bool hasCredit = line.Credit > 0;
                if (hasDebit == hasCredit)
                {
                    errorMessage = "Each line must have either Debit or Credit, not both or neither";
                    return false;
                }

                if (!accountIds.Add(line.AccountID))
                {
                    errorMessage = "Account numbers must be unique";
                    return false;
                }

                if (!allCoaAccountIds.Contains(line.AccountID))
                {
                    errorMessage = "AccountID not found in Chart of Accounts";
                    return false;
                }

                totalDebit += line.Debit;
                totalCredit += line.Credit;
            }

            if (totalDebit != totalCredit)
            {
                errorMessage = "Debits and credits must balance";
                return false;
            }

            return true;
        }

        // Helper: Convert DTO lines to JournalEntryLine entities
        private List<JournalEntryLine> BuildJournalEntryLines(AddJournalEntryDTO dto, int journalId)
        {
            var lines = new List<JournalEntryLine>();
            foreach (var line in dto.JournalEntryLines)
            {
                lines.Add(new JournalEntryLine
                {
                    JournalID = journalId,
                    AccountID = line.AccountID,
                    Debit = line.Debit,
                    Credit = line.Credit,
                    CreatedAt = DateTime.Now,
                    LF = string.Empty,
                    JournalEntry = null,
                    ChartOfAccounts = null
                });
            }
            return lines;
        }

        // Helper: Update ledger for a single journal entry line
        private void UpdateLedgerForLine(JournalEntryLine line, DateTime entryDate)
        {
            var accountDetails = _chartOfAccountsService.GetAccountById(line.AccountID);
            var ledgers = _ledgerService.GetLedgersByAccountId(line.AccountID);
            decimal previousBalance = GetPreviousBalance(ledgers, accountDetails.OpeningBalance);

            var ledgerData = new Ledger
            {
                AccountID = line.AccountID,
                JournalID = line.JournalID,
                Debit = line.Debit,
                Credit = line.Credit,
                EntryDate = entryDate,
                RunningBalance = previousBalance + line.Debit - line.Credit
            };

            _ledgerService.CreateLedgerAccount(ledgerData);
        }

        // Helper: Get previous running balance for an account
        private decimal GetPreviousBalance(List<Ledger> ledgers, decimal openingBalance)
        {
            if (ledgers.Any())
            {
                var lastLedger = ledgers
                    .OrderByDescending(l => l.EntryDate)
                    .ThenByDescending(l => l.LedgerID)
                    .First();
                return lastLedger.RunningBalance;
            }
            else
            {
                return openingBalance;
            }
        }

        public JournalEntryDTO GetJournalEntryById(long journalId)
        {
            var res = _repository.GetJournalEntryById(journalId);
            return Mapper.ToDto(res);
        }

        public JournalEntryDTO GetJournalEntryByJournalNo(string journalNo)
        {
            var res = _repository.GetJournalEntryByJournalNo(journalNo);
            return Mapper.ToDto(res);
        }

        public List<JournalEntryDTO> GetAllJournalEntries()
        {
            var res = _repository.GetAllJournalEntries();
            return res.Select(x => Mapper.ToDto(x)).ToList();
        }

        public List<JournalEntryDTO> GetJournalEntryByEntryDate(DateTime entryDate)
        {
            var res = _repository.GetJournalEntryByEntryDate(entryDate);
            return res.Select(x => Mapper.ToDto(x)).ToList();
        }

        public List<JournalEntryDTO> GetJournalEntryByDateRange(DateTime startDate, DateTime endDate)
        {
            var res = _repository.GetJournalEntryByDateRange(startDate, endDate);
            return res.Select(x => Mapper.ToDto(x)).ToList();
        }
    }
}